"""Plot a model-extracted inventory (floor/wall/fixture rows), no invented floor geometry."""
import sys,html
from pathlib import Path
source,out=map(Path,sys.argv[1:3]);floors=[]
for line in source.read_text().splitlines():
 p=line.split()
 if p[0]=="floor":
  floors.append(dict(id=int(p[1]),origin=tuple(map(float,p[2:4])),w=float(p[4]),d=float(p[5]),divider=float(p[7]),walls=[],fixtures=[]))
 elif p[0]=="wall":floors[-1]["walls"].append(tuple(map(float,p[1:5])))
 elif p[0]=="fixture":
  floors[-1]["fixtures"].append((p[1],p[2],*map(float,p[3:7]),float(p[10]),int(p[12])))
w=len(floors)*560;h=650
svg=[f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">','<rect width="100%" height="100%" fill="#f5f4ef"/>']
def text(x,y,s,size=12,fill="#23363a",anchor="middle",weight="normal"):
 svg.append(f'<text x="{x:.1f}" y="{y:.1f}" font-family="Arial,sans-serif" font-size="{size}" fill="{fill}" text-anchor="{anchor}" font-weight="{weight}">{html.escape(s)}</text>')
def rect(x,y,ww,hh,fill,stroke="none",sw=1):
 svg.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{ww:.1f}" height="{hh:.1f}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}" />')
for n,f in enumerate(floors):
 cx=280+560*n;cy=320;scale=42
 def xy(x,z):return cx+x*scale,cy+z*scale
 def block(x,z,ww,dd,fill,stroke="none"):
  a,b=xy(x-ww/2,z-dd/2);rect(a,b,ww*scale,dd*scale,fill,stroke)
 title="GROUND • ADMISSIONS + EMERGENCY" if f["id"]==49 else "UPPER • SURGERY + ICU / PHARMACY"
 text(cx,40,title,17,weight="bold")
 text(cx,63,f'{f["w"]*2:.2f} × {f["d"]*2:.2f} m footprint • actual parcel {f["id"]}',12)
 block(0,0,2*f["w"],2*f["d"],"#dce5dd","#80918a")
 divider=f["divider"];rear=f["d"]-divider
 block(0,divider+rear/2,2*f["w"],rear,"#cbdcda")
 for x,z,ww,dd in f["walls"]:block(x,z,ww,dd,"#344447")
 a,b=xy(0,-f["d"]+.42);text(a,b,"ADMISSIONS" if f["id"]==49 else "SURGERY / SERVICE",11,weight="bold")
 a,b=xy(0,f["d"]-.42);text(a,b,"EMERGENCY WARD" if f["id"]==49 else "ICU / PHARMACY",11,weight="bold")
 for id,kind,x,z,ww,dd,height,room in f["fixtures"]:
  if height>0: continue # stacked wall and desk objects remain in source inventory.
  color={"Bed":"#3b8790","Stairs":"#c49352","Door":"#f3ca9d","InnerDoor":"#f3ca9d","Window":"#739eae","Medicine":"#a5bb7e"}.get(kind,"#e7e0c7")
  block(x,z,ww,dd,color,"#70817d")
  a,b=xy(x,z);text(a,b+3,kind if len(kind)<=10 else kind[:9],8)
 text(cx,570,"Dark: original collision walls     ·     colored: original fixture bounds",10)
 text(cx,588,"Stacked notes, phones, wall panels and radios are listed in inventory.",10)
text(w/2,625,"Mercy existing floor model — no proposed or unverified geometry shown. North/south orientation follows original coordinates.",13,weight="bold")
svg.append("</svg>");out.write_text("\n".join(svg)+"\n")
