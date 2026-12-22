#!/usr/bin/env python3
"""Run the exact managed DeerAppearance source under a numeric shim, export
OBJ, then independently re-parse index/UV/normal/closed topology. This is
not a Unity engine/import/visual pass; the actual EditMode and native gates
remain required.
"""
from pathlib import Path
import math, subprocess, sys, tempfile, json
repo=Path(__file__).resolve().parents[2]
u=Path('/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/Resources/Scripting')
runtime=u/'NetCoreRuntime'
ref=next((runtime/'shared/Microsoft.NETCore.App').iterdir())
dest=Path(sys.argv[1]) if len(sys.argv)>1 else Path(tempfile.mkdtemp(prefix='greywood-deer-validation-'))
dest.mkdir(parents=True,exist_ok=True)
exe=dest/'DeerGeometryHarness.dll'
rsp=dest/'compile.rsp'
rsp.write_text('\n'.join(['-target:exe','-nostdlib','-langversion:9.0','-out:"'+str(exe)+'"']+
    ['-r:"'+str(p)+'"' for p in ref.glob('*.dll')]+
    ['"'+str(repo/'Tools/Art/deer_geometry_harness.cs')+'"','"'+str(repo/'Assets/_Project/Scripts/DeerAppearance.cs')+'"'])+'\n')
subprocess.run([str(runtime/'dotnet'),str(u/'DotNetSdkRoslyn/csc.dll'),'@'+str(rsp)],check=True)
exe.with_suffix('.runtimeconfig.json').write_text(json.dumps({"runtimeOptions":{"tfm":"net6.0","framework":{"name":"Microsoft.NETCore.App","version":ref.name}}}))
subprocess.run([str(runtime/'dotnet'),str(exe),str(dest)],check=True)
rows=[]
for p in sorted(dest.glob('*.obj')):
    v=[];uv=[];norm=[];faces=[]
    for line in p.read_text().splitlines():
        s=line.split()
        if not s:continue
        if s[0]=='v':v.append(tuple(float(a) for a in s[1:]))
        if s[0]=='vt':uv.append(tuple(float(a) for a in s[1:]))
        if s[0]=='vn':norm.append(tuple(float(a) for a in s[1:]))
        if s[0]=='f':
            f=[tuple(int(i) for i in a.split('/')) for a in s[1:]]
            assert len(f)==3 and all(len(a)==3 for a in f)
            faces.append(f)
    assert v and len(v)==len(uv)==len(norm)
    edges={};weld={};vid=[]
    for a in v:
        k=tuple(round(x,5) for x in a);vid.append(weld.setdefault(k,len(weld)))
    for f in faces:
        assert all(0<a[0]<=len(v) and 0<a[1]<=len(uv) and 0<a[2]<=len(norm) for a in f)
        for a,b in zip(f,f[1:]+f[:1]):
            k=tuple(sorted((vid[a[0]-1],vid[b[0]-1])));edges[k]=edges.get(k,0)+1
    assert edges and all(n==2 for n in edges.values()),p
    assert all(math.isfinite(x) for a in v+uv+norm for x in a),p
    rows.append((p.stem,len(v),len(faces)))
assert len(rows)==12
print('Independent OBJ reparse PASS:',rows)
