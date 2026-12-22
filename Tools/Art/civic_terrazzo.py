"""Original seamless grey-green civic terrazzo with embedded chips and shallow seams."""
import math,random,struct,zlib,sys
from pathlib import Path
N=512; rng=random.Random(790122)
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True)
tone=[0.]*(N*N); height=[0.]*(N*N)
# Angular aggregate embedded flush in a binder. Every chip wraps round the tile.
for i in range(5800):
 x,y=rng.randrange(N),rng.randrange(N)
 rx,ry=rng.choice([(1,1),(2,2),(2,3),(3,4),(4,3),(5,3)])
 c=rng.choice([-40,-26,-15,18,28,42]); angle=rng.uniform(0,math.tau);a,b=math.cos(angle),math.sin(angle)
 for dy in range(-max(rx,ry),max(rx,ry)+1):
  for dx in range(-max(rx,ry),max(rx,ry)+1):
   k=abs(dx*a+dy*b)/rx+abs(-dx*b+dy*a)/ry
   if k>1:continue
   idx=((y+dy)%N)*N+(x+dx)%N
   tone[idx]=c*(.95-.15*k);height[idx]=.04*(1-k)*(-1 if c<0 else 1)
def clamp(v):return max(0,min(255,round(v)))
colour=bytearray();normals=bytearray()
for y in range(N):
 for x in range(N):
  i=y*N+x
  edge=min((x*3)%N,N-(x*3)%N,(y*3)%N,N-(y*3)%N)/3
  seam=max(0,1.4-edge)
  height[i]-=seam*.26
  haze=2.8*math.sin(math.tau*x*2/N+math.sin(math.tau*y/N))+1.4*math.cos(math.tau*y*3/N)
  v=tone[i]+haze-seam*14+rng.uniform(-1.2,1.2)
  colour.extend([clamp(148+v),clamp(154+v),clamp(149+v)])
for y in range(N):
 for x in range(N):
  dx=height[y*N+(x+1)%N]-height[y*N+(x-1)%N]
  dy=height[((y-1)%N)*N+x]-height[((y+1)%N)*N+x]
  mag=math.sqrt(1+dx*dx+dy*dy)
  normals.extend([clamp(127.5*(1-dx/mag)),clamp(127.5*(1-dy/mag)),clamp(127.5*(1+1/mag))])
def png(name,pixels):
 def chunk(k,d):return struct.pack('>I',len(d))+k+d+struct.pack('>I',zlib.crc32(k+d))
 raw=b''.join(b'\0'+pixels[y*N*3:(y+1)*N*3] for y in range(N))
 (out/name).write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(raw,9))+chunk(b'IEND',b''))
png('civic_terrazzo.png',colour);png('civic_terrazzo_N.png',normals)
