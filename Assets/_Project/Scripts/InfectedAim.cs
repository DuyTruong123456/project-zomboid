using UnityEngine;

namespace Greywood
{
    sealed partial class ResidentView
    {
        // The directional simulation decides which actor intercepts the blow.
        // This only identifies the anatomical region on the visible, posed mesh.
        public bool PickRegion(Infected target,Camera camera,Vector2 cursor,
            out ZoneHit zone,out int side,out float score)
        {
            zone=ZoneHit.Torso;side=-1;score=1;
            if(subject!=target || !initialized || !root.gameObject.activeInHierarchy || fallen)return false;
            float pixels=camera.pixelHeight/(2*camera.orthographicSize);
            ZoneHit region=ZoneHit.Torso;
            int limb=-1;
            float best=1;
            void Segment(Vector3 start,Vector3 end,float radius,ZoneHit part,int index=-1)
            {
                Vector2 a=camera.WorldToScreenPoint(start),b=camera.WorldToScreenPoint(end);
                var span=b-a;
                float t=Mathf.Clamp01(Vector2.Dot(cursor-a,span)/Mathf.Max(.001f,span.sqrMagnitude));
                float width=radius*pixels*size+3;
                float distance=(cursor-a-t*span).sqrMagnitude/(width*width);
                if(distance>=best)return;
                best=distance;region=part;limb=index;
            }
            Segment(head.position,head.position+(head.position-spine.position).normalized*.14f,.153f,ZoneHit.Head);
            Segment(spine.parent.position,Vector3.Lerp(spine.position,head.position,.71f),.24f,ZoneHit.Torso);
            for(int i=0;i<2;i++)
            {
                if((target.missing&(1<<i))==0)
                {
                    Segment(arms[i].position,elbows[i].position,.115f,ZoneHit.Arm,i);
                    Segment(elbows[i].position,hands[i].position,.1f,ZoneHit.Arm,i);
                }
                if((target.missing&(4<<i))==0)
                {
                    Segment(thighs[i].position,knees[i].position,.14f,ZoneHit.Leg,i);
                    Segment(knees[i].position,feet[i].position,.12f,ZoneHit.Leg,i);
                }
            }
            zone=region;side=limb;score=best;return best<1;
        }

        // A previously upright rig keeps its own gait during the collapse.
        // Raise the chest before planting the hands, keeping the hips on the road.
        void BraceCrawl(float floor)
        {
            var axis=head.position-spine.position;
            float needed=floor+.16f*size-head.position.y;
            if(needed<=0 || axis.sqrMagnitude<.01f)return;
            var plane=Vector3.ProjectOnPlane(axis,Vector3.up);
            if(plane.sqrMagnitude<.00001f)return;
            float vertical=Mathf.Min(axis.magnitude*.82f,axis.y+needed);
            var goal=plane.normalized*Mathf.Sqrt(Mathf.Max(0,axis.sqrMagnitude-vertical*vertical))+Vector3.up*vertical;
            spine.rotation=Quaternion.FromToRotation(axis,goal)*spine.rotation;
        }
    }
}
