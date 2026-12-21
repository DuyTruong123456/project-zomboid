#!/usr/bin/env python3
"""Recover actual jacket lining and seam tone from our pinned CC0 source.
No additional garment geometry; preserves authored normal and original UVs.
Usage: python3 Tools/Art/morgan_jacket_lining.py /path/to/pinned-source-output
"""
import argparse, io
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from player_fabric_detail import glb, view, sha, MAPS, accessor

def derive(source):
    doc,data,raw=glb(source/"clothing_jacket.glb")
    images={i["name"]:view(doc,data,i["bufferView"]) for i in doc["images"]}
    diffuse=images["cloth_jacket_albedo"];normal=images["cloth_jacket_normal"];lining=images["ccMask"]
    assert diffuse==(MAPS/"cloth_jacket.jpg").read_bytes()
    assert normal==(MAPS/"cloth_jacket_N.jpg").read_bytes()
    assert "ccMask" in doc["materials"][0]["extras"]
    base=Image.open(io.BytesIO(diffuse)).convert("RGB")
    w,h=base.size
    mask=Image.new("L",base.size,0);draw=ImageDraw.Draw(mask)
    for mesh in doc["meshes"]:
        for p in mesh["primitives"]:
            uv=np.clip(accessor(doc,data,p["attributes"]["TEXCOORD_0"]),0,1)*[w-1,h-1]
            triangles=accessor(doc,data,p["indices"]).reshape(-1,3)
            for tri in triangles:draw.polygon([tuple(uv[j]) for j in tri],fill=255)
    support=np.asarray(mask.filter(ImageFilter.MaxFilter(7)),dtype=float)/255
    authored=np.asarray(Image.open(io.BytesIO(lining)).convert("L").resize(base.size,Image.Resampling.BILINEAR),dtype=float)/255
    rgb=np.asarray(base,dtype=float); luma=np.mean(rgb,axis=-1)
    # Source dark regions around actual cuffs/collar are nearly black even
    # under good light. Lift into matte dyed textile, retaining source seams
    # and no emissive response. Preserve all ordinary outer-shell pixels.
    dark=np.clip((92-luma)/74,0,1);dark=dark*dark*(3-2*dark)*support
    out=rgb+(60-dark[...,None]*4)*dark[...,None]
    # Restore the genuine separate author-specified lining panel as a muted
    # warm neutral rather than painting onto guessed garment coordinates.
    strength=authored*support*.29
    lining_color=out*np.array([.89,.88,.92])
    out=out*(1-strength[...,None])+lining_color*strength[...,None]
    final=np.clip(np.rint(out),0,255).astype(np.uint8)
    changed=np.any(final!=rgb,axis=-1)
    assert not changed[support==0].any()
    assert .005<changed.mean()<.12
    assert np.max(np.abs(final.astype(float)-rgb))<=64
    path=MAPS/"cloth_jacket_morganLining.png";Image.fromarray(final).save(path,optimize=True)
    print("jacket source",sha(raw),"albedo",sha(diffuse),"normal",sha(normal),"authored lining",sha(lining))
    print("UV-supported changed pixels",int(changed.sum()),"/",w*h,"hard-dark pixels",int((dark>.9).sum()),"max delta",np.max(np.abs(final-rgb)),"output",sha(path.read_bytes()))
if __name__=="__main__":
    p=argparse.ArgumentParser();p.add_argument("source",type=Path);derive(p.parse_args().source)
