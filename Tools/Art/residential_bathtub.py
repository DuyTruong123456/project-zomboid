"""Original closed-volume household bathtub with a recessed, readable bowl.
Cosmetic geometry only; finite untreated residue remains an existing game system."""
import math,bmesh
from pathlib import Path
from mathutils import Vector
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidencePorcelain":(.83,.82,.75,1),"ResidencePorcelainInner":(.66,.69,.64,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceTrim":(.27,.29,.28,1)})
por="ResidencePorcelain";inside="ResidencePorcelainInner";steel="ResidenceApplianceSteel";trim="ResidenceApplianceTrim"
def rounded_rect(rx,ry,a):
    c=math.cos(a);s=math.sin(a);power=.60
    return rx*math.copysign(abs(c)**power,c),ry*math.copysign(abs(s)**power,s)
def bowl():
    # Closed ceramic walls descend from the rim into an actual bowl floor.
    rings=[(.76,.30,.035),(.83,.35,.16),(.875,.39,.48),(.875,.39,.52),
        (.772,.307,.52),(.746,.284,.42),(.66,.236,.20),(.605,.205,.14)]
    n=40;v=[];faces=[];idx=[]
    for rx,ry,z in rings:
        for k in range(n):
            x,y=rounded_rect(rx,ry,k*math.tau/n);v.append((x,y,z))
    for i in range(len(rings)-1):
        for k in range(n):
            q=(k+1)%n;faces.append((i*n+k,i*n+q,(i+1)*n+q,(i+1)*n+k));idx.append(0 if i<4 else 1)
    for i in (0,len(rings)-1):
        c=len(v);v.append((0,0,rings[i][2]))
        for k in range(n):faces.append((c,i*n+k,i*n+(k+1)%n));idx.append(0 if i==0 else 1)
    mesh=b.data.meshes.new("Closed recessed bath shell");mesh.from_pydata(v,[],faces);mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(mesh);bm.free()
    for m in (por,inside):mesh.materials.append(mat(m))
    uv=mesh.uv_layers.new(name="UVMap")
    for p in mesh.polygons:
        p.material_index=idx[p.index];h=[mesh.vertices[i].co.z for i in p.vertices];p.use_smooth=(max(h)-min(h)>.001)
        for k,j in enumerate(p.loop_indices):uv.data[j].uv=((k==1 or k==2)*.29,(k>=2)*.29) if len(p.loop_indices)==4 else ((0,.29,0)[k],(0,0,.29)[k])
    o=b.data.objects.new("Actual hollow porcelain tub",mesh);b.context.collection.objects.link(o)
def vertical(name,x,y,z,r,length,m):
    o=roundpart(x,y,z,r,length,m);o.name=name;mat(m);return o
def rod(name,a,b_,r,m):
    a=Vector(a);b_=Vector(b_);o=vertical(name,*((a+b_)/2),r,(b_-a).length,m)
    o.rotation_euler=(b_-a).to_track_quat('Z','Y').to_euler()
def tub():
    bowl()
    B("Level footing",0,0,.020,1.42,.51,.04,por,.015)
    vertical("Existing capped outlet surface",.57,0,.147,.047,.014,steel)
    vertical("Dark drain details",.57,0,.156,.032,.004,trim)
    for x,y in ((.019,0),(-.019,0),(0,.019),(0,-.019)):
        vertical("Drain opening marks",.57+x,y,.160,.004,.003,steel)
    vertical("Tap base",.81,0,.533,.048,.031,steel)
    rod("Original dry fitting upright",(.81,0,.546),(.81,0,.777),.029,steel)
    rod("Visual dry spout",(.81,0,.777),(.65,0,.777),.029,steel)
    rod("Cap end",(.65,0,.777),(.65,0,.734),.026,steel)
    for y in (-.16,.16):
        vertical("Handle mount",.805,y,.537,.036,.032,steel)
        B("Cross handle",.805,y,.578,.029,.078,.026,steel,.005)
export("ResidenceBathtub",lambda:centered(tub),[(1.74,1.77),(.77,.79),(.80,.82)],[por,inside,steel,trim],6500)
