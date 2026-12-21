using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void DressBlackridgeService(Chunk c)
        {
            if(!c.detailed||c.decay==null)return;
            var h=c.parcel;int index=BlackridgeServiceAppearance.RearWall(h);
            if(index<0||!RenderBounds(c.walls[index],out var wall))return;
            int count=0;
            foreach(var f in h.items)
            {
                if(count>=2)break;
                if(!BlackridgeServiceAppearance.Clear(h,f,index))continue;
                float x=f.x,z=wall.min.z,y=h.Elevation;
                if(x-.32f<wall.min.x||x+.32f>wall.max.x||f.z+.35f>z-.115f)continue;
                var root=DecayNode(c,"Blackridge fixed cell service "+f.id,new Vector3(x,y,z),c.walls[index]);
                var m=new DrainMesh(root);
                // This fixed shallow housing meets the real wall behind each
                // porcelain unit. Mechanical trim only, not a water source.
                Vector3 P(float a,float b,float n)=>new Vector3(x+a,y+b,z-n);
                m.Beam(P(0,.81f,.029f),P(0,1.53f,.029f),.57f,.035f,1);
                m.Beam(P(0,.82f,.052f),P(0,1.49f,.052f),.43f,.055f);
                // Recessed open-look lower enclosure over the non-usable
                // line. A thin return into the actual wall, never into aisle.
                m.Beam(P(0,.34f,.042f),P(0,.83f,.042f),.155f,.056f);
                m.Beam(P(0,.39f,.025f),P(0,.39f,.084f),.17f,.105f,1);
                m.Beam(P(-.13f,1.18f,.087f),P(.13f,1.18f,.087f),.044f,.022f,1);
                m.Beam(P(-.11f,.98f,.086f),P(.11f,.98f,.086f),.036f,.016f,1);
                if(!economy)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        m.Beam(P(side*.24f,.88f,.047f),P(side*.24f,.92f,.047f),.034f,.024f);
                        m.Beam(P(side*.24f,1.44f,.047f),P(side*.24f,1.48f,.047f),.034f,.024f);
                    }
                }
                var mesh=m.Build();mesh.name="Textured Blackridge cell service chase";c.decay.meshes.Add(mesh);
                root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=root.gameObject.AddComponent<MeshRenderer>();r.sharedMaterials=new[]{art.BlackridgeSteel,art.BlackridgePanel};
                r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;c.indoor.Add(root);count++;
            }
        }
    }
}
