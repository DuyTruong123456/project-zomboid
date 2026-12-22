"""Original reusable tileable shop cardboard and woven fabric maps."""
import math,random,struct,zlib,sys
from pathlib import Path
N=256;root=Path(sys.argv[1])
def clamp(v):return max(0,min(255,round(v)))
def png(name,data):
 def chunk(k,d):return struct.pack('>I',len(d))+k+d+struct.pack('>I',zlib.crc32(k+d))
 raw=b''.join(b'\0'+data[y*N*3:(y+1)*N*3] for y in range(N))
 (root/name).write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',N,N,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(raw,9))+chunk(b'IEND',b''))
for fabric in [False,True]:
 rng=random.Random(39761+fabric);height=[];colour=bytearray()
 for y in range(N):
  for x in range(N):
   u,v=x/N,y/N
   n=rng.uniform(-1,1)
   weather=3.1*math.sin(math.tau*(u*2+v*3))+2.0*math.cos(math.tau*(u*7-v*4))
   if fabric:
    warp=math.cos(math.tau*u*64);weft=math.cos(math.tau*v*64)
    weave=(warp*weft)*.075+.013*n
    h=weave;value=185+weave*86+weather+n*2
    rgb=[value,value,value-2]
   else:
    rib=math.sin(math.tau*u*28+math.sin(math.tau*v*3)*.12)
    crease=max(0,math.cos(math.tau*(u+v*.0)*3)-.95)*6
    grain=3*math.cos(math.tau*(v*23+u*3))+n*3
    h=.035*rib-.06*crease+.008*n
    value=176+rib*3+weather+grain-crease*8
    rgb=[value+9,value,value-11]
   height.append(h);colour.extend(clamp(z) for z in rgb)
 normal=bytearray()
 for y in range(N):
  for x in range(N):
   dx=height[y*N+(x+1)%N]-height[y*N+(x-1)%N];dy=height[((y-1)%N)*N+x]-height[((y+1)%N)*N+x]
   length=math.sqrt(1+dx*dx+dy*dy)
   normal.extend([clamp(127.5*(1-dx/length)),clamp(127.5*(1-dy/length)),clamp(127.5*(1+1/length))])
 prefix='mall_fabric' if fabric else 'mall_cardboard'
 png(prefix+'.png',colour);png(prefix+'_N.png',normal)
