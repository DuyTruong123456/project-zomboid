#!/usr/bin/env python3
"""Source-derived physical forest surface maps using credited in-repo photographs.
No new external source art. Original bark and leafy grass source normals reused.
"""
from pathlib import Path
import hashlib
import numpy as np
from PIL import Image,ImageFilter
MAPS=Path(__file__).resolve().parents[2]/"Assets/_Project/Resources/Art/Maps"
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,v,source):
 assert np.isfinite(v).all()
 p=MAPS/(name+".png");Image.fromarray(np.clip(np.rint(v),0,255).astype(np.uint8)).save(p,optimize=True)
 print(name,"source",sha(source),"output",sha(p),"p05/50/95",np.percentile(v,[5,50,95]).round(2))
source=MAPS/"PH_pine_sapling_small_0.jpg"
b=Image.open(source).convert("RGB").resize((512,512),Image.Resampling.LANCZOS)
lum=np.mean(np.asarray(b,dtype=float),axis=2)
# Pale weathered birch reinterpretation of the genuine bark grain, retain cracks
# and low-frequency grain. Short, irregular horizontal lenticels as actual
# texture, not opaque 3D blocks hovering around a trunk.
base=173+(lum-np.median(lum))*1.27
rgb=np.stack([base*1.02,base,base*.91],axis=-1)
rng=np.random.default_rng(2212);y,x=np.mgrid[:512,:512]
for _ in range(74):
 cx=rng.uniform(0,512);cy=rng.uniform(0,512);w=rng.uniform(7,30);h=rng.uniform(.8,2.5)
 dx=np.minimum(np.abs(x-cx),512-np.abs(x-cx));dy=np.minimum(np.abs(y-cy),512-np.abs(y-cy))
 mask=np.exp(-((dx/w)**3+(dy/h)**2))*rng.uniform(.25,.62)
 rgb*=1-mask[...,None]
save("woodland_birch_bark",rgb,source)
source=MAPS/"leafy_grass.jpg"
a=np.asarray(Image.open(source).convert("RGB").resize((512,512),Image.Resampling.LANCZOS),dtype=float)
# Retain photographed twigs, leaves and earth texture, gently dry/desaturate
# the vegetation-heavy pixels as worn packed trail. Preserve local grain.
lum=a[:,:,0]*.299+a[:,:,1]*.587+a[:,:,2]*.114;brown=np.stack([lum*1.07,lum*.91,lum*.73],axis=-1)
green=np.clip((a[:,:,1]-a[:,:,0]+30)/70,0,1)
weight=.57+.34*green
rgb=(a*(1-weight[...,None])+brown*weight[...,None])*.91
save("woodland_packed_trail",rgb,source)

# Exact source broadleaf RGB + its original mask in an explicit RGBA PNG.
# The source JPG may import RGB-only on the standalone target despite the
# editor postprocess. Preserve alpha coverage and gently lift leaf midtones.
source=MAPS/"PH_weed_plant_02_0.jpg";alpha=MAPS/"PH_weed_plant_02_0_A.png"
rgb=np.asarray(Image.open(source).convert("RGB"),dtype=float)
mask=np.asarray(Image.open(alpha).convert("L"),dtype=float)
rgb=255*np.power(rgb/255,.87)
save("woodland_broadleaf_rgba",np.dstack([rgb,mask]),source)
