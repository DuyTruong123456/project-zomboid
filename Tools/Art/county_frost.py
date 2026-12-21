#!/usr/bin/env python3
"""Create two restrained, original source-derived frost finishes for actual Land.
Uses the existing credited CC0 leafy_grass photograph, no downloaded/new art.
Requires Pillow and numpy; periodic interpolated random masks avoid tile-edge seams.
"""
from pathlib import Path
from PIL import Image
import numpy as np
import hashlib
root=Path(__file__).resolve().parents[2]
maps=root/'Assets/_Project/Resources/Art/Maps'
source=maps/'leafy_grass.jpg'
im=Image.open(source).convert('RGB').resize((1024,1024),Image.Resampling.LANCZOS)
rgb=np.asarray(im,dtype=np.float32)/255
luma=rgb@np.array([.2126,.7152,.0722],np.float32)
rng=np.random.default_rng(817)
def tile_noise(size):
    grid=rng.random((size,size)).astype(np.float32)
    # Interpolate a 3x periodically repeated lattice and take its middle.
    # Every opposite edge meets continuously without repeated stripe masks.
    big=Image.fromarray(np.tile(grid,(3,3))).resize((3072,3072),Image.Resampling.BICUBIC)
    return np.asarray(big.crop((1024,1024,2048,2048)),dtype=np.float32)
coarse,medium,fine=tile_noise(11),tile_noise(29),tile_noise(113)
# Frost collects unevenly on real leaf tips and brighter fine surface detail.
texture=np.clip((luma-.28)*.40,-.10,.18)
mask=np.clip(.55+.50*(coarse-.5)+.25*(medium-.5)+.14*(fine-.5)+texture,.10,.96)
# The underlying leaf photograph, contrast, color variation and texture grain survive.
ice=np.stack([np.clip(.58+.42*luma,0,1),np.clip(.63+.38*luma,0,1),np.clip(.70+.30*luma,0,1)],axis=-1)
for label,strength in [('light',.53),('heavy',.9)]:
    opacity=(mask*strength)[...,None]
    out=rgb*(1-opacity)+ice*opacity
    dest=maps/('leafy_grass_frost_'+label+'.png')
    Image.fromarray(np.uint8(np.clip(out,0,1)*255+.5)).save(dest,optimize=True)
    print(label, hashlib.sha256(dest.read_bytes()).hexdigest(), 'mean frost',float(np.mean(opacity)))
