"""Original closed porcelain bowl/seat and cistern, decorative residential fixture."""
import math,bmesh
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidencePorcelain":(.83,.82,.75,1),"ResidencePorcelainInner":(.59,.63,.58,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceTrim":(.27,.29,.28,1)})
por="ResidencePorcelain";inside="ResidencePorcelainInner";steel="ResidenceApplianceSteel";trim="ResidenceApplianceTrim"
def profile(name,rings,slots,closed=False):
    # Elliptical loft with actual closed wall and either capped ends or a
    # closed annular cross-section. Hollow interior is visible from above.
    n=24;pts=[];faces=[];indices=[]
    for rx,ry,cy,z in rings:
        for k in range(n):
            a=k*math.tau/n;pts.append((rx*math.cos(a),cy+ry*math.sin(a),z))
    between=len(rings) if closed else len(rings)-1
    for i in range(between):
        j=(i+1)%len(rings)
        for k in range(n):
            l=(k+1)%n;faces.append((i*n+k,i*n+l,j*n+l,j*n+k));indices.append(0 if i<3 else min(1,len(slots)-1))
    if not closed:
        for i in (0,len(rings)-1):
            _,_,cy,z=rings[i];center=len(pts);pts.append((0,cy,z))
            for k in range(n):
                faces.append((center,i*n+k,i*n+(k+1)%n));indices.append(0 if i==0 else min(1,len(slots)-1))
    mesh=b.data.meshes.new(name);mesh.from_pydata(pts,[],faces);mesh.update()
    bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(mesh);bm.free()
    for matname in slots:mesh.materials.append(mat(matname))
    uv=mesh.uv_layers.new(name="UVMap")
    for p in mesh.polygons:
        p.material_index=indices[p.index]
        # Smooth the continuous curved ceramic, keeping the true flat rim
        # and closed caps crisp at the intended game camera scale.
        heights=[mesh.vertices[i].co.z for i in p.vertices]
        p.use_smooth=max(heights)-min(heights)>.001
        for k,idx in enumerate(p.loop_indices):uv.data[idx].uv=((k==1 or k==2)*.27,(k>=2)*.27) if len(p.loop_indices)==4 else ((0,.25,0)[k],(0,0,.25)[k])
    obj=b.data.objects.new(name,mesh);b.context.collection.objects.link(obj);return obj
def fixture():
    B("Rounded floor pedestal",0,.025,.143,.36,.41,.286,por,.065)
    # Closed positive-volume vessel: outside rises to rim, inside descends
    # to a rounded bowl floor. No solid cap across the visible opening.
    profile("Real recessed oval porcelain bowl",[
        (.14,.17,.013,.16),(.22,.25,-.03,.33),(.306,.317,-.042,.50),
        (.312,.322,-.042,.554),(.246,.252,-.042,.554),
        (.219,.221,-.042,.49),(.145,.16,-.042,.405),(.071,.083,-.042,.382)], [por,inside])
    profile("Closed oval seat ring",[
        (.305,.317,-.044,.560),(.303,.316,-.044,.592),
        (.237,.244,-.044,.592),(.237,.244,-.044,.560)], [por], True)
    # Original height envelope, aged cistern and simple capped control,
    # no new plumbing interaction or usable resource.
    B("Rounded cistern",0,.253,.728,.616,.216,.462,por,.035)
    B("Cistern cover",0,.253,.964,.638,.232,.043,por,.016)
    for x in (-.18,.18):B("Seat hinge",x,.210,.596,.091,.073,.042,steel,.007)
    B("Flush lever escutcheon",-.229,.129,.856,.073,.028,.058,steel,.008)
    B("Worn lever",-.221,.106,.856,.105,.028,.025,steel,.004)
    B("Dark fixed footing",0,.025,.022,.30,.31,.028,trim,.008)
def fitted():
    fixture();b.context.view_layer.update()
    objs=[o for o in b.context.scene.objects if o.type=="MESH"]
    pts=[o.matrix_world@v.co for o in objs for v in o.data.vertices]
    width=max(v.y for v in pts)-min(v.y for v in pts)
    factor=.65/width
    for o in objs:
        o.location.y*=factor;o.scale.y*=factor
export("ResidencePorcelainToilet",lambda:centered(fitted),[(.62,.65),(.64,.66),(.98,1.00)],[por,inside,steel,trim],6500)
