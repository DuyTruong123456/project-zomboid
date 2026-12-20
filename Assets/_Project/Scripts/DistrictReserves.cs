using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Every district has a fixed append-only population budget. Materialized
        // is independent from player exploration, and dead identities are never
        // recreated on a later visit.
        public int districtReserveMask=1<<4;
        public bool DistrictMaterialized(int district)=>district>=0&&district<9&&(districtReserveMask&(1<<district))!=0;
        public int DistrictReserveRemaining(int district)
        {
            if(district<0||district>=9||DistrictMaterialized(district))return 0;
            int count=0;for(int i=0;i<County.Density[district];i++)if(!enemies.Exists(e=>e.id==1000+district*20+i))count++;
            return count;
        }
        Infected BaselineInfected(int district,int i,float x,float z)
            =>new Infected(1000+district*20+i,x,z,i%4==1){brute=i==5,crawler=i==3,hp=i==5?145:i==3?38:65};
        void DiscoverDistrictPopulation(int district)
        {
            if(DistrictMaterialized(district))return;
            // Keep the original authored first-visit positions for ordinary
            // discovery. Already mobilized reserve IDs are never duplicated.
            for(int i=0;i<County.Density[district]&&enemies.Count<512;i++)
            {
                int id=1000+district*20+i;if(enemies.Exists(e=>e.id==id))continue;
                float x=(district%3-1)*60+3,z=(district/3-1)*60-21+4.4f*i;
                if(Range(x,z)<9)z+=(z<Z?-11:11);
                z=Math.Max(-88,Math.Min(88,z));enemies.Add(BaselineInfected(district,i,x,z));
            }
            districtReserveMask|=1<<district;
        }
        bool MaterializeDistantReserve(int district)
        {
            if(DistrictMaterialized(district)||explored.Contains(district)||enemies.Count+DistrictReserveRemaining(district)>512)return false;
            MigrationObstacles();
            float centerX=(district%3-1)*60,centerZ=(district/3-1)*60,lane=centerX,best=float.MaxValue;
            foreach(int road in County.RoadsX)
            {
                if(County.Zone(road,centerZ)!=district)continue;
                float distance=Math.Abs(road-centerX);
                if(distance<best){lane=road;best=distance;}
            }
            var staged=new List<Infected>();
            for(int i=0;i<County.Density[district];i++)
            {
                int id=1000+district*20+i;if(enemies.Exists(e=>e.id==id))continue;
                bool found=false;
                for(int j=0;j<54;j++)
                {
                    int row=j/3,lateral=j%3-1;float offset=row%2==0?-(row/2)*1.45f:(row+1)/2*1.45f;
                    float x=lane+lateral*1.1f+(i%2==0?.46f:-.46f),z=centerZ-21+4.4f*i+offset;
                    if(County.Zone(x,z)!=district||Range(x,z)<28||!MigrationClear(x,z,x,z)||
                        enemies.Exists(e=>e.hp>0&&e.level==0&&Distance(e.x,e.z,x,z)<1.05f)||
                        staged.Exists(e=>Distance(e.x,e.z,x,z)<1.05f))continue;
                    staged.Add(BaselineInfected(district,i,x,z));found=true;break;
                }
                if(!found)return false; // Keep the entire finite budget latent until safely placed.
            }
            enemies.AddRange(staged);districtReserveMask|=1<<district;
            return staged.Count>0;
        }
        bool MobilizeAdjacentReserve()
        {
            // Offscreen materialization is triggered by significant actual
            // noise in an adjacent explored sector, never by arbitrary time.
            var choices=new List<(int source,float score)>();
            for(int source=0;source<9;source++)
            {
                if(DistrictMaterialized(source)||explored.Contains(source)||County.Density[source]==0)continue;
                float best=0;
                for(int dest=0;dest<9;dest++)
                {
                    if(!explored.Contains(dest)||Math.Abs(source%3-dest%3)+Math.Abs(source/3-dest/3)!=1||districtNoise[dest]<22)continue;
                    float diff=districtNoise[dest]-districtNoise[source];
                    if(diff>=12)best=Math.Max(best,diff);
                }
                if(best>0)choices.Add((source,best+County.Density[source]*.1f));
            }
            choices.Sort((a,b)=>{int cmp=b.score.CompareTo(a.score);return cmp!=0?cmp:a.source.CompareTo(b.source);});
            foreach(var choice in choices)if(MaterializeDistantReserve(choice.source))return true;
            return false;
        }
        void RestoreDistrictReserves()
        {
            districtReserveMask&=511;
            foreach(int d in explored)if(d>=0&&d<9)districtReserveMask|=1<<d;
            // Compatibility with pre-reserve or partially materialized saves:
            // a complete set of baseline identities is already spent.
            for(int d=0;d<9;d++)
            {
                bool complete=true;
                for(int i=0;i<County.Density[d];i++)if(!enemies.Exists(e=>e.id==1000+d*20+i)){complete=false;break;}
                if(complete)districtReserveMask|=1<<d;
            }
        }
    }
}
