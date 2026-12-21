using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    // Pure, deterministic identity and light patterns: no dependence on global random
    // state, scene-stream order or saved gameplay state.
    public static class ApocalypseLook
    {
        public static uint Seed(int id,int channel)
        {
            unchecked
            {
                uint n=(uint)id*0x9e3779b9u+(uint)channel*0x85ebca6bu;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;return n^(n>>16);
            }
        }
        public static float Sample(int id,int channel)=>(Seed(id,channel)&0xffffu)/65535f;
        public static int LampCondition(int id)
        {
            uint roll=Seed(id,73)%10u;
            return roll<2?0:roll<7?1:2; // dead, damaged, healthy
        }
        public static float LampLevel(int id,float seconds,bool powered,bool dark,float flash=1f)
        {
            if(!powered || !dark)return 0;
            int state=LampCondition(id);
            if(state==0)return 0;
            if(state==2)return 1;
            float cycle=2.2f+Sample(id,82)*1.6f;
            float phase=Mathf.Repeat(seconds+Sample(id,83)*cycle,cycle)/cycle;
            // One broad drop per cycle with soft recovery rather than a fast strobe.
            float dip=Mathf.SmoothStep(0,1,Mathf.Abs(phase-.46f)/.14f);
            return Mathf.Lerp(.58f,.08f+.87f*dip,Mathf.Clamp01(flash));
        }
        public static bool IsAshTerrace(Parcel h)=>h.zone==3;
        public static string Graffiti(int id)=> (Seed(id,29)%5u) switch
        {
            0=>"WE WERE|HERE",1=>"NO ONE|CAME",2=>"STAY|TOGETHER",3=>"STILL|ALIVE",_=>"DONT|FORGET"
        };
    }

    public sealed partial class GameBootstrapper
    {
        sealed class DecayDecor
        {
            public readonly List<Transform> roots=new();
            public readonly List<Mesh> meshes=new();
            public Light lamp;
            public Renderer lens;
        }
        readonly Dictionary<int,Material> decayFinishes=new();
        Material DecayFinish(int color)
        {
            if(decayFinishes.TryGetValue(color,out var material))return material;
            material=new Material(surface){name="Weathered paint "+color.ToString("X6")};
            material.color=Tint(color);material.SetFloat("_Smoothness",.06f);material.SetFloat("_Metallic",0);
            return decayFinishes[color]=material;
        }
        // Each exterior wall patch or small floor patch is a single mesh; at most
        // three materials, no colliders, no new gameplay objects or loot.
        sealed class DecayMesh
        {
            public readonly List<Vector3> vertices=new();
            public readonly List<int>[] indices={new(),new(),new()};
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint)
            {
                int n=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
                // Give each side its own vertices; opposing shared normals would cancel.
                vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
                indices[tint].AddRange(new[]{n,n+1,n+2,n,n+2,n+3,n+6,n+5,n+4,n+7,n+6,n+4});
            }
            public Mesh Build()
            {
                var m=new Mesh{name="Weathering patch"};m.SetVertices(vertices);m.subMeshCount=3;
                for(int i=0;i<3;i++)m.SetTriangles(indices[i],i);
                m.RecalculateNormals();m.RecalculateBounds();return m;
            }
        }
        Transform DecayNode(Chunk c,string label,Vector3 pos,Transform parent=null)
        {
            var node=new GameObject(label).transform;node.position=pos;
            if(parent)node.SetParent(parent,true);
            c.decay.roots.Add(node);return node;
        }
        Transform DecayPatch(Chunk c,DecayMesh paint,string label,Vector3 anchor,Transform parent,int a,int b,int d)
        {
            var t=DecayNode(c,label,anchor,parent);
            var m=paint.Build();c.decay.meshes.Add(m);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
            var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterials=new[]{DecayFinish(a),DecayFinish(b),DecayFinish(d)};
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
            return t;
        }
        // A small hand-painted stencil alphabet. It remains readable from street
        // camera distance and has no texture or font dependency.
        static string Ink(char c)=>c switch
        {
            'A'=>"010101111101101",'B'=>"110101110101110",'C'=>"011100100100011",
            'D'=>"110101101101110",'E'=>"111100110100111",'F'=>"111100110100100",
            'G'=>"011100101101011",'H'=>"101101111101101",'I'=>"111010010010111",
            'L'=>"100100100100111",'M'=>"101111111101101",'N'=>"101111111111101",
            'O'=>"010101101101010",'R'=>"110101110101101",'S'=>"011100010001110",
            'T'=>"111010010010010",'U'=>"101101101101111",'V'=>"101101101101010",
            'W'=>"101101111111101",'Y'=>"101101010010010",_=>"000000000000000"
        };
        void WallDecay(Chunk c,int index,bool right,bool tag)
        {
            var h=c.parcel;var wall=c.walls[index];var b=h.walls[index];
            var renderers=wall.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0)return;
            Bounds bounds=renderers[0].bounds;
            for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);
            float width=right?b.d:b.w;
            if(width<1.8f)return;
            // The model may be thicker than its gameplay footprint; sit just beyond
            // the actual mesh skin. Parent to the wall so marks follow cutaways.
            Vector3 origin=right?new Vector3(bounds.max.x+.012f,h.Elevation,b.z):
                                      new Vector3(b.x,h.Elevation,bounds.min.z-.012f);
            Vector3 across=right?Vector3.forward:Vector3.right;
            Vector3 up=Vector3.up;int seed=h.id*17+index;
            var mesh=new DecayMesh();
            Vector3 P(float x,float y)=>across*x+up*y;
            void Stripe(float x,float y,float w,float len,int shade,float slant=0)
                =>mesh.Quad(P(x-w*.5f,y),P(x+w*.5f,y),P(x+w*.37f+slant,y+len),P(x-w*.33f+slant,y+len),shade);
            float edge=width*.44f;
            float damp=ApocalypseLook.IsAshTerrace(h)?1.35f:1f;
            int count=economy?4:9;
            for(int i=0;i<count;i++)
            {
                float x=(ApocalypseLook.Sample(seed,i*5)-.5f)*edge*2;
                float a=ApocalypseLook.Sample(seed,i*5+1);
                float len=(.28f+a*.66f)*damp;
                Stripe(x,.10f+a*.11f,.15f+a*.22f,len,i%2,(a-.5f)*.16f);
            }
            for(int i=0;i<(economy?2:4);i++)
            {
                float x=(ApocalypseLook.Sample(seed,50+i)-.5f)*edge*2;
                Stripe(x,2.38f-(.22f+i*.11f),.045f+.018f*i,.25f+i*.075f,1,.02f);
            }
            // Hairline masonry crack: three irregular segments and a tiny branch.
            float cx=(ApocalypseLook.Sample(seed,67)-.5f)*edge*1.45f;
            void Crack(float x,float y,float a,float dy)
            {
                float thick=.013f;
                mesh.Quad(P(x-thick,y),P(x+thick,y),P(x+a+thick,y+dy),P(x+a-thick,y+dy),0);
            }
            Crack(cx,.52f,.12f,.38f);Crack(cx+.12f,.90f,-.055f,.29f);Crack(cx+.065f,1.19f,.18f,.26f);
            Crack(cx+.12f,.90f,.25f,.15f);
            if(tag)
            {
                string[] lines=ApocalypseLook.Graffiti(h.id).Split('|');
                float steer=width*.04f,cell=Mathf.Min(.108f,(width-.54f)/(Math.Max(lines[0].Length,lines[1].Length)*4f));
                for(int row=0;row<lines.Length;row++)
                {
                    string line=lines[row];float left=steer-(line.Length*4-1)*cell*.5f;
                    for(int letter=0;letter<line.Length;letter++)
                    {
                        string pixels=Ink(line[letter]);
                        for(int y=0;y<5;y++)for(int x=0;x<3;x++)
                        {
                            if(pixels[y*3+x]!='1')continue;
                            // Tiny hand-painted unevenness without obscuring the letter.
                            float j=(ApocalypseLook.Sample(seed,100+row*400+letter*20+y*3+x)-.5f)*cell*.09f;
                            float lx=left+(letter*4+x)*cell+j;
                            float ly=1.77f-row*cell*6.4f-y*cell+j;
                            float s=cell*.93f;
                            mesh.Quad(P(lx,ly),P(lx+s,ly),P(lx+s,ly+s),P(lx,ly+s),2);
                        }
                    }
                    // Lower, slightly irregular spray trail.
                    Stripe(left+line.Length*2*cell,1.72f-row*cell*6.4f-5*cell,.26f*line.Length*cell,.02f,2,.08f);
                }
            }
            DecayPatch(c,mesh,tag?"Ash terraces mural":"Damp plaster and rust",origin,wall,0x62594b,0x827a5e,h.id%2==0?0x9eb8a7:0xc5a490);
        }
        void IndoorTraces(Chunk c)
        {
            var h=c.parcel;
            if(h.plan>Plan.Flat && h.plan!=Plan.Cabin && h.plan!=Plan.Office && h.plan!=Plan.Ward && h.plan!=Plan.Diner)return;
            var fixture=h.Find(Fixture.Table)??h.Find(Fixture.Desk)??h.Find(Fixture.Bed);
            if(fixture==null)return;
            var stair=h.Find(Fixture.Stairs);
            float x=fixture.X+.46f,z=fixture.Z-.62f;
            if(!h.Contains(x,z) || stair!=null && Expedition.Distance(x,z,stair.X,stair.Z)<2.2f)return;
            var m=new DecayMesh();int seed=h.id;
            for(int i=0;i<(economy?3:6);i++)
            {
                float a=(ApocalypseLook.Sample(seed,200+i*4)-.5f)*.66f;
                float b=(ApocalypseLook.Sample(seed,201+i*4)-.5f)*.56f;
                float w=.08f+ApocalypseLook.Sample(seed,202+i*4)*.12f;
                float d=.10f+ApocalypseLook.Sample(seed,203+i*4)*.13f;
                var q=Quaternion.Euler(0,ApocalypseLook.Sample(seed,220+i)*180,0);
                Vector3 V(float p,float s)=>new Vector3(a,.003f*i,b)+q*new Vector3(p,0,s);
                m.Quad(V(-w,-d),V(w,-d),V(w,d),V(-w,d),i%3);
            }
            var patch=DecayPatch(c,m,"Scattered household papers and packing",new Vector3(x,h.Elevation+.09f,z),null,0xb2a58a,0x827663,0x706c5c);
            c.indoor.Add(patch);
        }
        void DamagedPorchLamp(Chunk c,int index)
        {
            var h=c.parcel;var wall=c.walls[index];var b=h.walls[index];
            if(h.below!=null || b.w<1.9f || h.id%3==0)return;
            var renderers=wall.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0)return;
            Bounds bounds=renderers[0].bounds;
            for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);
            var mount=DecayNode(c,"Damaged porch light",new Vector3(b.x+b.w*.25f,h.Elevation+2.1f,bounds.min.z-.08f),wall);
            Transform Part(string name,Vector3 local,Vector3 scale,Material material)
            {
                var part=VisualMesh("Cube").transform;part.name=name;part.SetParent(mount,false);
                part.localPosition=mount.InverseTransformVector(local);
                // Scale against wall-parent distortion, keeping a compact fixture.
                var ws=mount.lossyScale;
                part.localScale=new Vector3(scale.x/Mathf.Max(.001f,Mathf.Abs(ws.x)),scale.y/Mathf.Max(.001f,Mathf.Abs(ws.y)),scale.z/Mathf.Max(.001f,Mathf.Abs(ws.z)));
                var r=part.GetComponent<Renderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;return part;
            }
            Part("Rusty lamp housing",Vector3.zero,new Vector3(.37f,.26f,.19f),DecayFinish(0x635042));
            var lens=Part("Clouded amber lens",new Vector3(0,0,-.115f),new Vector3(.26f,.15f,.05f),Enamel(0x5c4c38));
            c.decay.lens=lens.GetComponent<Renderer>();
            var lamp=c.decay.lamp=Bulb("Failing porch lamp",mount.position+new Vector3(0,-.1f,-.24f),Tint(0xedb075),6f,0);
            lamp.transform.SetParent(mount,true);lamp.shadows=LightShadows.None;lamp.enabled=false;
        }
        void DressApocalypse(Chunk c)
        {
            var h=c.parcel;
            if(!c.detailed)return; // no extra meshes or local lights in far shells
            c.decay=new DecayDecor();
            int right=-1,front=-1;float longest=0,sideLength=0;
            for(int i=0;i<h.walls.Count;i++)
            {
                var b=h.walls[i];
                if(Mathf.Abs(b.z-(h.z-h.d))<.20f && b.w>b.d && b.w>longest){front=i;longest=b.w;}
                if(Mathf.Abs(b.x-(h.x+h.w))<.20f && b.d>b.w && b.d>sideLength){right=i;sideLength=b.d;}
            }
            bool terraces=ApocalypseLook.IsAshTerrace(h);
            if(front>=0)WallDecay(c,front,false,terraces&&h.below==null&&h.id%3!=0);
            if(right>=0)WallDecay(c,right,true,terraces&&h.below==null&&h.id%3==0);
            if(!LandmarkTraces(c))IndoorTraces(c);
            DressHospitalCubicles(c);
            DressPoliceWallDetails(c);
            DressBlackridgeService(c);
            DressResidentialFloor(c);
            if(h.below!=null)return;
            DressFacadeStory(c,front);
            if(front>=0 && (terraces || h.zone==5 || h.id%4==1))DamagedPorchLamp(c,front);
            // A distinct abandoned doorstep cluster, low against the wall and off
            // the doorway. Thin rubbish decals and small objects are non-interactive.
            if(front>=0 && h.Level==0 && (terraces || h.plan<=Plan.Flat || h.plan==Plan.Shop))
            {
                var b=h.walls[front];float x=b.x-b.w*.22f,z=h.z-h.d-.31f;
                var m=new DecayMesh();
                for(int i=0;i<5;i++)
                {
                    float a=(ApocalypseLook.Sample(h.id,300+i)-.5f)*.58f,d=ApocalypseLook.Sample(h.id,310+i)*.4f;
                    m.Quad(new Vector3(a,0,-d),new Vector3(a+.18f,.001f,-d+.04f),new Vector3(a+.14f,.001f,-d+.19f),new Vector3(a-.03f,0,-d+.13f),i%3);
                }
                DecayPatch(c,m,"Doorstep litter",new Vector3(x,Footing(x,z).y+.035f,z),null,0x837966,0xa49a83,0x685d4d);
                if(!economy)
                {
                    var trash=Rent(h.id%2==0?"trashbag":"cardboard_box_01",new Vector3(x+.42f,Footing(x,z).y+.02f,z),h.id*47,.42f);
                    c.models.Add(trash);
                }
            }
        }
        void UpdateDecayLighting(Chunk c,bool inside)
        {
            if(c.decay==null || !c.decay.lamp)return;
            var lamp=c.decay.lamp;var h=c.parcel;
            // Respect actual restored/cut power. Near the player only; no additional
            // active point lights for far buildings or on a hidden cutaway wall.
            bool nearby=!inside && lamp.gameObject.activeInHierarchy &&
                lamp.transform.position.y>h.Elevation+1.5f && game.Range(lamp.transform.position.x,lamp.transform.position.z)<13;
            float strength=ApocalypseLook.LampLevel(h.id,clock,h.Power,game.Night||game.Dusk,prefs.flash);
            lamp.enabled=nearby&&strength>.13f;lamp.intensity=strength*6.4f;
            var lens=c.decay.lens;bool lit=strength>.24f&&nearby;
            if(lens)lens.sharedMaterial=Enamel(lit?0xe7a968:0x5c4c38,lit);
        }
        void ReleaseDecay(Chunk c)
        {
            if(c.decay==null)return;
            // Detach the weather patches from reusable wall transforms before rent.
            foreach(var t in c.decay.roots)if(t){t.gameObject.SetActive(false);t.SetParent(null,true);Destroy(t.gameObject);}
            foreach(var m in c.decay.meshes)if(m)Destroy(m);
            c.decay=null;
        }
        void FreeApocalypse()
        {
            FreePassageConditions();FreeFixtureWear();FreeStreetTraces();
            foreach(var c in chunks.Values)ReleaseDecay(c);
            foreach(var m in decayFinishes.Values)if(m)Destroy(m);
            decayFinishes.Clear();
        }
    }
}
