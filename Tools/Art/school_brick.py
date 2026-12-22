"""Deterministic warm terracotta institutional masonry with recessed mortar."""
import math,random,struct,zlib,sys
from pathlib import Path
N=512;cols=4;rows=12;seed=8920
rng=random.Random(seed)
tones=[[(rng.uniform(-13,13),rng.uniform(-7,7)) for _ in range(cols)] for _ in range(rows)]
# Seeded environmental wear, not a second nonperiodic overlay: water streaks,
# mineral crust and mottled erosion all share the same wrapped texture.
streaks=[(rng.random(),rng.random(),rng.uniform(.019,.06),rng.uniform(.12,.28),rng.uniform(4,17)) for _ in range(13)]
height=[];color=bytearray()
def wrapdist(a,b):
 d=abs(a-b);return min(d,1-d)
def clamp(v):return max(0,min(255,round(v)))
for y in range(N):
 for x in range(N):
  px,py=x/N,y/N
  # Imperfect masonry edges: slight periodic wiggle on mortar lines.
  v=py*rows+.038*math.sin(math.tau*(px*7+py*2))+.017*math.sin(math.tau*(px*17-py*4))
  row0=math.floor(v);row=row0%rows;fy=v-row0
  u=px*cols+(row%2)*.5+.026*math.sin(math.tau*(py*13+px*3))
  col=math.floor(u)%cols;fx=u-math.floor(u)
  # Seam profile at both corners, with a restrained rounded brick edge.
  edge=min(fx/.055,(1-fx)/.055,fy/.10,(1-fy)/.10);face=min(1,max(0,edge-.15))
  grain=rng.uniform(-5,5)+3.6*math.sin(math.tau*x*11/N+math.sin(math.tau*y*7/N))
  mottled=4.2*math.sin(math.tau*(px*4+py*7))+2.8*math.cos(math.tau*(px*17-py*9))
  # Vertical moisture paths and warmer/darker soot remain soft and varied.
  stain=0
  for sx,sy,wx,wy,strength in streaks:
   d=(wrapdist(px,sx)/wx)**2+(wrapdist(py,sy)/wy)**2
   if d<6:stain+=strength*math.exp(-d*1.3)
  mineral=max(0,math.sin(math.tau*(px*8-py*5))*math.cos(math.tau*(px*3+py*11))-.66)*24
  a,b=tones[row][col];base=grain+mottled-stain+mineral
  surface=(151+a+base,91+a*.66+b+base*.78,73+a*.4+base*.70)
  mortar=(117+grain*.7+mottled*.7-stain*.6,110+grain*.7+mottled*.7-stain*.6,98+grain*.7+mottled*.7-stain*.6)
  color.extend(clamp(m*(1-face)+s*face) for m,s in zip(mortar,surface))
  height.append(face*.33+grain*.004+mottled*.002+mineral*.002)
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
