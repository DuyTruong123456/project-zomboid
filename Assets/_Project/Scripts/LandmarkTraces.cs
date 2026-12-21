using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Distinct, permanently non-interactive visual narratives. Each cluster
        // shares one small batched mesh with at most three cached matte finishes.
        // It is inserted into the existing decay lifecycle and revealed-room list.
        void LandmarkTraceMesh(Chunk c,LandmarkTrace trace)
        {
            var mesh=new DecayMesh();
            int seed=trace.fixture,notes=economy?3:5;
            int a=0,b=0,d=0;
            string title="";
            float Random(int channel)=>ApocalypseLook.Sample(seed,600+channel);
            // Every generated corner is within LandmarkTracePlanner.Radius of the
            // center on each horizontal axis (validated envelope, no clearance drift).
            void Sheet(float x,float z,float w,float h,float angle,int tint,bool printed,bool fold=false)
            {
                float y=.002f+mesh.vertices.Count*.000008f;
                var q=Quaternion.Euler(0,angle,0);
                Vector3 P(float u,float v,float lift=0)=>new Vector3(x,y+lift,z)+q*new Vector3(u,0,v);
                float r=w*.5f,s=h*.5f;
                mesh.Quad(P(-r,-s),P(r,-s),P(r*.90f,s),P(-r,s*.91f),tint);
                if(printed)
                {
                    // An illegible heading stripe and short ruled lines, not a
                    // quest note or fake readable inventory/interaction label.
                    mesh.Quad(P(-r*.70f,-s*.67f,.001f),P(r*.56f,-s*.67f,.001f),P(r*.56f,-s*.37f,.001f),P(-r*.70f,-s*.37f,.001f),2);
                    for(int i=0;i<3;i++)
                    {
                        float u=(-.13f+.28f*i)*s;
                        mesh.Quad(P(-r*.60f,u,.001f),P(r*(.48f-.12f*i),u,.001f),P(r*(.48f-.12f*i),u+s*.065f,.001f),P(-r*.60f,u+s*.065f,.001f),2);
                    }
                }
                if(fold)mesh.Quad(P(r*.46f,s,.002f),P(r*.95f,s*.49f,.002f),P(r*.87f,s,.015f),P(r*.54f,s*.91f,.002f),1);
            }
            void Papers(bool printed=true)
            {
                for(int i=0;i<notes;i++)
                {
                    float x=(Random(i*4)-.5f)*.44f,z=(Random(i*4+1)-.5f)*.48f;
                    float w=.12f+Random(i*4+2)*.12f,h=.18f+Random(i*4+3)*.10f;
                    Sheet(x,z,w,h,Random(80+i)*180,i%3==0?1:0,printed,i%2==0);
                }
            }
            switch(trace.kind)
            {
                case LandmarkTraceKind.PoliceFiles:
                    title="Police • abandoned incident files";a=0xc9bc9e;b=0x827552;d=0x45545a;
                    Sheet(-.14f,-.12f,.31f,.38f,23,1,false,true);Papers();break;
                case LandmarkTraceKind.PoliceEvidence:
                    title="Police • torn evidence seal and forms";a=0xbdb6a2;b=0x9b865c;d=0x984b35;
                    Papers();Sheet(.09f,.15f,.29f,.072f,61,2,false,true);Sheet(-.17f,-.12f,.21f,.062f,117,2,false,true);break;
                case LandmarkTraceKind.MedicalChart:
                    title="Mercy • abandoned admissions charts";a=0xd9ded1;b=0x8daca4;d=0x506d76;
                    Sheet(-.11f,-.14f,.29f,.36f,32,1,false,true);Papers();break;
                case LandmarkTraceKind.MedicalWrap:
                    title="Mercy • discarded sterile wrappers";a=0xd5dfd8;b=0x6f9993;d=0x5d7880;
                    Papers(false);Sheet(-.05f,.08f,.33f,.09f,49,1,false,true);Sheet(.08f,-.08f,.22f,.10f,141,2,false,true);break;
                case LandmarkTraceKind.SchoolNotebook:
                    title="Willow • exercise book pages";a=0xe5d6a7;b=0x779c9b;d=0xa86a48;
                    Sheet(-.12f,.09f,.29f,.36f,17,1,false,true);Papers();Sheet(.21f,-.11f,.035f,.18f,74,2,false);break;
                case LandmarkTraceKind.SchoolLunch:
                    title="Willow • torn lunch papers";a=0xd9c8a3;b=0x9f8251;d=0x6b8762;
                    Papers(false);Sheet(.12f,-.07f,.25f,.17f,28,2,false,true);break;
                case LandmarkTraceKind.MallReceipts:
                    title="Galleria • scattered shop receipts";a=0xe4d6bd;b=0xa39179;d=0x5d6867;
                    for(int i=0;i<notes+1;i++)Sheet((Random(i*3)-.5f)*.46f,(Random(i*3+1)-.5f)*.48f,.10f,.18f+Random(i*3+2)*.10f,Random(120+i)*180,0,true,i%3==0);
                    break;
                default:
                    title="Galleria • faded display tags and paper carrier";a=0xd1c6b2;b=0xb27748;d=0x527b7e;
                    Sheet(-.13f,-.08f,.31f,.39f,35,1,false,true);Papers();Sheet(.16f,.15f,.17f,.12f,56,2,false);break;
            }
            Transform patch=DecayPatch(c,mesh,title,new Vector3(trace.x,c.parcel.Elevation+.09f,trace.z),null,a,b,d);
            c.indoor.Add(patch);
        }
        bool LandmarkTraces(Chunk c)
        {
            if(!LandmarkTracePlanner.Supports(c.parcel))return false;
            foreach(var trace in LandmarkTracePlanner.Layout(c.parcel,economy))LandmarkTraceMesh(c,trace);
            return true;
        }
    }
}
