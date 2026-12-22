"""Deterministic warm terracotta institutional masonry with recessed mortar."""
import math,random,struct,zlib,sys
from pathlib import Path
N=512;cols=4;rows=12;seed=8920
rng=random.Random(seed)
tones=[[(rng.uniform(-13,13),rng.uniform(-7,7)) for _ in range(cols)] for _ in range(rows)]
height=[];color=bytearray()
def clamp(v):return max(0,min(255,round(v)))
for y in range(N):
 for x in range(N):
  v=y*rows/N;row=int(v);fy=v-row;u=x*cols/N+(row%2)*.5;col=int(u)%cols;fx=u-math.floor(u)
  # Seam profile at both corners, with a restrained rounded brick edge.
  edge=min(fx/.055,(1-fx)/.055,fy/.10,(1-fy)/.10);face=min(1,max(0,edge-.15))
  grain=rng.uniform(-4,4)+2*math.sin(math.tau*x*11/N+math.sin(math.tau*y*7/N))
  a,b=tones[row][col];surface=(151+a+grain,91+a*.66+b+grain,73+a*.4+grain)
  mortar=(117+grain*.4,110+grain*.4,98+grain*.4)
  color.extend(clamp(m*(1-face)+s*face) for m,s in zip(mortar,surface))
  height.append(face*.33+grain*.002)
normal=bytearray()
for y in range(N):
 for x in range(N):
  dx=height[y*N+(x+1)%N]-height[y*N+(x-1)%N];dy=height[((y-1)%N)*N+x]-height[((y+1)%N)*N+x]
  l=math.sqrt(1+dx*dx+dy*dy)
  normal.extend([clamp(127.5*(1-dx/l)),clamp(127.5*(1-dy/l)),clamp(127.5*(1+1/l))])
def png(name,data):
 def chunk(k,d):return struct.pack('>I',len(d))+k+d+struct.pack('>I',zlib.crc32(k+d))
 raw=b''.join(b'\0'+data[y*N*3:(y+1)*N*3] for y in range(N))
 (Path(sys.argv[1])/name).write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(raw,9))+chunk(b'IEND',b''))
png('school_brick.png',color);png('school_brick_N.png',normal)
