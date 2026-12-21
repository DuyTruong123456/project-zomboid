using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Transform[] traceMarks=new Transform[Expedition.MaxBloodTraces];
        void DrawBloodTraces()
        {
            for(int i=0;i<traceMarks.Length;i++)
            {
                var mark=i<game.bloodTraces.Count?game.bloodTraces[i]:null;
                bool show=mark!=null&&mark.floor==game.level&&mark.life>0&&game.Range(mark.x,mark.z)<20&&game.VisibleAt(mark.x,mark.z);
                if(show)
                {
                    if(!traceMarks[i])
                    {
                        var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);obj.name="Fading trail mark";
                        var hit=obj.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                        obj.GetComponent<Renderer>().sharedMaterial=Enamel(0x65352d);
                        traceMarks[i]=obj.transform;
                    }
                    float size=Mathf.Lerp(.07f,.18f,Mathf.Clamp01(mark.life/Expedition.BloodTraceLifetime));
                    var t=traceMarks[i];t.gameObject.SetActive(true);t.position=Footing(mark.x,mark.z)+Vector3.up*.014f;
                    t.localScale=new Vector3(size,.009f,size*.63f);
                    t.rotation=Quaternion.Euler(0,mark.id*37%180,0);
                }
                else if(traceMarks[i])traceMarks[i].gameObject.SetActive(false);
            }
        }
        void FreeBloodTraces()
        {
            foreach(var t in traceMarks)if(t)Destroy(t.gameObject);
        }
    }
}
