using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Transform[] mudPrintViews=new Transform[Expedition.MudTrackCap];
        Mesh mudSole;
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
        void DrawMudTracks()
        {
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
            if(mudSole)Destroy(mudSole);
        }
    }
}
