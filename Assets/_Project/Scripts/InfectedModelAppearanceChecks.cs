using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class InfectedModelAppearanceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Infected models: "+why);}
        public static void Run()
        {
            var walkers=new HashSet<string>();var runners=new HashSet<string>();var brutes=new HashSet<string>();var crawlers=new HashSet<string>();
            for(int id=100;id<250;id++)
            {
                string w=InfectedModelAppearance.Desired(1,id),r=InfectedModelAppearance.Desired(2,id);
                walkers.Add(w);runners.Add(r);brutes.Add(InfectedModelAppearance.Desired(3,id));crawlers.Add(InfectedModelAppearance.Desired(4,id));
                Need(w==InfectedModelAppearance.Desired(1,id)&&r==InfectedModelAppearance.Desired(2,id),"stable ID model");
                Need(w.StartsWith("Walker")&&r.StartsWith("Runner"),"preserves kind");
                Need(InfectedModelAppearance.Desired(1,id,true)=="Walker"&&InfectedModelAppearance.Desired(1,id,false,true)=="Walker","preserve actual uniform armor/fire crew");
                Need(InfectedModelAppearance.Desired(1,id,false,false,InfectedVariant.Caller)=="Walker"&&InfectedModelAppearance.Desired(3,id,true)=="Brute"&&InfectedModelAppearance.Desired(4,id,false,false,InfectedVariant.MireCrawler)=="Crawler","special kinds preserve authored models");
            }
            Need(walkers.Count==4&&runners.Count==3&&brutes.Count==2&&crawlers.Count==2,"same kind actual asset choices");
            Need(InfectedModelAppearance.Desired(1,Parcel.CinderStalker)=="Walker","named authored special preserved");
            foreach(string name in walkers)Need(InfectedModelAppearance.IdFor(1,name)>=100&&InfectedModelAppearance.IdFor(1,name,1)>=100&&InfectedModelAppearance.IdFor(1,name)!=InfectedModelAppearance.IdFor(1,name,1),"distinct identity per source model");
            Console.WriteLine("Infected models: four Walker, three Runner, two Brute and two Crawler stable same-kind choices, preserved authored roles and variants");
        }
    }
}
