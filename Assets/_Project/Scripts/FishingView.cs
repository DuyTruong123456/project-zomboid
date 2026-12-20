using UnityEngine;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform fishingRod,fishingBobber;
        LineRenderer fishingLine;
        void DrawFishingVisual()
        {
            bool show=inRun&&game.ForestFishingWork;
            if(show&&!fishingRod)
            {
                Transform Shape(string name,PrimitiveType kind,Material m)
                {
                    var obj=GameObject.CreatePrimitive(kind);obj.name=name;
                    var hit=obj.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                    obj.GetComponent<Renderer>().sharedMaterial=m;return obj.transform;
                }
                fishingRod=Shape("Improvised fishing rod",PrimitiveType.Cylinder,RainMaterial("Fishing rod timber",0x795c37,.14f));
                fishingBobber=Shape("Red fishing float",PrimitiveType.Sphere,RainMaterial("Fishing float enamel",0xd04c31,.30f));
                fishingBobber.localScale=new Vector3(.115f,.115f,.115f);
                var line=new GameObject("Fishing line");fishingLine=line.AddComponent<LineRenderer>();
                fishingLine.sharedMaterial=RainMaterial("Fishing line material",0xd5d6ba,.10f);
                fishingLine.positionCount=3;fishingLine.startWidth=.018f;fishingLine.endWidth=.012f;
            }
            if(!fishingRod)return;
            fishingRod.gameObject.SetActive(show);fishingBobber.gameObject.SetActive(show);fishingLine.gameObject.SetActive(show);
            if(!show)return;
            var handle=survivor.WorkGrip;
            var point=new Vector3(ForestGoods.FishX-.18f,-.035f+.035f*Mathf.Sin(clock*6),ForestGoods.FishZ-2.22f);
            var direction=point-handle;direction.y=0;direction=direction.normalized;
            var tip=handle+direction*1.20f+Vector3.up*.18f;
            var rod=tip-handle;fishingRod.SetPositionAndRotation((tip+handle)*.5f,Quaternion.FromToRotation(Vector3.up,rod));
            fishingRod.localScale=new Vector3(.029f,rod.magnitude*.5f,.029f);
            fishingBobber.position=point;
            fishingLine.SetPosition(0,tip);fishingLine.SetPosition(1,Vector3.Lerp(tip,point,.52f)+Vector3.down*.13f);
            fishingLine.SetPosition(2,point);
        }
    }
}
