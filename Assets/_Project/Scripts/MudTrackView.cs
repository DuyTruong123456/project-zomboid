using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Transform[] mudPrintViews=new Transform[Expedition.MudTrackCap];
        readonly Transform[] hoofPrintViews=new Transform[Expedition.DeerTrackCap];
        readonly Transform[] infectedPrintViews=new Transform[Expedition.InfectedTrackCap];
        Mesh mudSole,hoofSole;
        MaterialPropertyBlock mudPrintColor;
        Mesh MudSole()
        {
            if(mudSole)return mudSole;
            var v=new List<Vector3>();var tris=new List<int>();
            // Two low rounded tread patches from real boot-sized visual
            // dimensions, avoiding a giant solid disc or any collider.
            void Stamp(float z,float wide,float longSide)
            {
                int a=v.Count;v.Add(new Vector3(0,0,z));
                for(int j=0;j<8;j++)
                {float angle=j*Mathf.PI/4;v.Add(new Vector3(Mathf.Cos(angle)*wide,0,z+Mathf.Sin(angle)*longSide));}
                for(int j=0;j<8;j++){tris.Add(a);tris.Add(a+1+(j+1)%8);tris.Add(a+1+j);}
            }
            Stamp(.055f,.057f,.071f);Stamp(-.071f,.045f,.041f);
            mudSole=new Mesh{name="Shared muddy bootprint"};mudSole.SetVertices(v);mudSole.SetTriangles(tris,0);mudSole.RecalculateNormals();mudSole.RecalculateBounds();return mudSole;
        }
        Mesh HoofSole()
        {
            if(hoofSole)return hoofSole;
            var v=new List<Vector3>();var tris=new List<int>();
            foreach(int side in new[]{-1,1})
            {
                int i=v.Count;float x=side*.018f;
                v.Add(new Vector3(x,0,.006f));v.Add(new Vector3(x-side*.011f,0,-.042f));
                v.Add(new Vector3(x+side*.015f,0,-.032f));v.Add(new Vector3(x+side*.017f,0,.015f));v.Add(new Vector3(x,0,.050f));
                for(int n=0;n<4;n++){int a=1+n,b=1+(n+1)%4;if(side>0){tris.Add(i);tris.Add(i+b);tris.Add(i+a);}else{tris.Add(i);tris.Add(i+a);tris.Add(i+b);}}
            }
            hoofSole=new Mesh{name="Shared paired cloven hoof impression"};hoofSole.SetVertices(v);hoofSole.SetTriangles(tris,0);hoofSole.RecalculateNormals();hoofSole.RecalculateBounds();return hoofSole;
        }
        void DrawWildTracks()
        {
            for(int i=0;i<hoofPrintViews.Length;i++)
            {
                var m=i<game.deerTracks.Count?game.deerTracks[i]:null;
                bool show=m!=null&&game.level==0&&m.life>0&&game.Range(m.x,m.z)<15&&game.VisibleAt(m.x,m.z)&&game.Clear(game.X,game.Z,m.x,m.z);
                if(!show){if(hoofPrintViews[i]&&hoofPrintViews[i].gameObject.activeSelf)hoofPrintViews[i].gameObject.SetActive(false);continue;}
                if(!hoofPrintViews[i])
                {
                    var o=new GameObject("Fading wild deer hoof impression");o.AddComponent<MeshFilter>().sharedMesh=HoofSole();
                    var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=Enamel(0x594638);r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
                    hoofPrintViews[i]=o.transform;mudPrintColor??=new MaterialPropertyBlock();
                }
                var t=hoofPrintViews[i];if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
                t.position=Footing(m.x,m.z)+Vector3.up*.017f;t.rotation=Quaternion.Euler(0,m.yaw,0);
                float fade=Mathf.Clamp01(m.life/(m.frost?Expedition.DeerFrostLifetime:Expedition.DeerTrackLifetime));
                t.localScale=Vector3.one*Mathf.Lerp(.6f,1,fade);
                mudPrintColor.SetColor("_BaseColor",m.frost?Color.Lerp(Tint(0xc2c8b7),Tint(0x53634f),fade):Color.Lerp(Tint(0x7e705d),Tint(0x48382b),fade));
                t.GetComponent<MeshRenderer>().SetPropertyBlock(mudPrintColor);
            }
        }
        void DrawInfectedTracks()
        {
            for(int i=0;i<infectedPrintViews.Length;i++)
            {
                var m=i<game.infectedTracks.Count?game.infectedTracks[i]:null;
                bool show=m!=null&&game.level==0&&m.life>0&&game.Range(m.x,m.z)<13&&game.VisibleAt(m.x,m.z)&&game.VisualClear(game.X,game.Z,m.x,m.z);
                if(!show){if(infectedPrintViews[i]&&infectedPrintViews[i].gameObject.activeSelf)infectedPrintViews[i].gameObject.SetActive(false);continue;}
                if(!infectedPrintViews[i])
                {
                    var o=new GameObject("Fading infected shoe impression");o.AddComponent<MeshFilter>().sharedMesh=MudSole();
                    var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=Enamel(0x594638);r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
                    infectedPrintViews[i]=o.transform;mudPrintColor??=new MaterialPropertyBlock();
                }
                var t=infectedPrintViews[i];if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
                t.position=Footing(m.x,m.z)+Vector3.up*.018f;t.rotation=Quaternion.Euler(0,m.yaw,0);
                float fade=Mathf.Clamp01(m.life/(m.frost?Expedition.InfectedFrostLifetime:Expedition.InfectedTrackLifetime))*m.strength;
                t.localScale=new Vector3(.85f,1,1.12f)*Mathf.Lerp(.63f,1,fade);
                mudPrintColor.SetColor("_BaseColor",m.frost?Color.Lerp(Tint(0xc2c8b7),Tint(0x657064),fade):Color.Lerp(Tint(0x7e705d),Tint(0x56463a),fade));
                t.GetComponent<MeshRenderer>().SetPropertyBlock(mudPrintColor);
            }
        }
        void DrawMudTracks()
        {
            DrawWildTracks();DrawInfectedTracks();
            for(int i=0;i<mudPrintViews.Length;i++)
            {
                var m=i<game.mudTracks.Count?game.mudTracks[i]:null;
                bool show=m!=null&&m.floor==game.level&&m.life>0&&(!m.frost||CountyFrostAppearance.Condition(game)==GroundFrost.Heavy)&&game.Range(m.x,m.z)<22&&game.VisibleAt(m.x,m.z);
                if(!show){if(mudPrintViews[i]&&mudPrintViews[i].gameObject.activeSelf)mudPrintViews[i].gameObject.SetActive(false);continue;}
                if(!mudPrintViews[i])
                {
                    var o=new GameObject("Fading muddy bootprint");o.AddComponent<MeshFilter>().sharedMesh=MudSole();
                    var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=Enamel(0x594638);r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=true;
                    mudPrintViews[i]=o.transform;mudPrintColor??=new MaterialPropertyBlock();
                }
                var t=mudPrintViews[i];if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
                t.position=Footing(m.x,m.z)+Vector3.up*.016f;t.rotation=Quaternion.Euler(0,m.yaw,0);
                float fade=Mathf.Clamp01(m.life/(m.frost?Expedition.FrostTrackLifetime:Expedition.MudTrackLifetime))*m.strength;
                t.localScale=Vector3.one*Mathf.Lerp(.56f,1,fade);
                // Frost retains its compressed grass tint. Actual carried mud
                // is more legible on the dark indoor floor and rugs.
                mudPrintColor.SetColor("_BaseColor",m.frost?Color.Lerp(Tint(0xc2c8b7),Tint(0x53634f),Mathf.SmoothStep(0,1,fade)):m.exposed?Color.Lerp(Tint(0x7e705d),Tint(0x4d3c2e),fade):Color.Lerp(Tint(0x756546),Tint(0xb69a6e),fade));
                t.GetComponent<MeshRenderer>().SetPropertyBlock(mudPrintColor);
            }
        }
        void FreeMudTracks()
        {
            foreach(var t in mudPrintViews)if(t)Destroy(t.gameObject);
            foreach(var t in infectedPrintViews)if(t)Destroy(t.gameObject);
            if(mudSole)Destroy(mudSole);
            foreach(var t in hoofPrintViews)if(t)Destroy(t.gameObject);
            if(hoofSole)Destroy(hoofSole);
        }
    }
}
