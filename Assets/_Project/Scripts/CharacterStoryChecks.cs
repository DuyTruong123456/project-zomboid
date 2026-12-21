using System;
using System.Linq;

namespace Greywood
{
    public static class CharacterStoryChecks
    {
        static void Require(bool value,string detail){if(!value)throw new Exception("Character story: "+detail);}
        static Expedition RunWith(SurvivorOrigin origin)
        {
            var g=new Expedition{scares=false,silence=999};
            Require(g.ChooseOrigin(origin),"choose "+origin);
            g.enemies.Clear();return g;
        }
        static void At(Expedition g,float x,float z,int level=0)
        {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        static void Use(Expedition g,Fitting o,string action)
        {
            At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();
        }
        static void Wait(Expedition g,int count=80)
        {
            for(int i=0;i<count;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        }
        static void Finish(Expedition g)
        {
            Require(g.PersonalStoryStage==3&&!g.FilePersonalStory(),"report must return home");
            At(g,0,0);int load=g.locker.Load,points=g.MissionSkillPoints;
            Require(g.FilePersonalStory() && g.PersonalStoryCompleted && !g.FilePersonalStory(),"one-time home report");
            Require(g.locker.Load==load && g.tracking==0,"no artificial loot and tracker cleared");
            Require(g.MissionSkillPoints==points+3&&g.skillPersonalStoryRewarded,"personal completion awards skill points exactly once");
        }
        static void SearchTake(Expedition g,Fitting o)
        {
            if(!o.state.open)Use(g,o,"Open");Use(g,o,"Search");Wait(g);
            Require(o.state.searched,"real timed search");
            int stock=o.state.stock;Use(g,o,"Take");
            Require(o.state.stock==stock-1,"actual finite stock taken");
        }
        static void FabricProfiles()
        {
            var maps=new System.Collections.Generic.HashSet<string>();
            int refined=0;
            foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
            {
                string garment=OriginOutfitAppearance.MeshName(OriginOutfitAppearance.Base(origin));
                bool target=OriginFabricDetailAppearance.Refined(origin);
                if(target)
                {
                    refined++;
                    Require(OriginFabricDetailAppearance.Supported(garment),"actual targeted shirt/hoodie identity");
                    maps.Add(OriginFabricDetailAppearance.NormalMap(garment));
                    Require(OriginFabricDetailAppearance.SkinGloss(origin)<.20f&&OriginFabricDetailAppearance.HairGloss(origin)<.23f,"natural subdued existing skin/hair finish");
                    Require(OriginFabricDetailAppearance.NormalStrength("Skin",origin)==OriginHeadAppearance.NormalStrength("Skin",origin),"source face normal and adult soft fit preserved");
                    Require(OriginFabricDetailAppearance.NormalStrength(garment,origin)==.93f,"bounded garment detail");
                }
                else Require(OriginFabricDetailAppearance.SkinGloss(origin)==.23f&&OriginFabricDetailAppearance.HairGloss(origin)==.24f,"non-target profiles unchanged (Morgan uses separate existing finish)");
                Require(OriginOutfitAppearance.Resolve(origin,true)==OriginUpperGarment.Jacket,"real equipped coat stays authoritative");
            }
            Require(refined==3&&maps.Count==2&&!OriginFabricDetailAppearance.Supported("Cloth_jacket")&&!OriginFabricDetailAppearance.Supported("Skin"),"only two bounded existing target materials");
            Console.WriteLine("Origin fabric details: three actual identities, two target garment maps, existing skin normal/coat unchanged and bounded matte finish passed");
        }
        public static void Run()
        {
            FabricProfiles();
            var m=RunWith(SurvivorOrigin.Morgan);
            Require(m.ShowClinicTargetLabel,"original clinic label before tracking a personal target");
            Require(m.HasPersonalStory && m.TrackPersonalStory() && m.Stage==0 && m.rounds==6 && m.bag.Count(Item.Bandage)==2 && m.SkillRank(PlayerSkill.Care)==0,"original tutorial default");
            Require(!m.ChooseOrigin(SurvivorOrigin.ClinicAide),"identity cannot switch in a run");
            Require(!m.ShowClinicTargetLabel,"personal mission map ring must not be mislabelled clinic");
            float baseFatigue=m.fatigue,baseThirst=m.thirst,baseHunger=m.hunger;
            var school=m.ByKey(Parcel.School);var upper=school.above;
            var key=school.items.Find(o=>o.label==Parcel.ClassFile);
            var gate=upper.items.Find(o=>o.label=="Class 2B barricade");
            var desk=upper.items.Find(o=>o.label=="Student desk");
            Use(m,gate,"Release");Require(gate.state.locked&&m.PersonalStoryStage==0,"Morgan cannot bypass locked classroom");
            Use(m,key,"Inspect");Require(m.classKey&&m.PersonalStoryStage==1,"Morgan reads actual school key file");
            Use(m,gate,"Release");Require(!gate.state.locked&&m.PersonalStoryStage==2,"Morgan unlocks actual classroom");
            At(m,desk.X,desk.Z-.65f,upper.Level);Require(m.PersonalStoryStage==2,"mere arrival does not count search");
            if(!desk.state.open && System.Linq.Enumerable.Contains(desk.Actions(m),"Open"))Use(m,desk,"Open");
            Use(m,desk,"Search");Wait(m);Require(desk.state.searched&&m.PersonalStoryStage==3,"actual timed desk search completes Morgan's next objective");
            Finish(m);

            foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.Projectionist,SurvivorOrigin.FireResponder})
            {
                var g=RunWith(origin);
                Require(g.HasPersonalStory && g.bag.Valid() && !g.Done && !g.Kit && g.Stage==0 && g.TrackPersonalStory(),"balanced optional start "+origin);
                Require(g.Destination(out _,out _) && g.Objective==g.PersonalStoryObjective && !g.FilePersonalStory(),"tracked objective maps to existing fixture");
                Require(!Resident.Names.Contains(SurvivorBackground.Name(origin).Split(' ')[0]),"new characters don't duplicate recruits");
            }

            var mara=RunWith(SurvivorOrigin.ClinicAide);mara.TrackPersonalStory();
            Require(mara.SkillRank(PlayerSkill.Care)==1 && mara.rounds==4 && mara.bag.Count(Item.Antiseptic)==1 && mara.bag.Count(Item.Bandage)==3 && mara.fatigue>baseFatigue,"Mara supply and fatigue tradeoff");
            var mercy=mara.ByKey(Parcel.Mercy);var ward=mercy.above;var pharmacy=ward.Find(Fixture.Medicine);
            Use(mara,pharmacy,"Release");Require(mara.PersonalStoryStage==0 && pharmacy.state.locked,"locked pharmacy never skips story");
            Use(mara,mercy.Find(Fixture.Note),"Inspect");Require(mara.PersonalStoryStage==1 && mara.staffPass,"real admissions note read");
            Require(mara.Destination(out float sx,out float sz) && Expedition.Distance(sx,sz,mercy.Find(Fixture.Stairs).X,mercy.Find(Fixture.Stairs).Z)<.01f,"map routes to upstairs stairs");
            Use(mara,ward.Find(Fixture.Panel),"Switch on");Use(mara,pharmacy,"Release");Require(mara.PersonalStoryStage==2 && mara.pharmacyOpened,"real ward unlock");
            SearchTake(mara,pharmacy);Require(mara.bag.Count(Item.Kit)==1 && mara.PersonalStoryStage==3,"Mara recovers actual kit");
            Finish(mara);

            var eli=RunWith(SurvivorOrigin.RailTechnician);eli.TrackPersonalStory();
            Require(eli.SkillRank(PlayerSkill.Workshop)==1 && eli.rounds==3 && eli.bag.Count(Item.Parts)==2 && eli.bag.Count(Item.Wood)==1 && eli.thirst>baseThirst,"Eli supplies and thirst tradeoff");
            var yard=eli.ByKey(RailYard.Id);var cache=yard.items.Find(o=>o.id==RailYard.Cache);
            Use(eli,eli.RailSignal,"Test freight signal");Require(eli.PersonalStoryStage==0 && !eli.SignalReady,"signal gated by manifest");
            Use(eli,yard.Find(Fixture.Note),"Inspect");Require(eli.PersonalStoryStage==1 && eli.freightManifestRead,"manifest copied");
            Use(eli,yard.Find(Fixture.Panel),"Switch on");Use(eli,eli.RailSignal,"Test freight signal");
            Require(eli.PersonalStoryStage==2 && eli.SignalLive && eli.bag.Count(Item.Parts)==1,"powered signal spends real scrap");
            Use(eli,cache,"Release");SearchTake(eli,cache);Require(eli.PersonalStoryStage==3 && eli.bag.Count(Item.Fuel)==1,"actual finite freight fuel recovered");
            Finish(eli);

            var noa=RunWith(SurvivorOrigin.ForestSurveyor);noa.TrackPersonalStory();
            Require(noa.SkillRank(PlayerSkill.Trailcraft)==1 && noa.rounds==2 && noa.Primary==Item.Spear && noa.bag.Count(Item.Water)==2 && noa.hunger>baseHunger,"Noa gear and hunger tradeoff");
            var ranger=noa.ByKey(Reedwater.Cabin);Use(noa,ranger.Find(Fixture.Note),"Inspect");Require(noa.PersonalStoryStage==1,"ranger notebook copied");
            At(noa,Reedwater.PierStart+.72f,Reedwater.Z);noa.Progress();
            Require(noa.PersonalStoryStage==2,"boardwalk survey on foot");
            var node=ForestGoods.All[0];bool reached=false;
            for(int n=0;n<12;n++)
            {
                float angle=n*.523599f;At(noa,node.x+.65f*(float)Math.Cos(angle),node.z+.65f*(float)Math.Sin(angle));
                if(!noa.obstacles.Exists(b=>b.Overlaps(noa.X,noa.Z)) && noa.Clear(noa.X,noa.Z,node.x,node.z) && noa.inside==null&&!noa.ShoreWading&&noa.ForestPrompt.Length>0){reached=true;break;}
            }
            Require(reached,"reachable herb patch");
            noa.Step(0,0,false,false,true,.016f);Require(noa.ForestBusy,"actual timed gathering");
            noa.Step(1,0,false,false,false,.05f);Require(noa.PersonalStoryStage==2 && noa.bag.Count(Item.Herbs)==0,"cancelled gathering cannot advance");
            At(noa,noa.X,noa.Z);noa.Step(0,0,false,false,true,.016f);Wait(noa);
            Require(noa.PersonalStoryStage==3 && noa.bag.Count(Item.Herbs)==2 && !noa.ForestNodeReady(0),"Noa gathers real herbs");
            Finish(noa);
            var inez=RunWith(SurvivorOrigin.Projectionist);inez.TrackPersonalStory();
            Require(inez.SkillRank(PlayerSkill.Workshop)==1&&inez.rounds==4&&inez.bag.Count(Item.Cell)==2&&inez.bag.Count(Item.Cloth)==1&&inez.fatigue>baseFatigue,"Inez actual kit and tradeoff");
            var cinema=inez.ByKey(Parcel.Cinema);var booth=cinema.above;
            var shutter=cinema.items.Find(o=>o.label==Parcel.ScreenGate);
            var control=booth.items.Find(o=>o.label==Parcel.CinemaControl);
            var stageCase=cinema.items.Find(o=>o.label=="Stage supplies");
            Use(inez,control,"Inspect");Require(!inez.cinemaProjection&&inez.PersonalStoryStage==0,"unpowered projection cannot skip stage");
            Use(inez,cinema.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");
            Require(inez.cinemaLedger&&inez.PersonalStoryStage==1,"authorized cinema ledger advances optional story");
            Require(inez.Destination(out float cx,out float cz)&&Expedition.Distance(cx,cz,cinema.Find(Fixture.Stairs).X,cinema.Find(Fixture.Stairs).Z)<.01f,"cinema map routes to projection booth stairs");
            Use(inez,shutter,"Release");Require(shutter.state.locked&&inez.PersonalStoryStage==1,"shutter remains locked until projector is live");
            Use(inez,booth.Find(Fixture.Panel),"Switch on");Use(inez,control,"Inspect");
            Require(inez.cinemaProjection&&inez.PersonalStoryStage==2,"actual powered projection");
            Use(inez,shutter,"Release");Require(!shutter.state.locked&&inez.PersonalStoryStage==2,"release alone cannot count recovery");
            SearchTake(inez,stageCase);Require(inez.PersonalStoryStage==3&&inez.bag.Count(Item.Torch)==1,"finite stage torch recovered");
            Finish(inez);Require(inez.Stage==0,"cinema never replaces county tutorial");

            var calder=RunWith(SurvivorOrigin.FireResponder);calder.TrackPersonalStory();
            Require(calder.SkillRank(PlayerSkill.Care)==1&&calder.rounds==3&&calder.bag.Count(Item.Bandage)==3&&calder.bag.Count(Item.Water)==2&&calder.hunger>baseHunger,"Calder actual kit and tradeoff");
            var station=calder.ByKey(Parcel.FireStation);var tower=station.above;
            var manifold=station.items.Find(o=>o.label==Parcel.WaterManifold);
            var dormitory=tower.items.Find(o=>o.label==Parcel.Dormitory);
            var tools=tower.items.Find(o=>o.label=="Rescue tools");
            Use(calder,manifold,"Charge water main");Require(!calder.fireWaterOnline&&calder.PersonalStoryStage==0,"unpowered manifold cannot skip stage");
            Use(calder,station.Find(Fixture.Note),"Inspect");Require(calder.fireCrewCall&&calder.PersonalStoryStage==1,"actual dispatch read");
            Use(calder,dormitory,"Release");Require(dormitory.state.locked&&calder.PersonalStoryStage==1,"tower stays locked before water");
            Use(calder,station.Find(Fixture.Panel),"Switch on");Use(calder,manifold,"Charge water main");
            Require(calder.fireWaterOnline&&calder.PersonalStoryStage==2,"actual charge water main");
            Require(calder.Destination(out cx,out cz)&&Expedition.Distance(cx,cz,station.Find(Fixture.Stairs).X,station.Find(Fixture.Stairs).Z)<.01f,"fire map routes to tower");
            Use(calder,dormitory,"Release");Require(!dormitory.state.locked&&calder.PersonalStoryStage==2,"dormitory release alone cannot count recovery");
            SearchTake(calder,tools);Require(calder.PersonalStoryStage==3&&calder.bag.Count(Item.Hammer)==1,"finite rescue hammer recovered");
            Finish(calder);Require(calder.Stage==0,"fire rescue never replaces county tutorial");
            // A player may restore the station before reading its dispatch. The
            // actual previous Take must remain valid; an empty fixture alone is not proof.
            var early=RunWith(SurvivorOrigin.FireResponder);early.TrackPersonalStory();
            station=early.ByKey(Parcel.FireStation);tower=station.above;
            Use(early,station.Find(Fixture.Panel),"Switch on");
            Use(early,station.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
            Use(early,tower.items.Find(o=>o.label==Parcel.Dormitory),"Release");
            SearchTake(early,tower.items.Find(o=>o.label=="Rescue tools"));
            Require(early.PersonalStoryStage==0&&early.personalSiteLootRecovered,"early finite Take recorded but note still required");
            Use(early,station.Find(Fixture.Note),"Inspect");early.Progress();early.Progress();
            Require(early.PersonalStoryStage==3,"earlier real recovery remains valid without duplicate loot");
            Finish(early);
            Console.WriteLine("Character stories: six distinct starts and six real location-action chains passed");
        }
    }
}
