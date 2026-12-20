using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class RailYard
    {
        public const int Id=112,Signal=11295,Cache=11296,Encounter=16340,First=16341;
        public const float X=-174,Z=124,TrackX=-162.4f,Track2X=-158.65f,
            WagonZ=128.3f,TrolleyZ=114.8f,MastX=-164.25f,MastZ=119.8f;
        public const string Manifest="Sawtooth freight manifest",Control="Freight signal controller";
        public static readonly Block[] Blocks={
            new(TrackX,WagonZ,2.72f,7.9f),
            new(Track2X,TrolleyZ,2.3f,3.6f),
            new(MastX,MastZ,.26f,.26f),
            new(TrackX,141f,1.6f,.5f),
            new(Track2X,141f,1.6f,.5f)
        };
        public static void Install(List<Parcel> parcels)
        {
            var h=parcels.Find(p=>p.id==Id && p.name=="Rail workshop");
            if(h==null)return;
            h.clue="The last freight manifest lists a sealed fuel reserve. Restore the workshop power, replace the signal fuse, then open the reserve.";
            h.Find(Fixture.Note).label=Manifest;
            h.items.Add(new Fitting{id=Signal,house=h,kind=Fixture.Panel,label=Control,
                x=h.x+h.w-.24f,z=h.z-h.d+3.75f,yaw=-90,height=1.16f,state=new Change{id=Signal,broken=true}});
            h.items.Add(new Fitting{id=Cache,house=h,kind=Fixture.Box,label="Sealed freight fuel reserve",
                x=h.x+1.48f,z=h.z+h.d-.82f,yaw=0,loot=Item.Fuel,state=new Change{id=Cache,stock=2,locked=true}});
        }
    }
    public sealed partial class Expedition
    {
        public bool freightManifestRead;
        public Fitting RailSignal=>ByKey(RailYard.Id)?.items.Find(f=>f.id==RailYard.Signal);
        public bool SignalReady=>RailSignal is Fitting o && o.state.on && !o.state.broken;
        public bool SignalLive=>SignalReady && RailSignal.house.Power;
        bool ReadRailManifest(Fitting o)
        {
            if(o.house?.id!=RailYard.Id || o.label!=RailYard.Manifest)return false;
            freightManifestRead=true;
            Tell("Freight manifest copied • Restore the power and replace the signal fuse with scrap.");
            LogEntry(notice);return true;
        }
        void TestRailSignal(Fitting o)
        {
            if(o.id!=RailYard.Signal)return;
            if(!freightManifestRead){Tell("Read the freight manifest first");return;}
            if(!o.house.Power){Tell("Restore workshop electricity");return;}
            if(o.state.broken)
            {
                if(!bag.Take(Item.Parts)){Tell("Need one scrap to repair the signal");return;}
                o.state.broken=false;o.state.on=true;Changed(o);GainSkill(PlayerSkill.Workshop,1);
                Noise(o.X,o.Z,18,"interference");Milestone("Freight signal restored");
            }
            else {o.state.on=true;Changed(o);}
            Tell("Signal green • Freight reserve can be opened");FieldLeadRailSignal();
        }
        void ReleaseRailCache(Fitting o)
        {
            if(!freightManifestRead || !SignalLive){Tell("Read the manifest and test the powered freight signal");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            Noise(o.X,o.Z,9,"clatter");Tell("Freight fuel reserve unlocked");
        }
        void RailYardBlocks()
        {
            if(level==0 && Range(RailYard.X,RailYard.Z)<48)obstacles.AddRange(RailYard.Blocks);
        }
        void RestoreRailYard()
        {
            if(level!=0)return;
            bool Blocked(float x,float z)
            {foreach(var b in RailYard.Blocks)if(b.Overlaps(x,z))return true;return false;}
            var car=Car;
            if(!Blocked(X,Z)&&(car==null||!Blocked(car.x,car.z)))return;
            float sx=X,sz=Z;
            for(float r=.65f;r<14;r+=.35f)for(int n=0;n<20;n++)
            {
                double a=n*Math.PI*.1;float x=sx+r*(float)Math.Cos(a),z=sz+r*(float)Math.Sin(a);
                if(Blocked(x,z)||!Free(x,z))continue;
                X=CameraX=x;Z=CameraZ=z;if(car!=null){car.x=x;car.z=z;car.speed=0;}
                Plant();Refresh(true);return;
            }
        }
        void RailYardTravel()
        {
            if(level!=0 || inside!=null || !scares || Combat || surveyed.Contains(RailYard.Encounter) ||
               Range(RailYard.X,RailYard.Z)<13 || Range(RailYard.X,RailYard.Z)>28 || enemies.Count>505)return;
            var h=ByKey(RailYard.Id);if(h==null)return;
            var origin=new (float x,float z)[]{(RailYard.TrackX-2.25f,RailYard.WagonZ+1.6f),
                (RailYard.Track2X+2,RailYard.TrolleyZ+2.2f),(h.x+3.7f,h.z+h.d+1.3f)};
            var points=new(float x,float z)[3];
            for(int i=0;i<3;i++)
            {
                bool found=false;
                for(int n=0;n<36;n++)
                {
                    float r=n==0?0:.16f+n*.09f,a=n*2.399963f;
                    float x=origin[i].x+r*(float)Math.Cos(a),z=origin[i].z+r*(float)Math.Sin(a);
                    if(h.Contains(x,z)||Range(x,z)<12||!Free(x,z)||
                       enemies.Exists(e=>e.level==0&&e.hp>0&&Distance(x,z,e.x,e.z)<1.3f))continue;
                    bool overlap=false;for(int j=0;j<i;j++)if(Distance(x,z,points[j].x,points[j].z)<1.25f)overlap=true;
                    if(overlap)continue;points[i]=(x,z);found=true;break;
                }
                if(!found)return;
            }
            surveyed.Add(RailYard.Encounter);
            enemies.Add(Infected.Wild(RailYard.First,points[0].x,points[0].z,InfectedVariant.Caller));
            enemies.Add(Infected.Wild(RailYard.First+1,points[1].x,points[1].z,InfectedVariant.Listener));
            enemies.Add(new Infected(RailYard.First+2,points[2].x,points[2].z,true));
        }
    }
}
