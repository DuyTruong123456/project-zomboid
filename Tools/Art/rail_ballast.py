#!/usr/bin/env python3
"""Original seamless 1.3m ballast colour + normal tile, no third-party source."""
import math, random, struct, zlib
from pathlib import Path
SIZE=512
CELLS=22
ROOT=Path(__file__).resolve().parents[2]/"Assets/_Project/Resources/Art/Maps"
rng=random.Random(231222)
seeds={(i,j):(rng.uniform(.14,.86),rng.uniform(.14,.86),rng.randint(66,158),rng.uniform(.8,1.2))
       for j in range(CELLS) for i in range(CELLS)}
# Toroidal neighbour lookup keeps both colour and derived relief fully tileable.
heights=[];rgb=bytearray()
for y in range(SIZE):
    for x in range(SIZE):
        u=x*CELLS/SIZE;v=y*CELLS/SIZE
        i,j=int(u),int(v);nearest=[]
        for dj in (-1,0,1):
            for di in (-1,0,1):
                a,b=i+di,j+dj
                sx,sy,shade,rough=seeds[a%CELLS,b%CELLS]
                dx,dy=u-a-sx,v-b-sy
                d=dx*dx+dy*dy
                nearest.append((d,shade,rough,dx,dy))
        nearest.sort()
        d,shade,rough,dx,dy=nearest[0]
        dist=math.sqrt(nearest[1][0])-math.sqrt(d)
        edge=min(1.,max(0.,dist/.19))
        grain=rng.uniform(-8,8)
        facet=.90+.13*math.cos(math.atan2(dy,dx)*3)
        h=edge*max(.02,.75-.24*d)*rough+.015*grain/8
        heights.append(h)
        base=(shade*facet*(.55+.45*edge))+grain
        rgb.extend(max(0,min(255,round(base*k))) for k in (1.04,1.,.91))
normals=bytearray()
for y in range(SIZE):
    for x in range(SIZE):
        a=heights[y*SIZE+(x+1)%SIZE]-heights[y*SIZE+(x-1)%SIZE]
        b=heights[((y+1)%SIZE)*SIZE+x]-heights[((y-1)%SIZE)*SIZE+x]
        nx,ny,nz=-a*2.7,b*2.7,1.
        l=math.sqrt(nx*nx+ny*ny+nz*nz)
        normals.extend(round((k/l*.5+.5)*255) for k in (nx,ny,nz))
def png(path,pixels):
    def chunk(kind,data):return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data)&0xffffffff)
    rows=b"".join(b"\0"+pixels[y*SIZE*3:(y+1)*SIZE*3] for y in range(SIZE))
    path.write_bytes(b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">2I5B",SIZE,SIZE,8,2,0,0,0))+chunk(b"IDAT",zlib.compress(rows,9))+chunk(b"IEND",b""))
png(ROOT/"rail_ballast.png",rgb)
png(ROOT/"rail_ballast_N.png",normals)
