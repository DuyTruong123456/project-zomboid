using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Shared physical finishes over the real foundation, clipped to the
        // actual divided rooms and stair opening. No extra collision surfaces;
        // room masks remain above these panels and hide unrevealed areas.
        void DressResidentialIdentity(Chunk c,Rect? stairwell)
        {
            if(!c.detailed||!ResidentialIdentity.ArtEligible(c.parcel))return;
            var h=c.parcel;var root=new GameObject("Residential room finishes").transform;
            root.position=new Vector3(h.x,h.Elevation+.058f,h.z);
            c.residenceInterior=root;
            foreach(var patch in ResidentialIdentity.FloorPlan(h))
            {
                var vertices=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
                void Add(float l,float r,float b,float t)
                {
                    if(r-l<.004f||t-b<.004f)return;
                    int n=vertices.Count;
                    foreach(var v in new[]{new Vector3(l-h.x,0,b-h.z),new Vector3(l-h.x,0,t-h.z),
                        new Vector3(r-h.x,0,t-h.z),new Vector3(r-h.x,0,b-h.z)})
                    {vertices.Add(v);uv.Add(new Vector2(v.x*.70f,v.z*.70f));}
                    indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
                }
                if(stairwell.HasValue)
                {
                    var hole=stairwell.Value;float l=Mathf.Max(patch.left,hole.xMin),r=Mathf.Min(patch.right,hole.xMax);
                    float b=Mathf.Max(patch.back,hole.yMin),t=Mathf.Min(patch.front,hole.yMax);
                    if(l<r&&b<t)
                    {
                        Add(patch.left,l,patch.back,patch.front);Add(r,patch.right,patch.back,patch.front);
                        Add(l,r,patch.back,b);Add(l,r,t,patch.front);
                    }
                    else Add(patch.left,patch.right,patch.back,patch.front);
                }
                else Add(patch.left,patch.right,patch.back,patch.front);
                if(vertices.Count==0)continue;
                var mesh=new Mesh{name="Residential floor "+patch.finish};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();c.residenceFloorMeshes.Add(mesh);
                var panel=new GameObject(mesh.name);panel.transform.SetParent(root,false);
                panel.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=panel.AddComponent<MeshRenderer>();renderer.sharedMaterial=RegionalFacilityArchitecture.ServiceFloor(h,patch)?(RegionalFacilityArchitecture.SchoolExterior(h)?TiledFloor(2):(RegionalFacilityArchitecture.Playground(h)||RegionalFacilityArchitecture.TerraceShop(h))?art.ResidenceFloorFinish(ResidenceFinish.CreamVinyl):art.FireFloorFinish(false)):art.ResidenceFloorFinish(patch.finish);
                renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            root.gameObject.SetActive(false);
        }
        void ReleaseResidentialIdentity(Chunk c)
        {
            if(c.residenceInterior)Destroy(c.residenceInterior.gameObject);
            foreach(var mesh in c.residenceFloorMeshes)if(mesh)Destroy(mesh);
            c.residenceFloorMeshes.Clear();c.residenceInterior=null;
        }
        void DressResidentialFurnishings(Chunk c)
        {
            if(!c.detailed||economy||!ResidentialIdentity.ArtEligible(c.parcel))return;
            int style=ResidentialIdentity.Palette(c.parcel);
            int count=0;
            foreach(var p in c.props)
            {
                if(count>=3)break;
                var f=p.o;
                FortInteriorDressing.Detail D(string model,string label,float x,float z,float w,float h,float d,int tint,float yaw=0)
                    =>new FortInteriorDressing.Detail(model,label,x,z,new Vector3(w,h,d),tint,yaw);
                FortInteriorDressing.Detail[] specs=null;float? support=null;
                if(f.kind==Fixture.Sofa)
                {
                    // Actual Couch source seat top is .456m, not its raised
                    // backrest. Fit the cushion footprint inside the seat.
                    support=.456f;
                    specs=new[]{D("throw_pillows_01","Creased upholstery cushion",style%2==0?-.25f:.25f,-.08f,.32f,.13f,.28f,style%2==0?0x8d9b94:0xc5ad96,style%2==0?18:-14)};
                }
                else if(f.kind is Fixture.Table or Fixture.Desk or Fixture.Drawer && !c.parcel.items.Exists(q=>q!=f&&q.height>0&&
                    Mathf.Abs(q.x-f.x)<.28f&&Mathf.Abs(q.z-f.z)<.28f))
                {
                    // Only a genuinely clear support. Do not duplicate the
                    // real lunch tin, clock, radio or computer atop a cabinet.
                    if(style%2==0)specs=new[]{D("Linen","Collapsed household cloth",-.16f,.13f,.22f,.037f,.17f,0xc0b9a4,12)};
                    else specs=new[]{D("Journal","Old household album",.14f,.10f,.17f,.028f,.20f,0xb9a693,-19)};
                }
                if(specs==null)continue;
                p.residentialDressing=FortInteriorDressing.AttachPlan(f,p.model,name=>art.HasModel(name)?art.Place(name,Vector3.zero):null,
                    specs,"Residential household effects",support);
                if(p.residentialDressing)count++;
            }
        }
    }
}
