#!/usr/bin/env python3
"""Two faded civilian fabric designs on the existing pinned CC0 source clothes.
Rasterize source rest-space positions into the original UV triangles so stripes
are physical horizontal bands, not arbitrary texture-space overlays. Existing
diffuse seams/print/cloth remain; only a restrained multiplicative dye pattern
is added. No new external assets or downloads.

Usage: python3 Tools/Art/infected_fabric_patterns.py /path/to/pinned-source-output
Requires Pillow and numpy, and our existing player_fabric_detail.py helpers.
"""
import argparse
import io
import re
from pathlib import Path

import numpy as np
from PIL import Image
from player_fabric_detail import glb, view, sha, MAPS


def accessor(obj, data, i):
    a = obj["accessors"][i]
    v = obj["bufferViews"][a["bufferView"]]
    dtype = {5126: "<f4", 5125: "<u4", 5123: "<u2", 5121: "u1"}[a["componentType"]]
    dims = {"SCALAR": 1, "VEC2": 2, "VEC3": 3}[a["type"]]
    assert "byteStride" not in v
    return np.frombuffer(view(obj, data, a["bufferView"]), dtype=dtype,
                         count=a["count"] * dims, offset=a.get("byteOffset", 0)).reshape(-1, dims)


def rest_positions(doc, data, width, height):
    coords = np.zeros((height, width, 3), dtype=np.float32)
    valid = np.zeros((height, width), dtype=bool)
    for mesh in doc["meshes"]:
        for prim in mesh["primitives"]:
            assert prim.get("mode", 4) == 4
            uv = accessor(doc, data, prim["attributes"]["TEXCOORD_0"])
            xyz = accessor(doc, data, prim["attributes"]["POSITION"])
            idx = accessor(doc, data, prim["indices"]).reshape(-1, 3)
            assert np.isfinite(uv).all() and np.isfinite(xyz).all()
            assert xyz[:, 1].max() > 1.30 and xyz[:, 1].min() > .75  # glTF +Y is human up
            xy = np.clip(uv, 0, 1) * np.array([width - 1, height - 1], dtype=np.float32)
            for tri in idx:
                p, q, r = xy[tri]
                a, b, c = xyz[tri]
                lx, ly = np.maximum(0, np.floor(np.min([p,q,r], axis=0)).astype(int))
                hx, hy = np.minimum([width-1,height-1], np.ceil(np.max([p,q,r], axis=0)).astype(int))
                denominator = (q[1]-r[1])*(p[0]-r[0])+(r[0]-q[0])*(p[1]-r[1])
                if abs(denominator) < 1e-7 or hx<lx or hy<ly:
                    continue
                xx, yy = np.meshgrid(np.arange(lx,hx+1), np.arange(ly,hy+1))
                w0 = ((q[1]-r[1])*(xx-r[0])+(r[0]-q[0])*(yy-r[1]))/denominator
                w1 = ((r[1]-p[1])*(xx-r[0])+(p[0]-r[0])*(yy-r[1]))/denominator
                w2 = 1-w0-w1
                inside = (w0>=-1e-5)&(w1>=-1e-5)&(w2>=-1e-5)
                patch=coords[ly:hy+1,lx:hx+1]
                patch[inside]=(a*w0[...,None]+b*w1[...,None]+c*w2[...,None])[inside]
                valid[ly:hy+1,lx:hx+1]|=inside
    return coords, valid


def smooth(lo, hi, x):
    t=np.clip((x-lo)/(hi-lo),0,1)
    return t*t*(3-2*t)


def band(v, period, center, width, feather=.012):
    dist=np.abs((v-center+period*.5)%period-period*.5)
    return 1-smooth(width*.5-feather*.5,width*.5+feather*.5,dist)


def dye(coords, variant):
    x,y,z=np.moveaxis(coords,-1,0)
    # Small mottled colorfastness is tied to garment rest coordinates, not
    # world position/time. It stays with the existing skinning on every pose.
    fade=.79+.10*np.sin(x*22+y*11+z*8)+.055*np.sin(y*38-z*17)
    if variant=="stripe":
        # Visible broad old knitted bands, thin companion stripe.
        main=band(y,.125,.025,.040)
        thin=band(y,.125,.074,.014,.006)
        factor=1.04-.48*main-.16*thin
    else:
        # A physically projected worn check over torso/sleeve; the softly
        # intersecting dye bands retain source stitches and original print.
        vertical=band(x+.32*z,.105,.012,.044)
        horizontal=band(y,.11,.027,.043)
        pin=band(x+.32*z,.105,.066,.009,.005)
        factor=1.05-.31*vertical-.27*horizontal-.09*vertical*horizontal-.11*pin
    return 1+(factor-1)*fade


def padding(factor, valid, steps=6):
    # Actual island border bleed for mipmaps, without painting arbitrary
    # empty texture areas. Original image RGB stays unmodified outside bleed.
    a=factor.copy();known=valid.copy()
    for _ in range(steps):
        next_a=a.copy();next_known=known.copy()
        for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
            ys=slice(max(0,dy),min(a.shape[0],a.shape[0]+dy));xs=slice(max(0,dx),min(a.shape[1],a.shape[1]+dx))
            sy=slice(max(0,-dy),min(a.shape[0],a.shape[0]-dy));sx=slice(max(0,-dx),min(a.shape[1],a.shape[1]-dx))
            target=(~next_known[ys,xs])&known[sy,sx]
            next_a[ys,xs][target]=a[sy,sx][target]
            next_known[ys,xs][target]=True
        a,known=next_a,next_known
    return np.where(known,a,1)


def build(source, name):
    doc,data,raw=glb(source/f"clothing_{name}.glb")
    img=next(i for i in doc["images"] if i.get("name")==f"cloth_{name}_albedo")
    exact=view(doc,data,img["bufferView"])
    assert exact==(MAPS/f"cloth_{name}.jpg").read_bytes()
    orig=Image.open(io.BytesIO(exact)).convert("RGB")
    width,height=orig.width//2,orig.height//2
    src=np.asarray(orig.resize((width,height),Image.Resampling.LANCZOS),dtype=np.float32)
    coords,valid=rest_positions(doc,data,width,height)
    assert .15<valid.mean()<.95
    for variant in ("stripe","check"):
        factor=dye(coords,variant)
        p=np.percentile(factor[valid],[5,50,95])
        assert .35<p[0]<.85 and p[2]>.94 and p[2]-p[0]>.24
        pattern=padding(factor,valid)
        out=np.clip(np.rint(src*pattern[...,None]),0,255).astype(np.uint8)
        path=MAPS/f"cloth_{name}_infected_{variant}.png"
        Image.fromarray(out).save(path,optimize=True)
        print(f"{name} {variant}: {width}x{height} real UV cover={valid.mean():.4f} dye p05/p50/p95={p.round(3)} "
              f"source={sha(raw)} albedo={sha(exact)} output={sha(path.read_bytes())}")


if __name__=="__main__":
    parser=argparse.ArgumentParser();parser.add_argument("source",type=Path);args=parser.parse_args()
    for garment in ("shirt","hoodie","tshirt"):
        build(args.source,garment)
