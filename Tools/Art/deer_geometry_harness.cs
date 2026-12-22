// Standalone source-geometry audit using a small managed numeric shim;
// this deliberately does NOT represent Unity import, rendering, or NUnit.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
namespace UnityEngine
{
    public struct Vector2
    {
        public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}
        public float magnitude=>(float)Math.Sqrt(x*x+y*y);public static Vector2 left=>new Vector2(-1,0);
        public static Vector2 operator /(Vector2 a,float b)=>new Vector2(a.x/b,a.y/b);
        public static Vector2 operator *(Vector2 a,float b)=>new Vector2(a.x*b,a.y*b);
        public static Vector2 operator +(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y);
    }
    public struct Vector3
    {
        public float x,y,z;public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public static Vector3 right=>new Vector3(1,0,0);public static Vector3 forward=>new Vector3(0,0,1);
        public static Vector3 up=>new Vector3(0,1,0);public static Vector3 down=>new Vector3(0,-1,0);
        public float sqrMagnitude=>x*x+y*y+z*z;public float magnitude=>(float)Math.Sqrt(sqrMagnitude);
        public Vector3 normalized=>magnitude>1e-6f?this/magnitude:new Vector3(0,0,0);
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new Vector3(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator -(Vector3 a,Vector3 b)=>new Vector3(a.x-b.x,a.y-b.y,a.z-b.z);
        public static Vector3 operator *(Vector3 a,float b)=>new Vector3(a.x*b,a.y*b,a.z*b);
        public static Vector3 operator /(Vector3 a,float b)=>a*(1/b);
        public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x+a.y*b.y+a.z*b.z;
        public static Vector3 Cross(Vector3 a,Vector3 b)=>new Vector3(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);
        public static float Distance(Vector3 a,Vector3 b)=>(a-b).magnitude;
    }
    public struct Quaternion
    {
        float x,y,z,w;Quaternion(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;}
        Quaternion Unit(){float n=(float)Math.Sqrt(x*x+y*y+z*z+w*w);return new Quaternion(x/n,y/n,z/n,w/n);}
        public static Quaternion Inverse(Quaternion a)=>new Quaternion(-a.x,-a.y,-a.z,a.w).Unit();
        public static Quaternion FromToRotation(Vector3 from,Vector3 to)
        {
            var cross=Vector3.Cross(from.normalized,to.normalized);float d=Vector3.Dot(from.normalized,to.normalized);
            if(d<-.999999f){var axis=Vector3.Cross(from,Math.Abs(from.x)<.9?Vector3.right:Vector3.up).normalized;return new Quaternion(axis.x,axis.y,axis.z,0);}
            return new Quaternion(cross.x,cross.y,cross.z,1+d).Unit();
        }
        public static Quaternion operator *(Quaternion a,Quaternion b)=>new Quaternion(a.w*b.x+a.x*b.w+a.y*b.z-a.z*b.y,a.w*b.y-a.x*b.z+a.y*b.w+a.z*b.x,a.w*b.z+a.x*b.y-a.y*b.x+a.z*b.w,a.w*b.w-a.x*b.x-a.y*b.y-a.z*b.z);
        public static Vector3 operator *(Quaternion a,Vector3 v)
        {var u=new Vector3(a.x,a.y,a.z);return v+Vector3.Cross(u,Vector3.Cross(u,v)+v*a.w)*2;}
    }
    public static class Mathf
    {
        public const float PI=(float)Math.PI;public static float Cos(float v)=>(float)Math.Cos(v);public static float Sin(float v)=>(float)Math.Sin(v);
        public static float Sqrt(float v)=>(float)Math.Sqrt(v);public static float Min(float a,float b)=>Math.Min(a,b);public static int Min(int a,int b)=>Math.Min(a,b);
        public static float Max(float a,float b)=>Math.Max(a,b);public static float Abs(float a)=>Math.Abs(a);
        public static float Clamp(float a,float b,float c)=>Math.Min(c,Math.Max(a,b));
        public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp(t,0,1);
        public static float Repeat(float a,float b)=>Clamp(a-(float)Math.Floor(a/b)*b,0,b);
        public static float SmoothStep(float a,float b,float t){t=Clamp(t,0,1);return Lerp(a,b,t*t*(3-2*t));}
    }
    public class Mesh
    {
        public string name;public Vector3[] vertices,normals;public Vector2[] uv;
        public List<int>[] indices;
        public int subMeshCount {get=>indices.Length;set=>indices=Enumerable.Range(0,value).Select(_=>new List<int>()).ToArray();}
        public void SetVertices(List<Vector3> v)=>vertices=v.ToArray();
        public void SetNormals(List<Vector3> v)=>normals=v.ToArray();
        public void SetUVs(int i,List<Vector2> v)=>uv=v.ToArray();
        public void SetTriangles(List<int> v,int i,bool b)=>indices[i]=v;
        public void RecalculateBounds(){}
    }
}
namespace Greywood
{
    public static class Expedition{public const int FirstWildDeer=16310;}
    public enum CountySeason{Summer,Autumn,Winter,Spring}
}
public static class DeerGeometryHarness
{
    static void Need(bool ok,string message){if(!ok)throw new Exception(message);}
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        int verts=0,tris=0;var folder=args[0];Directory.CreateDirectory(folder);
        foreach(Greywood.DeerPart part in Enum.GetValues(typeof(Greywood.DeerPart)))
        {
            var f=Greywood.DeerAppearance.Build(part);var m=f.Mesh;
            var v=m.vertices;var welded=new Dictionary<(int,int,int),int>();int[] ids=new int[v.Length];
            for(int i=0;i<v.Length;i++)
            {
                var p=v[i];Need(float.IsFinite(p.x+p.y+p.z),part+" finite");Need(Math.Abs(m.normals[i].magnitude-1)<.01,part+" normals");
                var key=((int)Math.Round(p.x*100000),(int)Math.Round(p.y*100000),(int)Math.Round(p.z*100000));
                if(!welded.TryGetValue(key,out int index))welded[key]=index=welded.Count;ids[i]=index;
            }
            var edges=new Dictionary<(int,int),int>();int count=0;
            void Edge(int a,int b){var k=(Math.Min(a,b),Math.Max(a,b));edges.TryGetValue(k,out int n);edges[k]=n+1;}
            foreach(var sub in m.indices)for(int i=0;i<sub.Count;i+=3)
            {
                int a=sub[i],b=sub[i+1],c=sub[i+2];
                Need(UnityEngine.Vector3.Cross(v[b]-v[a],v[c]-v[a]).sqrMagnitude>1e-15f,part+" nondegenerate");
                Edge(ids[a],ids[b]);Edge(ids[b],ids[c]);Edge(ids[c],ids[a]);count++;
            }
            Need(edges.Values.All(n=>n==2),part+" welded closed surface");
            Need(v.Length<1800&&count<2000,part+" budget");verts+=v.Length;tris+=count;
            using var writer=new StreamWriter(Path.Combine(folder,part+".obj"));
            writer.WriteLine("# actual DeerAppearance managed geometry, source audit only");
            foreach(var p in v)writer.WriteLine($"v {p.x:R} {p.y:R} {p.z:R}");
            foreach(var uv in m.uv)writer.WriteLine($"vt {uv.x:R} {uv.y:R}");
            foreach(var n in m.normals)writer.WriteLine($"vn {n.x:R} {n.y:R} {n.z:R}");
            for(int s=0;s<m.indices.Length;s++)
            {
                writer.WriteLine("g "+f.Slots[s]);
                var sub=m.indices[s];for(int i=0;i<sub.Count;i+=3)
                {int a=sub[i]+1,b=sub[i+1]+1,c=sub[i+2]+1;writer.WriteLine($"f {a}/{a}/{a} {b}/{b}/{b} {c}/{c}/{c}");}
            }
            Console.WriteLine($"{part}: {v.Length} vertices {count} tris, {welded.Count} welded vertices, bounds {v.Min(p=>p.x):F4}..{v.Max(p=>p.x):F4} / {v.Min(p=>p.y):F4}..{v.Max(p=>p.y):F4} / {v.Min(p=>p.z):F4}..{v.Max(p=>p.z):F4}");
        }
        int fits=0;float error=0;
        foreach(bool flee in new[]{false,true})foreach(float motion in new[]{0f,.4f,1f})for(int frame=0;frame<120;frame++)
        {
            float phase=frame/120f,bob=motion*(-(flee?.058f:.032f)+(flee?.028f:.015f)*UnityEngine.Mathf.Sin(phase*UnityEngine.Mathf.PI*4));
            float[] y=new float[4],z=new float[4];
            for(int i=0;i<4;i++)
            {
                var step=Greywood.DeerAppearance.FootTravel(i,phase,flee,motion);
                y[i]=Greywood.DeerAppearance.HoofHeight+step.y+(i%2==0?-.08f:.05f);z[i]=Greywood.DeerAppearance.Hip(i).z+step.x;
                bob=Math.Min(bob,Greywood.DeerAppearance.MaximumBodyBob(i,y[i],z[i]));
            }
            for(int i=0;i<4;i++)
            {
                var fit=Greywood.DeerAppearance.SolveLeg(i,y[i]-bob,z[i]);Need(fit.Reachable,"reachable fitted leg");
                float a=i<2?Greywood.DeerAppearance.FrontUpper:Greywood.DeerAppearance.RearUpper,b=i<2?Greywood.DeerAppearance.FrontLower:Greywood.DeerAppearance.RearLower;
                var h=Greywood.DeerAppearance.Hip(i);var knee=h+fit.Upper*UnityEngine.Vector3.down*a;
                var foot=knee+fit.Upper*fit.Lower*UnityEngine.Vector3.down*b;
                float actual=UnityEngine.Vector3.Distance(foot,fit.FootEnd);error=Math.Max(error,actual);
                Need(actual<.0001f&&Math.Abs(fit.FootEnd.y-(y[i]-bob))<.0001f&&Math.Abs(fit.FootEnd.z-z[i])<.0001f,"fitted actual ankle");
                Need(UnityEngine.Vector3.Distance(fit.Upper*fit.Lower*fit.Hoof*UnityEngine.Vector3.up,UnityEngine.Vector3.up)<.0001f,"level sole");
                fits++;
            }
        }
        Console.WriteLine($"PASS {verts} source-geometry vertices, {tris} triangles across 12 closed sections; {fits} fitted leg states, worst endpoint error {error:R}m");
    }
}
