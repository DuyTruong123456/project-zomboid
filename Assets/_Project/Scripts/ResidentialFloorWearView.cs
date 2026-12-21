using System.Collections.Generic;
using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class ResidentialFloorRig
        {
            public Fitting fixture;
            public Transform rim,shadow;
        }
        void DressResidentialFloor(Chunk c)
        {
            if(!c.detailed||c.decay==null)return;
            foreach(var trace in ResidentialFloorWear.Layout(c.parcel,economy))
            {
                var f=trace.fixture;var bounds=trace.footprint;
                float w=bounds.w*.5f,d=bounds.d*.5f;
                // Worn lacquer/old wood floor, deliberately not loose papers,
                // fresh footprints, fake spills or pickable belongings.
                int seam=0x4e493f,weather=0x80735d,pale=0x988a70;
                var edge=new DecayMesh();var shadow=new DecayMesh();
                float Rand(int n)=>FixtureWearPlanner.Sample(f.id,810+n);
                void Quad(DecayMesh mesh,float x,float z,float width,float height,float slant,int tint)
                {
                    float y=.001f+mesh.vertices.Count*.000002f;
                    mesh.Quad(new Vector3(x-width*.5f,y,z-height*.5f),new Vector3(x+width*.5f,y,z-height*.5f),
                        new Vector3(x+width*.5f+slant,y,z+height*.5f),new Vector3(x-width*.5f+slant,y,z+height*.5f),tint);
                }
                // Distinct furniture wear: chair legs leave pairs of drawn
                // scratches; table legs leave four dusty feet; sofa base has
                // broad compressed varnish at its old edges. Every vertex
                // stays inside the validated original footprint + rim.
                if(f.kind==Fixture.Chair)
                {
                    for(int i=0;i<(economy?4:8);i++)
                    {
                        float x=(i%2==0?-1:1)*w*.70f+(Rand(i*2)-.5f)*.05f;
                        float z=(Rand(i*2+1)-.5f)*d*.65f;
                        Quad(edge,x,z,.014f+Rand(30+i)*.018f,d*.76f+.045f,(Rand(42+i)-.5f)*.037f,i%2);
                    }
                    for(int side=-1;side<=1;side+=2)Quad(edge,side*w*.68f,-d-.035f,.10f,.055f,0,1);
                }
                else if(f.kind==Fixture.Table)
                {
                    for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)
                    {
                        Quad(edge,x*w*.81f,z*d*.79f,.10f,.09f,.012f,0);
                        Quad(edge,x*w*.81f,z*(d+.035f),.12f,.055f,-.017f,1);
                    }
                }
                else
                {
                    bool horizontal=bounds.w>bounds.d;
                    for(int i=0;i<(economy?3:6);i++)
                    {
                        float t=(Rand(i)-.5f)*1.44f;
                        if(horizontal)Quad(edge,t*w,-d-.035f,.12f+Rand(20+i)*.15f,.038f,.025f,i%2);
                        else Quad(edge,-w-.035f,t*d,.035f,.15f+Rand(20+i)*.15f,.008f,i%2);
                    }
                }
                // A pale, incomplete old dust shadow stays hidden while the
                // furniture is in its authored position. The real Move /
                // Dismantle state exposes it on the same floor, not the object.
                for(int i=0;i<(economy?4:7);i++)
                {
                    float intervals=economy?4:7;
                    float x=(i+.5f-intervals*.5f)*bounds.w/intervals*.83f;
                    float z=(Rand(100+i)-.5f)*d*.08f;
                    Quad(shadow,x,z,bounds.w/intervals*.70f,bounds.d*(.56f+Rand(111+i)*.12f),
                        (Rand(130+i)-.5f)*.024f,1+i%2);
                }
                for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)
                    Quad(shadow,x*w*.76f,z*d*.72f,Mathf.Min(.14f,w*.34f),Mathf.Min(.12f,d*.34f),.006f,0);
                var pos=new Vector3(bounds.x,c.parcel.Elevation+.092f,bounds.z);
                var rim=DecayPatch(c,edge,"Residential floor / "+f.kind+" wear",pos,null,seam,weather,pale);
                var dust=DecayPatch(c,shadow,"Residential floor / displaced "+f.kind+" dust shadow",pos+Vector3.up*.003f,null,seam,weather,pale);
                rim.gameObject.SetActive(false);dust.gameObject.SetActive(false);
                c.indoor.Add(rim);
                c.residentialFloor??=new List<ResidentialFloorRig>(ResidentialFloorWear.FullCap);
                c.residentialFloor.Add(new ResidentialFloorRig{fixture=f,rim=rim,shadow=dust});
            }
        }
        void UpdateResidentialFloor(Chunk c,bool inside)
        {
            if(c.residentialFloor==null)return;
            foreach(var rig in c.residentialFloor)
            {
                bool show=inside&&game.Revealed(c.parcel,rig.shadow.position.x,rig.shadow.position.z)&&ResidentialFloorWear.Exposed(rig.fixture);
                if(rig.shadow.gameObject.activeSelf!=show)rig.shadow.gameObject.SetActive(show);
            }
        }
    }
}
