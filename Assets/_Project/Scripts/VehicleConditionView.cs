using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // The existing glazing is a loft, not separate pane meshes, so lay the
        // cracks directly on its actual four sloped/side surfaces. All stages
        // are generated once, owned by the same streamed car rig as its loft.
        void BuildWindowCondition(CarRig rig,Vehicle vehicle,float rear,float back,float roof)
        {
            int variation=VehicleConditionAppearance.Pattern(vehicle.id);
            Vector3[] vertices=new Vector3[4];
            Transform[] stages=rig.windowStages=new Transform[VehicleConditionAppearance.MaxWindowMeshes];
            for(int stage=0;stage<stages.Length;stage++)
            {
                var pts=new List<Vector3>();var tris=new List<int>();
                void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
                {
                    int n=pts.Count;pts.Add(a);pts.Add(b);pts.Add(c);pts.Add(d);
                    // The original loft is opaque; these tiny glass edges and
                    // cracks should read from both sides without extra material.
                    tris.Add(n);tris.Add(n+1);tris.Add(n+2);tris.Add(n);tris.Add(n+2);tris.Add(n+3);
                    int backFace=pts.Count;pts.Add(a);pts.Add(d);pts.Add(c);pts.Add(b);
                    tris.Add(backFace);tris.Add(backFace+1);tris.Add(backFace+2);tris.Add(backFace);tris.Add(backFace+2);tris.Add(backFace+3);
                }
                Vector3 At(float x,float y)=>Vector3.Lerp(Vector3.Lerp(vertices[0],vertices[1],x),Vector3.Lerp(vertices[2],vertices[3],x),y);
                void Line(float ax,float ay,float bx,float by,float width)
                {
                    float dx=bx-ax,dy=by-ay,n=Mathf.Sqrt(dx*dx+dy*dy);
                    if(n<.0001f)return;
                    float u=-dy/n*width,v=dx/n*width;
                    Quad(At(ax-u,ay-v),At(ax+u,ay+v),At(bx+u,by+v),At(bx-u,by-v));
                }
                void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int panel)
                {
                    vertices[0]=a;vertices[1]=b;vertices[2]=c;vertices[3]=d;
                    float x=.29f+.095f*((variation+panel*3)%5),y=.34f+.09f*((variation+panel)%3);
                    if(stage==2)
                    {
                        // Short edge remnants only; leave the center and the
                        // full aperture visually open once the actual windows fail.
                        Quad(At(.02f,.04f),At(.20f,.04f),At(.12f,.20f),At(.04f,.09f));
                        Quad(At(.79f,.97f),At(.96f,.97f),At(.96f,.79f),At(.86f,.90f));
                        if((variation+panel)%2==0)Quad(At(.04f,.72f),At(.04f,.90f),At(.13f,.83f),At(.16f,.72f));
                        return;
                    }
                    if(stage==0 && panel!=(variation%4) && panel!=0)return;
                    Line(x,y,.07f,.12f,.006f);
                    Line(x,y,.92f,.81f,.006f);
                    Line(x,y,x+.16f,.12f,.006f);
                    Line(x,y,.12f,.81f,.005f);
                    if(stage==0)return;
                    Line(x,y,.87f,.23f,.006f);
                    Line(x,y,x-.04f,.94f,.006f);
                    Line(x-.13f,y-.10f,x+.13f,y-.12f,.005f);
                    Line(x+.13f,y-.12f,x+.17f,y+.13f,.005f);
                    Line(x+.17f,y+.13f,x-.10f,y+.14f,.005f);
                }
                // Windshield and rear screen are the upper sloping faces of
                // the existing loft, with a tiny outward offset above its mesh.
                Panel(new Vector3(-.69f*.9f,roof-.045f+.009f,.42f),
                    new Vector3(.69f*.9f,roof-.045f+.009f,.42f),
                    new Vector3(-.78f*.9f,.84f+.009f,1.17f),
                    new Vector3(.78f*.9f,.84f+.009f,1.17f),0);
                Panel(new Vector3(-.707f*.9f,roof-.04f+.009f,back),
                    new Vector3(.707f*.9f,roof-.04f+.009f,back),
                    new Vector3(-.8f*.9f,.89f+.009f,rear),
                    new Vector3(.8f*.9f,.89f+.009f,rear),1);
                for(int side=-1;side<=1;side+=2)
                {
                    float z0=back,z1=.42f,h0=roof-.04f,h1=roof-.045f;
                    float top0=h0-.17f*(h0-.8f),top1=h1-.17f*(h1-.8f);
                    Panel(new Vector3(side*(.707f+.009f),.8f+.17f*(h0-.8f),z0),
                        new Vector3(side*(.69f+.009f),.8f+.17f*(h1-.8f),z1),
                        new Vector3(side*(.707f+.009f),top0,z0),
                        new Vector3(side*(.69f+.009f),top1,z1),side<0?2:3);
                }
                var go=new GameObject(stage==0?"Window hairline cracks":stage==1?"Window fracture network":"Broken window edge remnants");
                var t=stages[stage]=go.transform;t.SetParent(rig.shell,false);
                // Match the already authored crushed/burned loft's dimensions.
                t.localScale=rig.glass.localScale;
                var m=new Mesh{name=go.name};m.SetVertices(pts);m.SetTriangles(tris,0);m.RecalculateNormals();m.RecalculateBounds();
                rig.meshes.Add(m);go.AddComponent<MeshFilter>().sharedMesh=m;
                var mesh=go.AddComponent<MeshRenderer>();mesh.sharedMaterial=Enamel(stage==2?0x57767a:0x82999a);
                mesh.shadowCastingMode=ShadowCastingMode.Off;go.SetActive(false);
            }
            BuildGlassFrostPattern(rig,vehicle,rear,back,roof);
        }
        void BuildGlassFrostPattern(CarRig rig,Vehicle v,float rear,float back,float roof)
        {
            if((v.type!=0&&v.type!=1)||v.Ruined)return;
            var points=new List<Vector3>();var triangles=new List<int>();
            float variation=VehicleConditionAppearance.Pattern(v.id);
            void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int side)
            {
                Vector3 At(float u,float t)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(c,d,u),t);
                void Shard(float x,float y,float w,float h)
                {
                    int n=points.Count;
                    points.Add(At(x,y));points.Add(At(x+w,y+.008f));points.Add(At(x+w*.4f,y+h));
                    bool reverse=Vector3.Cross(points[n+1]-points[n],points[n+2]-points[n]).y<0;
                    triangles.Add(n);triangles.Add(n+(reverse?2:1));triangles.Add(n+(reverse?1:2));
                }
                for(int i=0;i<12;i++)
                {
                    float x=.045f+i*.075f;
                    float h=.025f+.06f*((int)(i*7+variation+side*3)%5)/4f;
                    Shard(x,.025f,.028f,h);Shard(x,.97f,-.022f,-h);
                }
                for(int i=0;i<6;i++)
                {
                    float y=.11f+i*.14f,extent=.025f+.045f*((int)(i*11+variation)%4)/3f;
                    Shard(.02f,y,extent,.029f);Shard(.98f,y,-extent,.031f);
                }
            }
            // Match the original sloping windshield and rear loft geometry.
            Panel(new Vector3(-.69f*.9f,roof-.045f+.014f,.42f),new Vector3(.69f*.9f,roof-.045f+.014f,.42f),
                new Vector3(-.78f*.9f,.84f+.014f,1.17f),new Vector3(.78f*.9f,.84f+.014f,1.17f),0);
            Panel(new Vector3(-.707f*.9f,roof-.04f+.014f,back),new Vector3(.707f*.9f,roof-.04f+.014f,back),
                new Vector3(-.8f*.9f,.89f+.014f,rear),new Vector3(.8f*.9f,.89f+.014f,rear),1);
            var obj=new GameObject("Crystalline frost at glass edges");var t=rig.frostPattern=obj.transform;t.SetParent(rig.shell,false);t.localScale=rig.glass.localScale;
            var mesh=new Mesh{name=obj.name};mesh.SetVertices(points);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();rig.meshes.Add(mesh);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;var view=obj.AddComponent<MeshRenderer>();view.sharedMaterial=Enamel(0xbacccb);view.shadowCastingMode=ShadowCastingMode.Off;obj.SetActive(false);
        }
        void UpdateGlassFrost(CarRig rig,Vehicle vehicle)
        {
            float frost=VehicleGlassFrostAppearance.Weight(vehicle);
            if(Mathf.Abs(rig.frostWeight-frost)<.008f&&frost!=0)return;
            if(rig.frostWeight==0&&frost==0)return;
            rig.frostWeight=frost;var r=rig.glass.GetComponent<Renderer>();
            if(rig.frostPattern)rig.frostPattern.gameObject.SetActive(frost>.18f);
            if(frost<=0){r.SetPropertyBlock(null);return;}
            rig.frostBlock??=new MaterialPropertyBlock();
            var block=rig.frostBlock;var material=r.sharedMaterial;
            block.SetColor("_BaseColor",Color.Lerp(material.GetColor("_BaseColor"),Tint(0xb8ced0),frost*.82f));
            block.SetFloat("_Smoothness",Mathf.Lerp(material.GetFloat("_Smoothness"),.12f,frost));
            r.SetPropertyBlock(block);
            if(rig.frostPattern&&rig.frostPattern.gameObject.activeSelf)
            {
                block.SetColor("_BaseColor",Color.Lerp(Tint(0x657b80),Tint(0xd5e4df),frost));block.SetFloat("_Smoothness",.10f);
                rig.frostPattern.GetComponent<Renderer>().SetPropertyBlock(block);
            }
        }
        void UpdateWindowCondition(CarRig rig,Vehicle vehicle)
        {
            var next=VehicleConditionAppearance.Windows(vehicle);
            if(rig.windowLookInitialized&&next==rig.windowLook)return;
            rig.windowLookInitialized=true;rig.windowLook=next;
            rig.glass.gameObject.SetActive(next!=WindowLook.Missing);
            if(rig.cabinDetail)rig.cabinDetail.gameObject.SetActive(next==WindowLook.Missing);
            // Preserve the original burnt glass material instead of replacing
            // charred coachwork with normal blue glass every frame.
            rig.glass.GetComponent<Renderer>().sharedMaterial=Enamel(vehicle.wreck==Wreck.Burnt?0x18191b:0x20343b);
            for(int i=0;i<rig.windowStages.Length;i++)rig.windowStages[i].gameObject.SetActive((int)next==i+1);
        }
    }
}
