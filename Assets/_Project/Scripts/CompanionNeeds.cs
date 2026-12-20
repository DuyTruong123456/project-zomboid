using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        [NonSerialized] public float fieldNeedDelay;
        [NonSerialized] public int fieldNeedLast;
        public float FieldEndurance=>Math.Max(.62f,1-.006f*Math.Max(0,fatigue-65)-.005f*Math.Max(0,thirst-70)-.004f*Math.Max(0,hunger-80)-.003f*Math.Max(0,woundSeverity-20));
    }
    public sealed partial class Expedition
    {
        int FieldNeedCode(Resident p)
        {
            if(p.hp<=0||!p.team&&!p.escort)return 0;
            if(p.bleedRate>0)return 5;
            if(p.woundSeverity>=50)return 6;
            if(!p.joined)return 0;
            if(p.hp<40)return 1;
            if(p.thirst>=72)return 2;
            if(p.hunger>=72)return 3;
            if(p.fatigue>=78)return 4;
            return 0;
        }
        static string NeedLabel(int code)=>code switch {1=>"Needs bandage",2=>"Needs water",3=>"Needs food",4=>"Needs a rest",5=>"Bleeding • bandage",6=>"Wound • salve or kit",_=>""};
        public bool FieldRestSafe(Resident p)
        {
            if(!p.team||!p.joined||p.escort||p.order!=Order.Stay||p.level!=level||p.hp<30||p.bleedRate>0||p.woundSeverity>=65||p.thirst>=85||p.hunger>=85||
               p.swing>0||p.hurt>0||Range(p.x,p.z)>12||Combat)return false;
            foreach(var e in enemies)if(e.hp>0&&!e.zooHealthy&&e.level==p.level&&p.Gap(e.x,e.z)<7)return false;
            if(level!=0)return inside!=null&&inside.Contains(p.x,p.z);
            if(Foxglove.Cover(p.x,p.z)||Math.Abs(p.x)<3.7f&&Math.Abs(p.z)<3.7f)return true;
            foreach(var h in nearby)if(h.Contains(p.x,p.z))return true;
            if(Math.Abs(p.x-Rainbreak.X)<2.18f&&Math.Abs(p.z-Rainbreak.Z)<5&&ByKey(Rainbreak.Lodge) is Parcel lodge)
            {
                float dz=lodge.z-lodge.d-p.z;if(dz>.08f&&dz<2.51f)return true;
            }
            return false;
        }
        public string FieldNeedLabel(Resident p)
        {
            int code=FieldNeedCode(p);
            if(code is 1 or 2 or 3 or 5 or 6)return NeedLabel(code);
            return p.fatigue>=20&&FieldRestSafe(p)?"Resting under cover":NeedLabel(code);
        }
        void FieldNeedTick(Resident p,float dt,float range)
        {
            p.fieldNeedDelay=Math.Max(0,p.fieldNeedDelay-dt);
            int code=FieldNeedCode(p);
            if(code==0){p.fieldNeedLast=0;return;}
            if(code==4&&FieldRestSafe(p))return;
            if(range>8||Combat||noticeTime>.1f||!Clear(X,Z,p.x,p.z)||code==p.fieldNeedLast&&p.fieldNeedDelay>0)return;
            p.fieldNeedLast=code;p.fieldNeedDelay=25;
            Tell(p.Name+" • "+NeedLabel(code));
        }
    }
}

