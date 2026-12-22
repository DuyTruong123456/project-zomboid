using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class FacadeSignRig
        {
            public Transform root;public Renderer renderer;public Material[] mats;public bool lit;
            public Fitting panel,generator;
        }
        sealed class ApertureMark
        {
            public Transform root;public Mesh mesh;
        }
        sealed class PassageConditionRig
        {
            public WearTint[] panel,board;
            public ApertureMark cracks,boardScuff,remnant,frost;
            public GroundFrost frostCondition;
            public int panelTier=-2,boardTier=-2;
            public bool panelAttempted,boardAttempted,frostAttempted;
        }
        // Put one old fixed notice/sign on a genuine façade wall. Existing murals,
        // building titles and landmarks keep their authored look and UI.
        void DressFacadeStory(Chunk c,int front)
        {
            var h=c.parcel;var style=FacadeConditionPlanner.Story(h);
            if(style==FacadeStory.None||front<0||c.decay==null)return;
            int wallIndex=front;
            if(style==FacadeStory.EvacuationNotice)
            {
                // Opposite segment of doorway from the existing Ash mural.
                var original=h.walls[front];
                for(int i=0;i<h.walls.Count;i++)
                {
                    var b=h.walls[i];
                    if(i==front || Mathf.Abs(b.z-(h.z-h.d))>=.20f || b.w<1.1f || b.w<=b.d)continue;
                    if(Mathf.Abs(b.x-original.x)>.8f){wallIndex=i;break;}
                }
            }
            var wall=c.walls[wallIndex];var block=h.walls[wallIndex];
            var renderers=wall.GetComponentsInChildren<Renderer>();if(renderers.Length==0)return;
            Bounds bounds=renderers[0].bounds;for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);
            string text=FacadeConditionPlanner.SignText(h);
            bool painted=text.Length>0;
            float width=Mathf.Min(block.w*.72f,painted?1.95f:.54f),height=painted?.48f:.62f;
            if(width<.30f)return;
            // Away from main door and mural center; signs remain on the actual
            // streamed wall and disappear with its cutaway/occlusion.
            float side=block.x<h.x?-1:1;
            float x=block.x+(painted?0:side*block.w*.14f);
            float y=painted?1.92f:1.76f;
            var anchor=new Vector3(x,h.Elevation+y,bounds.min.z-.018f);
            // A storefront awning hides paint mounted on the wall at street
            // camera height. Mount the old badge on its genuine front lip
            // instead, inheriting the same cutaway and pool lifetime.
            if(style==FacadeStory.Storefront&&c.storefrontLip)
            {
                var lipRenderers=c.storefrontLip.GetComponentsInChildren<Renderer>();
                if(lipRenderers.Length>0)
                {
                    var lipBounds=lipRenderers[0].bounds;
                    for(int i=1;i<lipRenderers.Length;i++)lipBounds.Encapsulate(lipRenderers[i].bounds);
                    wall=c.storefrontLip;width=Mathf.Min(2.6f,lipBounds.size.x*.65f);height=.48f;
                    anchor=new Vector3(lipBounds.center.x,lipBounds.center.y-.03f,lipBounds.min.z-.02f);
                }
            }
            var mesh=new DecayMesh();
            Vector3 P(float a,float b,float layer)=>new Vector3(a*width,b*height,-layer);
            void Quad(float x0,float y0,float x1,float y1,int tint,float layer=.001f,float tear=0)
                =>mesh.Quad(P(x0,y0,layer),P(x1,y0,layer),P(x1-tear,y1,layer),P(x0,y1-tear,layer),tint);
            // One low-profile panel, chipped lower corner and overlapping
            // original printed paper/paint traces. No painted route arrows.
            Quad(-.5f,-.5f,.5f,.5f,0,.001f,.04f);
            Quad(-.455f,-.445f,.456f,.445f,1,.003f,.035f);
            int a,bColor,d;string title;
            if(painted)
            {
                // A dark faded timber/steel storefront, with lettering on top.
                // The narrow light strip uses only actual power, no point light.
                a=style==FacadeStory.Storefront?0x413e32:0x53524c;bColor=0xaea087;d=0x9d8053;
                // Existing stencil alphabet plus missing K/P for workshop signs.
                string Letter(char ch)=>ch=='K'?"101101110101101":ch=='P'?"110101110100100":Ink(ch);
                float cell=Mathf.Min(.066f,.78f/(text.Length*4f));
                float lineWidth=(text.Length*4-1)*cell;
                // The under-panel is lighter but the dark ink sits on top of
                // it, leaving a convincingly weathered stencil rather than UI.
                for(int i=0;i<text.Length;i++)
                {
                    string bits=Letter(text[i]);
                    for(int row=0;row<5;row++)for(int col=0;col<3;col++)
                    {
                        if(bits[row*3+col]!='1')continue;
                        float u=-lineWidth*.5f+(i*4+col)*cell;
                        float v=.22f-row*.088f;
                        Quad(u,v,u+cell*.90f,v+.074f,0,.006f,.004f);
                    }
                }
                Quad(-.43f,.37f,.40f,.404f,2,.007f,.014f);
                Quad(-.41f,-.41f,.16f,-.383f,2,.007f,.012f);
                title=style==FacadeStory.Storefront?"Facade story / weathered storefront":"Facade story / industrial stencil";
            }
            else
            {
                a=style==FacadeStory.WardNotice?0x687c78:0x84755d;
                bColor=style==FacadeStory.EvacuationNotice?0xbeb18e:style==FacadeStory.RuralNotice?0x9b916f:0xc6c1aa;
                d=style==FacadeStory.WardNotice?0x688384:style==FacadeStory.EvacuationNotice?0x8e5f48:0x746d55;
                Quad(-.37f,.26f,.33f,.35f,2,.007f,.012f);
                for(int i=0;i<5;i++)
                {
                    float w=.29f+ApocalypseLook.Sample(h.id,520+i)*.35f;
                    float v=.13f-i*.099f;
                    Quad(-.33f,v,-.33f+w,v+.026f,0,.008f,.006f);
                }
                Quad(.10f,-.35f,.36f,-.16f,2,.008f,.024f);
                title=style switch {
                    FacadeStory.EvacuationNotice=>"Facade story / torn evacuation notice",
                    FacadeStory.RuralNotice=>"Facade story / weathered rural notice",
                    FacadeStory.WardNotice=>"Facade story / faded ward notice",
                    _=>"Facade story / old residence notice"};
            }
            var t=DecayPatch(c,mesh,title,anchor,wall,a,bColor,d);
            DressResidenceHardware(c);
            if(style==FacadeStory.Storefront)
            {
                var renderer=t.GetComponent<Renderer>();
                c.facadeSign=new FacadeSignRig{root=t,renderer=renderer,mats=renderer.sharedMaterials,
                    panel=h.Find(Fixture.Panel),generator=h.Find(Fixture.Generator)};
            }
        }
        void DressResidenceHardware(Chunk c)
        {
            if(!FacadeConditionPlanner.TryResidenceHardware(c.parcel,out int index,out float x,out int number))return;
            var wall=c.walls[index];var renderers=wall.GetComponentsInChildren<Renderer>();
            if(renderers.Length==0)return;
            Bounds bounds=renderers[0].bounds;for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);
            var mesh=new DecayMesh();
            void Rect(float x0,float y0,float x1,float y1,int material,float depth)
                =>mesh.Quad(new Vector3(x0,y0,-depth),new Vector3(x1,y0,-depth),
                    new Vector3(x1,y1,-depth),new Vector3(x0,y1,-depth),material);
            // Number plate, weathered metal edging, exposed screws, letter slot
            // and inert old doorbell; one bounded render-only wall patch.
            Rect(-.235f,.01f,.235f,.22f,0,.002f);
            Rect(-.218f,.027f,.218f,.204f,1,.005f);
            Rect(-.205f,.035f,-.186f,.054f,2,.008f);Rect(.186f,.177f,.205f,.196f,2,.008f);
            string Digits(char d)=>d switch {
                '0'=>"111101101101111",'1'=>"010110010010111",'2'=>"110001111100111",
                '3'=>"111001111001111",'4'=>"101101111001001",'5'=>"111100111001111",
                '6'=>"111100111101111",'7'=>"111001010010010",'8'=>"111101111101111",
                '9'=>"111101111001111",_=>"000000000000000"};
            string text=number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            const float cell=.029f;float start=-(text.Length*4-1)*cell*.5f;
            for(int i=0;i<text.Length;i++)
            {
                string bits=Digits(text[i]);
                for(int row=0;row<5;row++)for(int col=0;col<3;col++)if(bits[row*3+col]=='1')
                {
                    float px=start+(i*4+col)*cell,py=.17f-row*.027f;
                    Rect(px,py-.023f,px+cell*.86f,py,0,.009f);
                }
            }
            Rect(-.17f,-.16f,.17f,-.065f,0,.002f);
            Rect(-.144f,-.143f,.144f,-.084f,2,.006f);
            Rect(-.132f,-.113f,.132f,-.093f,0,.010f);
            Rect(.172f,-.25f,.231f,-.159f,2,.002f);
            Rect(.183f,-.224f,.220f,-.185f,1,.007f);
            int palette=c.parcel.id%3;
            DecayPatch(c,mesh,"Residence / address and door hardware",new Vector3(x,c.parcel.Elevation+1.38f,bounds.min.z-.018f),wall,
                0x353a35,palette==0?0xc1bb99:palette==1?0xadaf9b:0xbba27d,0x766c59);
        }
        void UpdateFacadeStory(Chunk c)
        {
            var sign=c.facadeSign;if(sign==null||!sign.renderer)return;
            // Cache the real electrical fittings when streaming the sign,
            // mirroring Parcel.Power without allocating a Find predicate per frame.
            bool powered=sign.panel?.state.on==true || (sign.generator?.state.on==true && sign.generator.state.fuel>0);
            bool lit=powered&&(game.Night||game.Dusk);
            if(sign.lit==lit)return;
            sign.lit=lit;sign.mats[2]=lit?Enamel(0xb8965c,true):DecayFinish(0x9d8053);
            sign.renderer.sharedMaterials=sign.mats;
        }
        // The passage marks get their own lifecycle, precisely following the
        // actual animated panel/plank or the broken opening, never a fake board.
        sealed class ApertureMesh
        {
            readonly List<Vector3> points=new(); // built only once on damage
            readonly List<int> triangles=new();
            public void Tri(Vector3 a,Vector3 b,Vector3 c)
            {
                int i=points.Count;points.Add(a);points.Add(b);points.Add(c);points.Add(a);points.Add(b);points.Add(c);
                triangles.AddRange(new[]{i,i+1,i+2,i+5,i+4,i+3});
            }
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d){Tri(a,b,c);Tri(a,c,d);}
            public Mesh Build()
            {
                var m=new Mesh{name="Actual passage condition detail"};m.SetVertices(points);m.SetTriangles(triangles,0);m.RecalculateNormals();m.RecalculateBounds();return m;
            }
        }
        ApertureMark Aperture(ApertureMesh paint,string title,Transform parent,int color)
        {
            var go=new GameObject(title);var node=go.transform;if(parent)node.SetParent(parent,false);
            var mesh=paint.Build();go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=DecayFinish(color);
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;go.SetActive(false);
            return new ApertureMark{root=node,mesh=mesh};
        }
        ApertureMark CracksOnPanel(Prop p,bool board)
        {
            Transform target=board?p.board:p.model;
            if(!WearSurface(target,false,out var face))return null;
            var mesh=new ApertureMesh();var b=face.min;var s=face.size;
            float z=face.max.z+.0035f;
            Vector3 P(float x,float y)=>new Vector3(b.x+x*s.x,b.y+y*s.y,z);
            void Line(float a,float b0,float c,float d,float width)
            {
                Vector3 u=P(a,b0),v=P(c,d);
                var cross=Vector3.Cross((v-u).normalized,Vector3.forward)*(Mathf.Min(s.x,s.y)*width);
                mesh.Quad(u-cross,u+cross,v+cross,v-cross);
            }
            float center=.37f+ApocalypseLook.Sample(p.o.id,730)*.24f;
            if(p.o.kind==Fixture.Window&&!board)
            {
                Line(center,.46f,center-.13f,.64f,.007f);Line(center-.13f,.64f,center-.19f,.83f,.005f);
                Line(center,.46f,center+.17f,.67f,.007f);Line(center+.17f,.67f,center+.24f,.73f,.005f);
                Line(center,.46f,center+.09f,.25f,.008f);Line(center,.46f,center-.23f,.29f,.005f);
                Line(center-.13f,.64f,center-.02f,.72f,.004f);
            }
            else
            {
                for(int i=0;i<4;i++)
                {
                    float x=.18f+ApocalypseLook.Sample(p.o.id,740+i)*.53f,y=.27f+ApocalypseLook.Sample(p.o.id,750+i)*.39f;
                    Line(x,y,x+.12f,y+.10f,.012f);
                    Line(x+.035f,y-.014f,x+.18f,y+.082f,.005f);
                }
            }
            return Aperture(mesh,board?"Passage condition / barricade scuff":"Passage condition / damaged panel",target,
                p.o.kind==Fixture.Window&&!board?0xc0c9c2:0x5f4b39);
        }
        ApertureMark FrostOnPane(Prop p)
        {
            if(!WearSurface(p.model,false,out var face))return null;
            var patch=new ApertureMesh();var b=face.min;var size=face.size;
            // Thin frost feathers only along the inset real pane edges.
            // Both faces use actual panel-local bounds, not a new blocker.
            foreach(float z in new[]{face.min.z-.005f,face.max.z+.005f})
            {
                Vector3 At(float x,float y)=>new Vector3(b.x+x*size.x,b.y+y*size.y,z);
                for(int n=0;n<11;n++)
                {
                    float x=.16f+n*.065f,h=.025f+.045f*((p.o.id+n*7)%5)/4f;
                    patch.Tri(At(x,.16f),At(x+.022f,.16f),At(x+.013f,.16f+h));
                    patch.Tri(At(x,.84f),At(x-.015f,.84f),At(x+.012f,.84f-h));
                }
                for(int n=0;n<5;n++)
                {
                    float y=.22f+n*.12f;
                    patch.Tri(At(.16f,y),At(.16f,y+.025f),At(.21f,y+.014f));
                    patch.Tri(At(.84f,y),At(.84f,y+.025f),At(.79f,y+.01f));
                }
            }
            return Aperture(patch,"Passage condition / frost on real pane edges",p.model,0xb6ccca);
        }
        ApertureMark BrokenOpening(Prop p)
        {
            var mesh=new ApertureMesh();bool window=p.o.kind==Fixture.Window;
            float width=window?.78f:1f,baseY=window?.91f:0;
            for(int i=-1;i<=1;i+=2)
            {
                float edge=width*i,inward=-i;
                // Only the edge of the real aperture. Keep the middle completely
                // open and traces low/short, preserving a passable silhouette.
                if(window)
                {
                    mesh.Tri(new Vector3(edge,baseY,.025f),new Vector3(edge+inward*.22f,baseY,.025f),new Vector3(edge+inward*.07f,baseY+.28f,.025f));
                    mesh.Tri(new Vector3(edge,baseY+.21f,.018f),new Vector3(edge+inward*.15f,baseY+.34f,.018f),new Vector3(edge,baseY+.51f,.018f));
                    mesh.Tri(new Vector3(edge,baseY+.88f,.016f),new Vector3(edge+inward*.11f,baseY+.96f,.016f),new Vector3(edge,baseY+1.16f,.016f));
                }
                else
                {
                    mesh.Tri(new Vector3(edge,baseY+.02f,.025f),new Vector3(edge+inward*.17f,baseY+.02f,.025f),new Vector3(edge+inward*.045f,baseY+.36f,.025f));
                    mesh.Tri(new Vector3(edge,baseY+.54f,.021f),new Vector3(edge+inward*.095f,baseY+.64f,.021f),new Vector3(edge,baseY+.85f,.021f));
                }
            }
            return Aperture(mesh,window?"Passage condition / shattered aperture remnants":"Passage condition / splintered jamb remnants",
                null,window?0xa4b9b2:0x806a4c);
        }
        void DressPassageCondition(Chunk c)
        {
            if(!c.detailed)return;
            fixtureWearBlock??=new MaterialPropertyBlock();
            var chosen=FacadeConditionPlanner.Selected(c.parcel);
            foreach(var p in c.props)if(chosen.Contains(p.o.id))
                p.passageCondition=new PassageConditionRig{panel=CaptureWear(p.model),board=CaptureWear(p.board)};
        }
        void AnimatePassageCondition(Prop p)
        {
            var rig=p.passageCondition;if(rig==null)return;
            var look=FacadeConditionPlanner.Look(p.o);
            if(rig.panelTier!=look.panelTier)
            {
                rig.panelTier=look.panelTier;PaintWear(rig.panel,FacadeConditionPlanner.PanelShade(look.panelTier),.014f,.85f);
            }
            if(rig.boardTier!=look.boardTier)
            {
                rig.boardTier=look.boardTier;
                if(!look.boarded)ClearWear(rig.board);
                else PaintWear(rig.board,FacadeConditionPlanner.BoardShade(look.boardTier),.026f,.80f);
            }
            var frost=FacadeConditionPlanner.WindowFrost(p.o,CountyFrostAppearance.Condition(game));
            if(frost!=GroundFrost.None&&!rig.frostAttempted){rig.frostAttempted=true;rig.frost=FrostOnPane(p);}
            if(rig.frost!=null&&rig.frostCondition!=frost)
            {
                rig.frostCondition=frost;rig.frost.root.gameObject.SetActive(frost!=GroundFrost.None);
                if(frost!=GroundFrost.None)
                {
                    var block=new MaterialPropertyBlock();
                    block.SetColor("_BaseColor",Tint(frost==GroundFrost.Heavy?0xc4d9d7:0x9baea8));
                    rig.frost.root.GetComponent<MeshRenderer>().SetPropertyBlock(block);
                }
            }
            bool cracked=FacadeConditionPlanner.PanelCracked(look);
            if(cracked&&!rig.panelAttempted){rig.panelAttempted=true;rig.cracks=CracksOnPanel(p,false);}
            bool scuffed=FacadeConditionPlanner.BoardScuffed(look);
            if(scuffed&&!rig.boardAttempted){rig.boardAttempted=true;rig.boardScuff=CracksOnPanel(p,true);}
            if(rig.cracks!=null&&rig.cracks.root.gameObject.activeSelf!=cracked)rig.cracks.root.gameObject.SetActive(cracked);
            if(rig.boardScuff!=null&&rig.boardScuff.root.gameObject.activeSelf!=scuffed)rig.boardScuff.root.gameObject.SetActive(scuffed);
            bool broken=look.visible&&look.broken&&!(p.o.kind==Fixture.Window&&p.o.state.glassCleared);
            if(broken&&rig.remnant==null)rig.remnant=BrokenOpening(p);
            if(rig.remnant!=null)
            {
                var o=p.o;float y=o.house.Elevation+.053f+o.height;
                if(o.kind==Fixture.Door&&o.house.Contains(game.X,game.Z)&&game.Z>o.Z&&game.Z<o.Z+2.8f)y-=1.75f;
                rig.remnant.root.SetPositionAndRotation(new Vector3(o.X,y,o.Z),Quaternion.Euler(0,o.yaw,0));
                if(rig.remnant.root.gameObject.activeSelf!=broken)rig.remnant.root.gameObject.SetActive(broken);
            }
        }
        static void HidePassageCondition(Prop p)
        {
            var rig=p.passageCondition;if(rig==null)return;
            if(rig.remnant!=null)rig.remnant.root.gameObject.SetActive(false);
        }
        static void FreeAperture(ApertureMark mark)
        {
            if(mark==null)return;
            if(mark.root){mark.root.gameObject.SetActive(false);mark.root.SetParent(null,true);Destroy(mark.root.gameObject);}
            if(mark.mesh)Destroy(mark.mesh);
        }
        static void ReleasePassageCondition(Prop p)
        {
            var rig=p.passageCondition;if(rig==null)return;
            ClearWear(rig.panel);ClearWear(rig.board);
            FreeAperture(rig.cracks);FreeAperture(rig.boardScuff);FreeAperture(rig.remnant);FreeAperture(rig.frost);p.passageCondition=null;
        }
        void FreePassageConditions()
        {
            foreach(var c in chunks.Values)foreach(var p in c.props)ReleasePassageCondition(p);
        }
    }
}
