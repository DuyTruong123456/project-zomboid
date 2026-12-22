using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform militaryPerimeter;
        Expedition militaryPerimeterRun;
        bool militaryPerimeterEconomy;
        readonly List<Mesh> militaryPerimeterMeshes=new();
        // Weathered prefabricated relief compound. Existing grid walls and
        // existing furniture remain the exact same physical game objects.
        void DressMilitaryCompound(Chunk c)
        {
            var h=c.parcel;if(!MilitaryCompoundAppearance.Supports(h.id))return;
            c.militaryPainted=new List<Renderer>();
            void TintModel(Transform model,int color,bool multiply)
            {
                if(!model)return;
                foreach(var r in model.GetComponentsInChildren<MeshRenderer>())
                {
                    var materials=r.sharedMaterials;
                    for(int i=0;i<materials.Length;i++)
                    {
                        var m=materials[i];if(!m||!m.HasProperty("_BaseColor"))continue;
                        Color target=Tint(color),baseColor=m.GetColor("_BaseColor");
                        var block=new MaterialPropertyBlock();
                        block.SetColor("_BaseColor",multiply?baseColor*target:target);
                        block.SetFloat("_Smoothness",.10f);r.SetPropertyBlock(block,i);
                    }
                    c.militaryPainted.Add(r);
                }
            }
            // The new walls use distinct actual original exterior panel and
            // interior materials rather than repainting every material slot.
            if(c.roof)TintModel(c.roof,0xb3b8aa,true);
            if(c.detailed)
            {
                var floor=VisualMesh("Quad");floor.name="Fort actual institutional floor";
                c.tiles=floor.transform;c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
                c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
                floor.GetComponent<Renderer>().sharedMaterial=art.FortFloorFinish(h.id==Parcel.MilitaryAidStore);
            }
            // A single faded station sign on an actual south wall, never across
            // its entrance. It disappears with the foreground cutaway.
            int index=-1;
            for(int i=0;i<h.walls.Count;i++)
            {
                var b=h.walls[i];if(Mathf.Abs(b.z-(h.z-h.d))>.20f||b.w<=b.d||b.w<1.4f)continue;
                if(index<0||b.w>h.walls[index].w)index=i;
            }
            if(index<0)return;
            var chosen=h.walls[index];var rr=c.walls[index].GetComponentsInChildren<Renderer>();
            if(rr.Length==0)return;var bounds=rr[0].bounds;
            foreach(var r in rr)bounds.Encapsulate(r.bounds);
            var sign=c.militarySign=new GameObject("Fort Ashfall station identity").transform;
            sign.position=new Vector3(chosen.x,h.Elevation+2.12f,bounds.min.z-.028f);
            c.facade.Add(sign);
            float width=Mathf.Min(3.25f,chosen.w*.82f);
            Transform Part(string name,Vector3 at,Vector3 size,int color)
            {
                var t=Structure(sign,at,size,color);t.name=name;
                t.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;return t;
            }
            Part("Weathered relief sign",Vector3.zero,new Vector3(width,.55f,.074f),0x4a5147);
            for(int side=-1;side<=1;side+=2)
                Part("Corroded sign mount",new Vector3(side*width*.46f,0,-.046f),new Vector3(.035f,.48f,.026f),0x876d4b);
            var words=new GameObject("Fort Ashfall weathered stencil").AddComponent<TextMesh>();
            words.transform.SetParent(sign,false);words.transform.localPosition=new Vector3(0,0,-.048f);
            words.anchor=TextAnchor.MiddleCenter;words.alignment=TextAlignment.Center;
            words.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");words.GetComponent<MeshRenderer>().sharedMaterial=words.font.material;
            words.fontSize=57;words.fontStyle=FontStyle.Bold;words.text=MilitaryCompoundAppearance.Sign(h.id).Replace(" / ","\n");
            words.characterSize=Mathf.Min(.074f,width/96f);words.color=Tint(0xd6cfad);
            if(c.detailed)
            {
                // Thin panel joints stay over the real wall; no projection or
                // geometry on the doorway / play space.
                for(int i=-1;i<=1;i+=2)
                    Part("Prefab panel / rust seam",new Vector3(i*width*.40f,-.39f,.012f),new Vector3(.025f,.28f,.024f),0x88765c);
            }
        }
        void ReleaseMilitaryCompound(Chunk c)
        {
            if(c.militaryPainted!=null)
                foreach(var r in c.militaryPainted)
                    if(r)for(int i=0;i<r.sharedMaterials.Length;i++)r.SetPropertyBlock(null,i);
            if(c.militarySign){c.militarySign.gameObject.SetActive(false);Destroy(c.militarySign.gameObject);}
        }
        void ReleaseMilitaryPerimeter()
        {
            if(militaryPerimeter){militaryPerimeter.gameObject.SetActive(false);Destroy(militaryPerimeter.gameObject);}
            foreach(var mesh in militaryPerimeterMeshes)if(mesh)Destroy(mesh);
            militaryPerimeterMeshes.Clear();militaryPerimeter=null;militaryPerimeterRun=null;
        }
        void UpdateMilitaryPerimeter()
        {
            var h=game.ByKey(75);
            bool nearby=h!=null&&game.level==0&&game.Range(h.x,h.z)<60;
            if(!nearby){if(militaryPerimeter)militaryPerimeter.gameObject.SetActive(false);return;}
            if(militaryPerimeterRun!=game||militaryPerimeterEconomy!=economy){ReleaseMilitaryPerimeter();militaryPerimeterRun=game;militaryPerimeterEconomy=economy;}
            if(militaryPerimeter){militaryPerimeter.gameObject.SetActive(true);return;}
            militaryPerimeter=new GameObject("Fort Ashfall perimeter / actual boundary blocks").transform;
            militaryPerimeter.position=new Vector3(h.x,-.08f,h.z);
            var frame=new List<CombineInstance>();var panel=new List<CombineInstance>();
            var cube=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            foreach(var b in h.grounds)
                foreach(var p in MilitaryCompoundAppearance.Fence(b,economy))
                {
                    var instance=new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(new Vector3(p.X-h.x,p.Y,p.Z-h.z),
                        Quaternion.identity,new Vector3(p.W,p.H,p.D))};
                    (p.Frame?frame:panel).Add(instance);
                }
            void Batch(string name,List<CombineInstance> pieces,int color)
            {
                if(pieces.Count==0)return;
                var mesh=new Mesh{name=name};mesh.CombineMeshes(pieces.ToArray(),true,true);mesh.RecalculateBounds();
                militaryPerimeterMeshes.Add(mesh);var obj=new GameObject(name);obj.transform.SetParent(militaryPerimeter,false);
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=DecayFinish(color);
                r.shadowCastingMode=ShadowCastingMode.Off;
            }
            Batch("Fort Ashfall weathered fence framework",frame,0x595d52);
            Batch("Fort Ashfall faded olive fence screens",panel,0x74785f);
        }
    }
}
