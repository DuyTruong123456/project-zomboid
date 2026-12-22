using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class Infected
    {
        // Zero is an unknown/pre-renewal death, never interpreted as long ago.
        public double ambientRespawnDue;
        public int ambientRespawnDistrict,ambientRespawnGeneration;
    }
    public sealed partial class Expedition
    {
        public const int ExpandedPopulationVersion=1,CrowdIdentityBase=6000000;
        public const int RenewalMinutes=3*1440;
        const float SpawnDistance=28,MinActorSpacing=1.25f;
        public int populationRenewalVersion;
        // Saved per expedition; zero is the original three-day rule, including
        // every old save that lacks a renewal preference.
        public int populationRenewalPolicy;
        public const int RenewalPolicyCount=3;
        public int RenewalPolicy=>populationRenewalPolicy>=0&&populationRenewalPolicy<RenewalPolicyCount?populationRenewalPolicy:0;
        public int ConfiguredRenewalMinutes=>RenewalPolicy switch {1=>7*1440,2=>0,_=>RenewalMinutes};
        public static string RenewalPolicyLabel(int index)=>index switch {1=>"Renewal: 7 days",2=>"Renewal: off",_=>"Renewal: 3 days"};

        public int[] supplementalPopulationSpent=new int[9];
        [NonSerialized] double nextRenewalAttempt;
        [NonSerialized] float populationSightDistance=SpawnDistance;
        public void SetPopulationSightDistance(float distance){populationSightDistance=float.IsNaN(distance)||float.IsInfinity(distance)?SpawnDistance:Math.Max(SpawnDistance,Math.Min(80,distance));}
        public bool ExpandedPopulation=>populationRenewalVersion==ExpandedPopulationVersion;
        public static int SupplementalId(int district,int slot)=>CrowdIdentityBase+district*64+slot;
        public static bool SupplementalIdentity(int id)=>id>=CrowdIdentityBase&&id<CrowdIdentityBase+9*64;
        public int SupplementalBudget(int district)
            =>district>=0&&district<9&&ExpandedPopulation?2*(district==4?13:AmbientPopulationRules.Budget(district,PopulationPreset)):0;
        public int ConfiguredExpandedPopulation
        {
            get
            {
                int budget=13;for(int d=0;d<9;d++)budget+=AmbientPopulationRules.Budget(d,PopulationPreset)+SupplementalBudget(d);
                return budget;
            }
        }
        public int SupplementalCount(int district)=>enemies.FindAll(e=>e.id>=SupplementalId(district,0)&&e.id<SupplementalId(district,64)).Count;
        double PopulationClock=>day*1440d+minutes+clockResidual;
        static readonly int[] CrowdLandmarks={88,Parcel.Police,Parcel.Mercy,Parcel.School,Parcel.Mall,Parcel.Prison,Parcel.Market,RailYard.Id,Parcel.MilitaryCheckpoint,Parcel.AirportTerminal};

        public void EnablePopulationRenewal()
        {
            if(!ExpandedPopulation)
            {
                populationRenewalVersion=ExpandedPopulationVersion;
                RestorePopulationRenewal();
            }
            PopulateSupplementalDistrict(County.Zone(X,Z));
        }
        bool CrowdPointClear(int district,float x,float z,float minRange,int excludeId)
        {
            if(County.Zone(x,z)!=district||Math.Abs(x)>County.Edge-1f||Math.Abs(z)>County.Edge-1f||
               Range(x,z)<minRange||!MigrationClear(x,z,x,z,.40f))return false;
            foreach(var e in enemies)
                if(e.id!=excludeId&&e.level==0&&Distance(e.x,e.z,x,z)<MinActorSpacing)return false;
            foreach(var p in camp.people)
                if(p.Active&&p.level==0&&p.Gap(x,z)<2)return false;
            return true;
        }
        bool TryCrowdPoint(int district,int slot,float minRange,int excludeId,out float x,out float z)
        {
            // Two thirds of the supplemental slots first try actual busy
            // landmark grounds/approaches in their originating district.
            var anchors=new List<Parcel>();
            foreach(int id in CrowdLandmarks){var h=ByKey(id);if(h!=null&&County.Zone(h.x,h.z)==district)anchors.Add(h);}
            if(anchors.Count>0&&slot%3!=0)
            {
                for(int a=0;a<anchors.Count;a++)
                {
                    var h=anchors[(slot+a)%anchors.Count];
                    for(int j=0;j<72;j++)
                    {
                        float angle=slot*2.399963f+j*.71913f;
                        float gap=2.35f+(j/12)*1.45f;
                        float px=h.x+(float)Math.Cos(angle)*(h.w+gap),pz=h.z+(float)Math.Sin(angle)*(h.d+gap);
                        if(CrowdPointClear(district,px,pz,minRange,excludeId)){x=px;z=pz;return true;}
                    }
                }
            }
            // Actual county geometry and roads; quiet districts still have
            // fewer budgeted actors. A deterministic wider search avoids
            // placing new bodies on buildings or within the camera approach.
            int col=district%3,row=district/3;
            float loX=col==0?-218:col==1?-28.7f:31.3f,hiX=col==0?-31.3f:col==1?28.7f:218;
            float loZ=row==0?-218:row==1?-28.7f:31.3f,hiZ=row==0?-31.3f:row==1?28.7f:218;
            const float step=2.35f;
            int nx=1+(int)((hiX-loX)/step),nz=1+(int)((hiZ-loZ)/step),total=nx*nz;
            int start=(int)(((long)(slot+1)*7919+district*353L)%total);
            for(int pass=0;pass<2;pass++)
                for(int j=0;j<total;j++)
                {
                    int i=(start+j)%total;
                    float px=loX+i%nx*step,pz=loZ+i/nx*step;
                    if(pass==0&&County.StreetDistance(px,pz)>3.4f)continue;
                    if(CrowdPointClear(district,px,pz,minRange,excludeId)){x=px;z=pz;return true;}
                }
            x=z=0;return false;
        }
        Infected MakeSupplemental(int district,int slot,float x,float z)
        {
            int id=SupplementalId(district,slot);
            // Existing crawling mechanics and animated rig, intentionally more
            // frequent in high-traffic, wrecked civic/industrial areas.
            int crawlerEvery=district is 2 or 5 or 6 or 8?5:8;
            if(slot%crawlerEvery==0)return new Infected(id,x,z){crawler=true,missing=12,injury=Affliction.Dragging,hp=38};
            if(slot%7==2)return new Infected(id,x,z,true);
            return new Infected(id,x,z);
        }
        public int PopulateSupplementalDistrict(int district)
        {
            int budget=SupplementalBudget(district);
            if(budget==0||enemies.Count>=480||(supplementalPopulationSpent[district]&((1<<budget)-1))==((1<<budget)-1))return 0;
            MigrationObstacles();
            int added=0;
            for(int i=0;i<budget&&enemies.Count<480;i++)
            {
                int bit=1<<i,id=SupplementalId(district,i);
                if((supplementalPopulationSpent[district]&bit)!=0)continue;
                if(enemies.Exists(e=>e.id==id)){supplementalPopulationSpent[district]|=bit;continue;}
                if(!TryCrowdPoint(district,i,populationSightDistance,id,out float x,out float z))continue;
                enemies.Add(MakeSupplemental(district,i,x,z));supplementalPopulationSpent[district]|=bit;added++;
            }
            return added;
        }
        bool MayRenew(Infected e)
        {
            if(e==null||e.wildDeer||e.zooAnimal!=0||e.raidAssignment!=0||e.raidHome!=0||e.procession||e.level!=0)return false;
            if(SupplementalIdentity(e.id)||e.id>=1000&&e.id<1180||e.id>=1&&e.id<=12)return true;
            // Procedural ordinary house encounters only, not authored quest
            // guards, pinned special walker, named animals, or raid actors.
            return e.id>=2150&&parcels.Exists(p=>p.id==e.id-2000&&p.id>=150);
        }
        public void RecordAmbientDeath(Infected actor)
        {
            int delay=ConfiguredRenewalMinutes;
            if(delay<=0||actor==null||actor.hp>0||!MayRenew(actor)||actor.ambientRespawnDue>0)return;
            actor.ambientRespawnDue=PopulationClock+delay;
            actor.ambientRespawnDistrict=County.Zone(actor.x,actor.z)+1;
        }
        Infected RenewedIdentity(Infected old,int district,float x,float z)
        {
            Infected result;
            if(SupplementalIdentity(old.id))
            {
                int originalDistrict=(old.id-CrowdIdentityBase)/64,slot=(old.id-CrowdIdentityBase)%64;
                result=MakeSupplemental(originalDistrict,slot,x,z);
            }
            else if(old.id>=1000&&old.id<1180)
                result=BaselineInfected((old.id-1000)/20,(old.id-1000)%20,x,z);
            else if(old.id<=12)
            {
                result=new Infected(old.id,x,z,old.id is 4 or 5);
                if(old.id==2)result.injury=Affliction.Limping;
                if(old.id==11){result.brute=true;result.hp=145;}
                if(old.id==12){result.crawler=true;result.missing=12;result.injury=Affliction.Dragging;result.hp=38;}
            }
            else result=new Infected(old.id,x,z,(old.id-2000)%4==0);
            result.ambientRespawnGeneration=old.ambientRespawnGeneration+1;
            return result;
        }
        public int RenewAmbientPopulation()
        {
            if(!ExpandedPopulation||ConfiguredRenewalMinutes<=0)return 0;
            double now=PopulationClock;
            // Begin conservative cooldown on unknown legacy corpses rather
            // than instantly renewing them at load.
            foreach(var e in enemies)if(e.hp<=0)RecordAmbientDeath(e);
            if(!enemies.Exists(e=>e.hp<=0&&MayRenew(e)&&e.ambientRespawnDue>0&&e.ambientRespawnDue<=now&&Range(e.x,e.z)>=populationSightDistance))return 0;
            MigrationObstacles();int renewed=0;
            for(int i=0;i<enemies.Count&&renewed<4;i++)
            {
                var e=enemies[i];
                if(e.hp>0||!MayRenew(e)||e.ambientRespawnDue<=0||e.ambientRespawnDue>now||Range(e.x,e.z)<populationSightDistance)continue;
                int district=e.ambientRespawnDistrict>=1&&e.ambientRespawnDistrict<=9?e.ambientRespawnDistrict-1:County.Zone(e.x,e.z);
                int slot=(int)((Math.Abs((long)e.id)+e.ambientRespawnGeneration*17L)%257);
                if(!TryCrowdPoint(district,slot,populationSightDistance,e.id,out float x,out float z))continue;
                enemies[i]=RenewedIdentity(e,district,x,z);renewed++;
            }
            return renewed;
        }
        void PopulationRenewalClock()
        {
            if(!ExpandedPopulation||ConfiguredRenewalMinutes<=0)return;
            double now=PopulationClock;
            if(now<nextRenewalAttempt)return;
            nextRenewalAttempt=now+5;RenewAmbientPopulation();
        }
        public void RestorePopulationRenewal()
        {
            if(populationRenewalVersion!=ExpandedPopulationVersion)populationRenewalVersion=0;
            populationRenewalPolicy=RenewalPolicy;
            if(supplementalPopulationSpent==null||supplementalPopulationSpent.Length!=9)supplementalPopulationSpent=new int[9];
            for(int d=0;d<9;d++)
            {
                int budget=SupplementalBudget(d);
                if(ExpandedPopulation)supplementalPopulationSpent[d]&=(1<<budget)-1;
            }
            foreach(var e in enemies)
            {
                if(SupplementalIdentity(e.id))
                {
                    int d=(e.id-CrowdIdentityBase)/64,slot=(e.id-CrowdIdentityBase)%64;
                    if(slot<31)supplementalPopulationSpent[d]|=1<<slot;
                }
                if(double.IsNaN(e.ambientRespawnDue)||double.IsInfinity(e.ambientRespawnDue)||e.ambientRespawnDue<0)e.ambientRespawnDue=0;
                if(e.hp>0){e.ambientRespawnDue=0;e.ambientRespawnDistrict=0;}
                else if(ExpandedPopulation)RecordAmbientDeath(e);
                e.ambientRespawnGeneration=Math.Max(0,Math.Min(100000,e.ambientRespawnGeneration));
            }
        }
    }
}
