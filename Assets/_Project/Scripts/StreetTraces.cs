using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class StreetTraceRender
        {
            public Transform root;
            public Mesh mesh;
        }
        readonly Dictionary<int,StreetTraceRender> streetTraces=new();
        readonly List<StreetTrace> streetTracePlan=new(StreetTracePlanner.FullCap);
        readonly HashSet<int> streetTraceWanted=new();
        readonly List<int> streetTraceRetire=new(StreetTracePlanner.FullCap);
        bool streetTraceEconomy;
        StreetTraceRender BuildStreetTrace(StreetTrace t)
        {
            var mesh=new DecayMesh();int a=0,b=0,d=0;
            string title="";
            float R(int n)=>StreetTracePlanner.Sample(t.id,160+n);
            // Across .35 and along .91 are hard planner envelope limits; all
            // generated geometry stays inside them. Never place a physical prop.
            void Strip(float x,float z,float w,float h,float angle,int shade,bool torn=false,float lift=0)
            {
                var q=Quaternion.Euler(0,angle,0);
                float y=.001f+lift;Vector3 P(float u,float v)=>new Vector3(x,y,z)+q*new Vector3(u,0,v);
                float half=w*.5f,len=h*.5f;
                mesh.Quad(P(-half,-len),P(half,-len*.91f),P(half*(torn?.61f:1),len),P(-half,len*(torn?.81f:1)),shade);
            }
            switch(t.kind)
            {
                case StreetTraceKind.ShoulderLitter:
                    title="Street trace • flattened litter";a=0x9d9179;b=0xc0b39b;d=0x786b50;
                    for(int k=0;k<(economy?4:7);k++)
                    {
                        float x=(R(k*5)-.5f)*.30f,z=(R(k*5+1)-.5f)*1.08f;
                        Strip(x,z,.12f+R(k*5+2)*.13f,.10f+R(k*5+3)*.14f,R(k*5+4)*180,k%3,true,k*.0007f);
                    }
                    break;
                case StreetTraceKind.RubberScuff:
                    title="Street trace • weathered tire scuffs";a=0x50504a;b=0x777364;d=0x827b69;
                    // Long broken rubbed rubber patches partially covered with
                    // dirt and hairline cracks. No fresh painted lane directions.
                    for(int i=0;i<(economy?3:5);i++)
                    {
                        float z=-.58f+i*.25f,x=-.09f+(R(90+i)-.5f)*.07f;
                        Strip(x,z,.096f,.29f+(R(100+i)-.5f)*.09f,0,i%4==0?1:0,true);
                    }
                    Strip(.13f,-.28f,.062f,.45f,-3,0,true,.001f);
                    Strip(.15f,.36f,.037f,.39f,5,1,true,.002f);
                    Strip(-.06f,.05f,.25f,.12f,12,2,true,.003f);
                    break;
                default:
                    title="Street trace • abandoned evacuation remnants";a=0x9f9061;b=0xd0b26b;d=0x74624a;
                    // Torn faded caution tape and a flattened paper notice;
                    // no real or false route arrow or mission indicator.
                    Strip(-.095f,-.18f,.086f,.68f,-11,1,true,.001f);
                    Strip(.115f,.34f,.078f,.60f,7,0,true,.003f);
                    for(int i=0;i<4;i++)Strip(-.095f,-.40f+i*.132f,.078f,.038f,-11,2,true,.004f);
                    Strip(.11f,-.49f,.19f,.25f,26,0,true,.005f);
                    Strip(.11f,-.49f,.11f,.033f,26,2,true,.006f);
                    if(!economy)Strip(-.11f,.60f,.18f,.19f,-30,2,true,.007f);
                    break;
            }
            var go=new GameObject(title);var root=go.transform;
            root.SetParent(terrainRoot,false);
            // Existing street cross/longitudinal orientation; above the curb and
            // pavement finish but well below interaction labels and actors.
            root.SetPositionAndRotation(new Vector3(t.x,.071f,t.z),Quaternion.Euler(0,t.vertical?0:90,0));
            var shared=mesh.Build();go.AddComponent<MeshFilter>().sharedMesh=shared;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{DecayFinish(a),DecayFinish(b),DecayFinish(d)};
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=true;
            return new StreetTraceRender{root=root,mesh=shared};
        }
        static void ReleaseStreetTrace(StreetTraceRender trace)
        {
            if(trace.root){trace.root.gameObject.SetActive(false);Destroy(trace.root.gameObject);}
            if(trace.mesh)Destroy(trace.mesh);
        }
        void RefreshStreetTraces()
        {
            if(!terrainRoot)return;
            // Only called on road-tile movement threshold/quality change.
            // A reused bounded plan/dictionary; retire first to avoid overlapping
            // active cohorts and keep even rapid zig-zag revisits under the cap.
            StreetTracePlanner.Fill(streetTracePlan,game.parcels,game.X,game.Z,economy);
            bool redraw=streetTraceEconomy!=economy;streetTraceEconomy=economy;
            streetTraceWanted.Clear();
            foreach(var t in streetTracePlan)streetTraceWanted.Add(t.id);
            streetTraceRetire.Clear();
            foreach(var pair in streetTraces)if(redraw || !streetTraceWanted.Contains(pair.Key))streetTraceRetire.Add(pair.Key);
            foreach(int id in streetTraceRetire){ReleaseStreetTrace(streetTraces[id]);streetTraces.Remove(id);}
            foreach(var t in streetTracePlan)
                if(!streetTraces.ContainsKey(t.id))streetTraces.Add(t.id,BuildStreetTrace(t));
        }
        void FreeStreetTraces()
        {
            foreach(var trace in streetTraces.Values)ReleaseStreetTrace(trace);
            streetTraces.Clear();streetTraceWanted.Clear();streetTraceRetire.Clear();streetTracePlan.Clear();
        }
    }
}
