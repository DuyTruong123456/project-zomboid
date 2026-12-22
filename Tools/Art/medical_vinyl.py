"""Original seamless clinical sheet-vinyl colour and subtle height-derived normals.
No external images or copied product pattern. Deterministic, standard-library PNG.
"""
import math,random,struct,zlib,sys
from pathlib import Path
n=512;rng=random.Random(73102)
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
def png(name,data):
 def chunk(k,v):return struct.pack(">I",len(v))+k+v+struct.pack(">I",zlib.crc32(k+v)&0xffffffff)
 raw=b"".join(b"\0"+bytes(data[i*n*3:(i+1)*n*3]) for i in range(n))
 (out/name).write_bytes(b"\x89PNG\r\n\x1a\n"+chunk(b"IHDR",struct.pack(">IIBBBBB",n,n,8,2,0,0,0))+chunk(b"IDAT",zlib.compress(raw,9))+chunk(b"IEND",b""))
def clamp(v):return max(0,min(255,round(v)))
# Slightly irregular, non-directional embedded mineral chips, varied scale and
# muted color. Modulo wrapping preserves all edge continuity.
tone=[0.0]*(n*n);height=[0.0]*(n*n)
for i in range(10000):
 x,y=rng.randrange(n),rng.randrange(n);rx,ry=rng.choice([(1,1),(1,1),(1,2),(2,1),(2,2),(3,2)])
 v=rng.choice([-14,-9,-5,4,7,11])+rng.uniform(-2,2)
 for dy in range(-ry,ry+1):
  for dx in range(-rx,rx+1):
   k=(dx/rx)**2+(dy/ry)**2
   if k>1:continue
   idx=((y+dy)%n)*n+(x+dx)%n
   tone[idx]+=v*(1-.65*k);height[idx]+=v*.005*(1-k)
# restrained shoe scuff variation (not a bold decorative grid)
for i in range(30):
 x,y=rng.randrange(n),rng.randrange(n);length=rng.randrange(7,43);a=rng.random()*math.tau
 for j in range(length):
  px=(x+round(math.cos(a)*j))%n;py=(y+round(math.sin(a)*j))%n
  tone[py*n+px]-=3.5*math.sin(math.pi*j/length)
colour=bytearray();normals=bytearray()
for y in range(n):
 for x in range(n):
  i=y*n+x
  cloudy=2.2*math.sin(math.tau*x*3/n+math.sin(math.tau*y*2/n))+1.5*math.cos(math.tau*y*5/n)
  # Only two welded seams over the 2 m sample; no fictitious tile motif.
  seam=-5 if x in (0,256) else -1.5 if x in (1,255,257,511) else 0
  value=tone[i]+cloudy+seam+rng.uniform(-1.6,1.6)
  colour.extend([clamp(174+value),clamp(184+value),clamp(177+value)])
  dx=(height[y*n+(x+1)%n]-height[y*n+(x-1)%n])*.45
  dy=(height[((y+1)%n)*n+x]-height[((y-1)%n)*n+x])*.45
  mag=math.sqrt(1+dx*dx+dy*dy)
  normals.extend([clamp(127.5*(1-dx/mag)),clamp(127.5*(1-dy/mag)),clamp(127.5*(1+1/mag))])
png("medical_vinyl_sheet.png",colour);png("medical_vinyl_sheet_N.png",normals)
