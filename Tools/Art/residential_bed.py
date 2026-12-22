"""Original domestic single bed: visible joinery, mattress piping, folded quilt
and a soft pillow. Fits the existing 2.10 x .93 metre authored collision."""
from pathlib import Path
exec(Path(__file__).with_name('medical_equipment.py').read_text().split('export("MedicalHeadwall"')[0])
P.update({'ResidenceBedFrame':(.29,.20,.14,1),'ResidenceBedSlat':(.42,.30,.20,1),
          'ResidenceBedTicking':(.64,.61,.54,1),'ResidenceBedLinen':(.78,.72,.61,1),
          'ResidenceBedQuilt':(.32,.40,.35,1),'ResidenceBedSeam':(.23,.29,.25,1)})
frame,slat,tick,linen,quilt,seam='ResidenceBedFrame','ResidenceBedSlat','ResidenceBedTicking','ResidenceBedLinen','ResidenceBedQuilt','ResidenceBedSeam'
def soft_quilt():
 # One continuous stitched textile volume, with low padded panels and
 # slight asymmetric age-related folds rather than rigid separate tiles.
 nx,ny=24,16;verts=[];faces=[]
 for side in range(2):
  for i in range(nx+1):
   u=i/nx
   for j in range(ny+1):
    v=j/ny
    seamrise=abs(math.sin(u*math.pi*6)*math.sin(v*math.pi*4))**.72
    wrinkles=.004*math.sin(u*math.pi*8+v*4)*math.sin(v*math.pi)
    z=.55+.027*seamrise+wrinkles if side==0 else .516
    verts.append((-.21+u*1.17,-.418+v*.836,z))
 stride=ny+1;sheet=(nx+1)*stride
 for i in range(nx):
  for j in range(ny):
   a=i*stride+j;quad=(a,a+stride,a+stride+1,a+1)
   faces.append(quad);faces.append(tuple(k+sheet for k in reversed(quad)))
 loop=[i*stride for i in range(nx+1)]+[nx*stride+j for j in range(1,ny+1)]+[i*stride+ny for i in range(nx-1,-1,-1)]+[j for j in range(ny-1,0,-1)]
 for k,a in enumerate(loop):
  c=loop[(k+1)%len(loop)];faces.append((c,a,a+sheet,c+sheet))
 mesh=b.data.meshes.new('Continuous stitched quilt');mesh.from_pydata(verts,[],faces);mesh.update()
 obj=b.data.objects.new('Continuous stitched quilt',mesh);b.context.collection.objects.link(obj);mesh.materials.append(mat(quilt))
 uv=mesh.uv_layers.new()
 for poly in mesh.polygons:
  poly.use_smooth=len(poly.vertices)==4
  for li in poly.loop_indices:
   pt=mesh.vertices[mesh.loops[li].vertex_index].co
   uv.data[li].uv=(pt.x*1.3,pt.y*1.3)
def pillow():
 b.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,location=(-.73,0,.574))
 o=b.context.object;o.name='Soft feather pillow'
 def shape(a,p):return math.copysign(abs(a)**p,a)
 for v in o.data.vertices:
  x,y,z=v.co
  v.co=(shape(x,.49)*.188,shape(y,.48)*.335,shape(z,.78)*.058)
 o.data.update();o.data.materials.append(mat(linen))
 for f in o.data.polygons:f.use_smooth=True
def bed():
 # Head at negative X, length along the original authored horizontal axis.
 for x in (-.994,.994):
  for y in (-.40,.40):
   B('Solid wood leg and post',x,y,.20,.09,.09,.40,frame,.012)
 for y in (-.416,.416): B('Exposed bed side rail',0,y,.27,1.95,.066,.18,frame,.012)
 for x in (-.986,.986): B('End rail',x,0,.28,.067,.85,.16,frame,.012)
 for x in (-.78,-.52,-.26,0,.26,.52,.78): B('Wood mattress support slat',x,0,.342,.15,.79,.04,slat,.004)
 B('Headboard lower panel',-1.00,0,.52,.067,.89,.36,frame,.015)
 B('Headboard inset field',-.960,0,.53,.022,.67,.25,slat,.012)
 B('Rounded headboard cap',-1.00,0,.724,.081,.91,.045,frame,.008)
 B('Footboard raised rail',1.00,0,.41,.065,.89,.13,frame,.012)
 B('Rounded cloth mattress',0,0,.423,1.92,.82,.16,tick,.035)
 for y in (-.406,.406):
  B('Bound mattress welt',0,y,.477,1.79,.014,.013,linen,.003)
 B('Faded fitted bedsheet',-.53,0,.506,.78,.80,.035,linen,.007)
 # The quilt rises toward the head, with irregular padded folds that are
 # individually closed meshes and do not protrude beyond the bed envelope.
 soft_quilt()
 B('Folded turned-down blanket',-.244,0,.584,.14,.84,.052,linen,.012)
 for y in (-.411,.411):
  B('Quilt side binding',.38,y,.548,1.16,.028,.028,seam,.005)
 pillow()
export('ResidenceSingleBed',lambda:centered(bed),[(2.07,2.09),(.90,.92),(.74,.75)],[frame,slat,tick,linen,quilt,seam],6000)
