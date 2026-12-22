using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class FieldArsenalChecks
    {
        static void Require(bool value,string label){if(!value)throw new Exception("Arsenal: "+label);}
        public static void Run()
        {
            Require((int)Item.Venison==28 && (int)Item.Rifle==29 && (int)Item.RifleAmmo==30 && (int)Item.SignalCharge==31,"append-only saved item IDs");
            Require(Pack.Labels.Length==Pack.Weight.Length && Pack.Labels.Length==Enum.GetValues(typeof(Item)).Length && (int)Item.Berries==32,"inventory arrays");
            var g=new Expedition{Open=true};
            g.enemies.Clear();g.obstacles.Clear();
            Require(!g.Draw(Expedition.FieldRifle) && g.ValidFieldArsenal(),"rifle unavailable until recovered");
            var station=g.parcels.Find(h=>h.id==Parcel.Police).above;
            var prison=g.parcels.Find(h=>h.id==Parcel.Prison).above;
            Require(station.items.FindAll(o=>o.loot==Item.Rifle && o.state.stock==1).Count==1,"unique locked evidence rifle fixture");
            Require(station.items.Exists(o=>o.loot==Item.RifleAmmo && o.state.stock>0) && prison.items.Exists(o=>o.loot==Item.SignalCharge && o.state.stock==2),"finite map loot");
            Require(g.bag.Add(Item.Rifle)&&g.bag.Add(Item.RifleAmmo,7)&&g.bag.Add(Item.Ammo,2),"pickup supplies");
            Require(g.RecoverRifle() && g.rifleOwned && g.bag.Count(Item.Rifle)==0 && !g.RecoverRifle(),"recover once without duplicate");
            var wheel=new List<int>();g.Choices(wheel);Require(wheel.Contains(Expedition.FieldRifle)&&wheel.FindAll(k=>k==Expedition.FieldRifle).Count==1,"single wheel entry");
            Require(g.Draw(Expedition.FieldRifle),"draw rifle");g.Hands(.34f);
            Require(g.RifleDrawn && !g.pistolDrawn && g.Drawn==Expedition.FieldRifle && g.MagazineCapacity==Expedition.RifleCapacity,"rifle drawn correctly");
            Require(g.StartReload(),"start rel");g.Hands(.8f);
            Require(g.rifleRounds==0 && g.bag.Count(Item.RifleAmmo)==7,"reload commits only after timer");
            g.Hands(.6f);
            Require(g.rifleRounds==Expedition.RifleCapacity && g.bag.Count(Item.RifleAmmo)==3 && g.rounds==6 && g.bag.Count(Item.Ammo)==2,"independent ammunition accounting");
            g.weaponDelay=0;var distant=new Infected(951,17,0);g.enemies.Add(distant);
            g.Attack(true,1,0);
            Require(distant.hp<=0 && g.rifleRounds==3 && g.rounds==6 && g.rifleWear==2,"distinct ranged rifle hit and finite ammunition");
            Require(!g.Draw(Expedition.Sidearm),"cooldown guards swapping");
            g.weaponDelay=0;Require(g.Draw(Expedition.Sidearm),"switch pistol");g.Hands(.34f);
            Require(g.pistolDrawn && !g.RifleDrawn && g.QuickWeapon==Expedition.FieldRifle,"quick return to rifle");
            var outsidePistolRange=new Infected(952,17,0);g.enemies.Add(outsidePistolRange);
            g.Attack(true,1,0);
            Require(g.rounds==5 && g.rifleRounds==3 && outsidePistolRange.hp==65,"pistol unchanged and no long hit");
            g.weaponDelay=0;Require(g.Draw(Expedition.FieldRifle),"return rifle");g.Hands(.34f);
            Require(g.StartReload(),"top up");Require(g.Draw(0),"cancel reload by drawing bat");g.Hands(.34f);
            Require(g.rifleRounds==3 && g.bag.Count(Item.RifleAmmo)==3,"cancel never consumes rifle rounds");
            Require(g.ValidFieldArsenal(),"valid final arsenal");g.rifleRounds=5;Require(!g.ValidFieldArsenal(),"malformed rifle capacity rejected");

            var pulse=new Expedition{Open=true};
            pulse.enemies.Clear();pulse.obstacles.Clear();pulse.bag.Add(Item.SignalCharge,2);
            var near=new Infected(960,5,0);
            var shielded=new Infected(961,5,2);
            var distant2=new Infected(962,9,0);
            var otherFloor=new Infected(963,5,0){level=1};
            pulse.obstacles.Add(new Block(5,1.0f,2f,.2f));
            pulse.enemies.AddRange(new[]{near,shielded,distant2,otherFloor});
            pulse.health=0;Require(!pulse.TossSignalCharge(5,0)&&pulse.bag.Count(Item.SignalCharge)==2,"dead player can never throw");pulse.health=100;
            Require(!pulse.TossSignalCharge(.5f,0) && pulse.bag.Count(Item.SignalCharge)==2,"invalid target does not consume");
            Require(pulse.TossSignalCharge(5,0),"valid fictional pulse");
            Require(pulse.bag.Count(Item.SignalCharge)==1 && near.hp==23 && near.stagger>1 && pulse.chargeFlash>0,"pulse damages/staggers exposed enemy exactly once");
            Require(shielded.hp==65 && distant2.hp==65 && otherFloor.hp==65,"walls, range and floors isolate pulse");
            Require(!pulse.TossSignalCharge(5,0) && near.hp==23,"pulse cannot duplicate during cooldown");
            pulse.TickClock(1);Require(pulse.chargeFlash==0,"pulse remains transient without persistent damage");
            var loot=new Expedition{scares=false};loot.enemies.Clear();
            var ground=loot.ByKey(Parcel.Police);var detention=ground.above;
            var crate=detention.items.Find(o=>o.loot==Item.Rifle);var gate=detention.items.Find(o=>o.label==Parcel.EvidenceGate);
            void Use(Fitting fitting,string action)
            {
                loot.level=fitting.house.Level;loot.X=fitting.X;loot.Z=fitting.Z-.65f;
                loot.Refresh(true);loot.enemies.Clear();loot.Act(fitting,action);
            }
            Use(gate,"Release");Require(gate.Solid,"evidence gate requires authorization");
            Use(ground.Find(Fixture.Note),"Inspect");Use(detention.Find(Fixture.Panel),"Switch on");
            Use(detention.Find(Fixture.Computer),"Inspect");Use(gate,"Release");Require(!gate.Solid,"evidence gate released");
            Use(crate,"Open");Use(crate,"Search");for(int i=0;i<70;i++)loot.Step(0,0,false,false,false,.05f);
            Require(crate.state.searched,"timed rifle crate search");Use(crate,"Take");
            Require(loot.bag.Count(Item.Rifle)==1 && crate.state.stock==0,"actual rifle loot acquired");
            Use(crate,"Take");Require(loot.bag.Count(Item.Rifle)==1 && loot.RecoverRifle(),"looted rifle cannot duplicate");
            Console.WriteLine("Field arsenal checks passed");
        }
    }
}
