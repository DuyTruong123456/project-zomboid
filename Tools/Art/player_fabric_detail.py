#!/usr/bin/env python3
"""Derive restrained tangent-space detail normals from our existing pinned
CC0 garment albedo and exact garment UV topology. No new source art or downloads.

Usage: python3 Tools/Art/player_fabric_detail.py /path/to/pinned-source-output
Requires Pillow and numpy. Writes two player-only maps; the source GLBs and
existing imported albedo maps are verified byte-identical before conversion.
"""
import argparse
import hashlib
import io
import json
import struct
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

BASE = Path(__file__).resolve().parents[2]
MAPS = BASE / "Assets/_Project/Resources/Art/Maps"
GARMENTS = {
    "shirt": (11.0, 0.28),
    "hoodie": (9.5, 0.30),
}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def glb(path):
    raw = path.read_bytes()
    size, kind = struct.unpack_from("<II", raw, 12)
    assert kind == 0x4E4F534A
    obj = json.loads(raw[20:20 + size])
    start = 20 + size
    size, kind = struct.unpack_from("<II", raw, start)
    assert kind == 0x004E4942
    return obj, raw[start + 8:start + 8 + size], raw


def view(obj, data, i):
    v = obj["bufferViews"][i]
    offset = v.get("byteOffset", 0)
    return data[offset:offset + v["byteLength"]]


def accessor(obj, data, i):
    a = obj["accessors"][i]
    v = obj["bufferViews"][a["bufferView"]]
    dtype = {5126: "<f4", 5125: "<u4", 5123: "<u2", 5121: "u1"}[a["componentType"]]
    dims = {"SCALAR": 1, "VEC2": 2}[a["type"]]
    assert "byteStride" not in v
    return np.frombuffer(view(obj, data, a["bufferView"]), dtype=dtype,
                         count=a["count"] * dims, offset=a.get("byteOffset", 0)).reshape(-1, dims)


def derive(source, garment, gain, max_tilt):
    doc, data, raw = glb(source / f"clothing_{garment}.glb")
    assert all("normalTexture" not in m for m in doc["materials"]), "source now has a genuine authored normal; prefer that instead"
    images = [i for i in doc["images"] if i.get("name") == f"cloth_{garment}_albedo"]
    assert len(images) == 1
    original = view(doc, data, images[0]["bufferView"])
    diffuse_path = MAPS / f"cloth_{garment}.jpg"
    assert original == diffuse_path.read_bytes(), f"{diffuse_path.name} differs from pinned source"
    original_image = Image.open(io.BytesIO(original)).convert("L")
    width, height = original_image.width // 2, original_image.height // 2
    gray = original_image.resize((width, height), Image.Resampling.LANCZOS)
    mask = Image.new("L", (width, height), 0)
    draw = ImageDraw.Draw(mask)
    for mesh in doc["meshes"]:
        for prim in mesh["primitives"]:
            assert prim.get("mode", 4) == 4
            uv = accessor(doc, data, prim["attributes"]["TEXCOORD_0"])
            idx = accessor(doc, data, prim["indices"]).reshape(-1, 3)
            assert np.isfinite(uv).all()
            # glTF UV coordinates originate at the top-left pixel of its image.
            # Rasterize exact source UV triangles, not rectangular guesses.
            uv = np.clip(uv, 0, 1)
            xy = uv * np.array([width - 1, height - 1], dtype=np.float32)
            for tri in idx:
                draw.polygon([tuple(xy[j]) for j in tri], fill=255)
    active = np.asarray(mask) > 0
    assert 0.15 < active.mean() < 0.95
    # Restrict to source micro-normal detail and lightly dilated real UV islands.
    # Remove broad diffuse shading and JPEG speckle. Seams and ribbed cuffs
    # remain derived from the actual garment, not invented height geometry.
    def blur(radius):
        return np.asarray(gray.filter(ImageFilter.GaussianBlur(radius)), dtype=np.float32) / 255.0

    height_map = (blur(.65) - blur(4.0)) + .30 * (blur(4.0) - blur(13.0))
    dy, dx = np.gradient(height_map)
    nx = -gain * dx
    ny = gain * dy  # image rows point down; tangent-space +Y points up
    length = np.sqrt(nx * nx + ny * ny)
    scale = np.minimum(1.0, max_tilt / np.maximum(length, 1e-8))
    padding = np.asarray(mask.filter(ImageFilter.MaxFilter(7)).filter(ImageFilter.GaussianBlur(1.1)), dtype=np.float32) / 255.0
    nx *= scale * padding
    ny *= scale * padding
    norm = np.sqrt(nx * nx + ny * ny + 1.0)
    normals = np.stack((nx / norm, ny / norm, 1.0 / norm), axis=-1)
    rgb = np.clip(np.rint((normals * .5 + .5) * 255), 0, 255).astype(np.uint8)
    path = MAPS / f"cloth_{garment}_playerDetail_N.png"
    Image.fromarray(rgb).save(path, optimize=True)
    degrees = np.degrees(np.arctan(np.sqrt(nx * nx + ny * ny)))[active]
    print(f"{garment}: {width}x{height}, UV coverage={active.mean():.4f}, "
          f"angle p50/p90/p99/max={np.percentile(degrees,[50,90,99,100]).round(3)}, "
          f"sourceGLB={sha(raw)}, albedo={sha(original)}, normal={sha(path.read_bytes())}")
    assert degrees.max() <= 18
    assert np.percentile(degrees, 90) > 1


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    args = parser.parse_args()
    for garment, (gain, max_tilt) in GARMENTS.items():
        derive(args.source, garment, gain, max_tilt)
