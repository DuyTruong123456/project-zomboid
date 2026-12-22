"""Original periodic tangent-space pond normal: no source/stock assets.
Run from repository root: python3 Tools/Art/pond_ripple.py
"""
import math, struct, zlib
from pathlib import Path

N=256
# Integer frequency pairs ensure the derivatives are exactly periodic.
WAVES=((8,3,.65,.2),(6,-6,.43,1.8),(3,11,.32,3.2),
       (11,2,.31,4.4),(4,-9,.24,2.7),(17,7,.11,5.1),
       (2,4,.38,.9),(13,-8,.12,3.7))
def normal(u,v):
    dx=dy=0
    for kx,ky,a,phase in WAVES:
        s=math.cos(math.tau*(kx*u+ky*v)+phase)*a
        dx+=s*kx
        dy+=s*ky
    x,y,z=-dx*.042,-dy*.042,1
    length=math.sqrt(x*x+y*y+1)
    return bytes(round(127.5*(a/length+1)) for a in (x,y,z))
def chunk(name,data):
    return struct.pack('>I',len(data))+name+data+struct.pack('>I',zlib.crc32(name+data))
pixels=b''.join(b'\0'+b''.join(normal((x+.5)/N,1-(y+.5)/N) for x in range(N)) for y in range(N))
png=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(pixels,9))+chunk(b'IEND',b'')
path=Path('Assets/_Project/Resources/Art/Maps/pond_ripple_N.png')
path.write_bytes(png)
# Confirm exact mathematical wrapping, not an arbitrary cross-fade seam.
for i in range(N):
    p=(i+.5)/N
    assert normal(0,p)==normal(1,p) and normal(p,0)==normal(p,1)
print(path,len(png),'bytes; periodic normal verified')
