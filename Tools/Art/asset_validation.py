"""Pre-export validation for intentionally assembled, closed static metre-scale assets."""
import json, math
from pathlib import Path
import bmesh
from mathutils import Vector

def validate_static_asset(name, objects, bounds_limits, expected_materials, triangle_budget, report_path):
    errors=[]; parts=[]; used=set(); points=[]; signatures=set(); triangles=0
    for obj in objects:
        mesh=obj.data
        if mesh.validate(verbose=False, clean_customdata=False):
            errors.append(f"{obj.name}: invalid geometry required cleanup")
        mesh.calc_loop_triangles()
        world=[obj.matrix_world @ v.co for v in mesh.vertices]
        if not world or any(not math.isfinite(c) for p in world for c in p):
            errors.append(f"{obj.name}: empty or nonfinite geometry")
        points.extend(world)
        signature=tuple(sorted(tuple(round(c,5) for c in p) for p in world))
        if signature in signatures: errors.append(f"{obj.name}: duplicate geometric component")
        signatures.add(signature)
        if any(p.area<1e-10 for p in mesh.polygons):
            errors.append(f"{obj.name}: degenerate polygon")
        bm=bmesh.new();bm.from_mesh(mesh)
        if any(not e.is_manifold or not e.is_contiguous for e in bm.edges):
            errors.append(f"{obj.name}: open/non-contiguous edge in closed component")
        if bm.calc_volume(signed=True)<=0:
            errors.append(f"{obj.name}: nonpositive signed volume / bad winding")
        bm.free()
        uv=mesh.uv_layers.active
        if not uv or len(uv.data)!=len(mesh.loops) or any(not math.isfinite(c) for item in uv.data for c in item.uv):
            errors.append(f"{obj.name}: missing/nonfinite UVs")
        else:
            mapped=0
            for poly in mesh.polygons:
                coords=[uv.data[i].uv for i in poly.loop_indices]
                area=abs(sum(a.x*b.y-b.x*a.y for a,b in zip(coords,coords[1:]+coords[:1])))*.5
                mapped+=area>1e-10
            if not mesh.polygons or mapped/len(mesh.polygons)<.70:
                errors.append(f"{obj.name}: insufficient nonzero UV face coverage")
        materials=[m.name for m in mesh.materials if m]
        used.update(materials)
        if not materials or any(p.material_index>=len(mesh.materials) or not mesh.materials[p.material_index] for p in mesh.polygons):
            errors.append(f"{obj.name}: unassigned face material")
        count=len(mesh.loop_triangles); triangles+=count
        parts.append(dict(name=obj.name,triangles=count,materials=materials))
    if used!=set(expected_materials):errors.append(f"materials differ: {sorted(used)}")
    if triangles>triangle_budget:errors.append(f"triangle budget exceeded: {triangles}>{triangle_budget}")
    if points:
        lo=[min(p[i] for p in points) for i in range(3)]
        hi=[max(p[i] for p in points) for i in range(3)]
        dims=[hi[i]-lo[i] for i in range(3)]
        for axis,dim,(low,high) in zip("XYZ",dims,bounds_limits):
            if not low<=dim<=high:errors.append(f"{axis} dimension {dim:.4f} outside {low}–{high}")
        if abs(lo[2])>.012 or abs(lo[0]+hi[0])>.04 or abs(lo[1]+hi[1])>.04:
            errors.append("asset is not centered on ground at intended origin")
    else: lo=hi=dims=[];errors.append("no geometry")
    result=dict(asset=name,units="metres",dims=dims,minimum=lo,maximum=hi,triangles=triangles,
                triangle_budget=triangle_budget,materials=sorted(used),parts=parts,
                validation="PASS" if not errors else "FAIL",errors=errors)
    Path(report_path).write_text(json.dumps(result,indent=2)+"\n")
    if errors: raise ValueError(f"{name}: "+"; ".join(errors))
    return result
