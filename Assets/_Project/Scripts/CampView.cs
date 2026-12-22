using UnityEngine;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly ResidentView[] neighbors=new ResidentView[Resident.Names.Length];
        readonly Transform[] suppliesView=new Transform[Expedition.caches.Length];
        readonly Transform[] yard=new Transform[90];
        readonly int[] yardShape=new int[90];
        Transform standpipe,ghost;
        int previewKey=-1;
        bool planning;
        Settlement drawnCamp;
        Transform YardProp(Transform parent,string model,float x,float y,float z,float width,float depth,float height,float yaw=0)
        {
            var t=art.Place(model,Vector3.zero,yaw);
            var renderers=t.GetComponentsInChildren<Renderer>();
            var bounds=renderers[0].bounds;
            foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            var factor=new Vector3(width/Mathf.Max(.001f,bounds.size.x),height/Mathf.Max(.001f,bounds.size.y),depth/Mathf.Max(.001f,bounds.size.z));
            var holder=new GameObject(model+" group").transform;
            holder.SetParent(parent,false);holder.localPosition=new Vector3(x,y,z);holder.localScale=factor;
            t.position=-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);t.SetParent(holder,false);
            return holder;
        }
        Transform FacilityModel(Installation site,bool preview,Settlement owner)
            =>FacilityModelWithCollector(site,preview,owner,out _);
        Transform FacilityModelWithCollector(Installation site,bool preview,Settlement owner,out CollectorRig collector)
        {
            collector=null;
            var root=new GameObject("Bay "+(site.bay+1)+" "+site.Plan.name).transform;
            root.position=new Vector3(site.X,-.095f,site.Z);
            root.rotation=Quaternion.Euler(0,site.turn*90,0);
            if(!preview&&CampConstructionAppearance.Construction(CampConstructionAppearance.Look(site)))
            {
                ConstructionModel(root,site,CampConstructionAppearance.Look(site));return root;
            }
            if(!site.Ready && !preview)
            {
                YardProp(root,"wooden_crate_01",-.36f,0,0,.58f,.6f,.53f);
                for(int i=0;i<4;i++)YardProp(root,"Plank",.3f,.06f*i,0,.68f,.78f,.06f);
                YardProp(root,"Hammer",-.32f,.54f,0,.39f,.2f,.1f);
                return root;
            }
            if(site.kind==Facility.Garden)
            {
                YardProp(root,"Land",0,0,0,1.54f,1.05f,.1f);
                foreach(int side in new[]{1,-1}){
                    YardProp(root,"Plank",0,0,.53f*side,1.6f,.08f,.2f);
                    YardProp(root,"Plank",.77f*side,0,0,.08f,1,.2f);}
                GardenDetail(root,site);
                if(site.Mulched&&!preview)
                {
                    for(int i=0;i<(economy?2:4);i++)
                    {
                        var piece=YardProp(root,"fern_02",(i%2==0?-.39f:.39f),.185f,i<2?-.40f:.40f,.57f,.20f,.025f,i*31);
                        piece.name="Actual garden mulch";
                        foreach(var rend in piece.GetComponentsInChildren<MeshRenderer>(true))
                        {
                            var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Tint(0x9a8157));rend.SetPropertyBlock(block);
                            rend.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                        }
                    }
                }
            }
            else if(site.kind==Facility.Collector)
            {
                collector=BuildCollector(root,site,!preview);
                UpdateCollector(collector,owner,true);
            }
            else if(site.kind==Facility.Filter)
            {
                YardProp(root,"Barrel_01",0,0,0,.82f,.82f,1);
                YardProp(root,"Basin",0,1,0,.74f,.63f,.21f);
            }
            else
            {
                string model=site.kind switch {Facility.Hearth=>"Range",Facility.Store=>"old_military_crate",Facility.Bunk=>"vintage_day_bed",
                    Facility.Fence=>"Fence",Facility.Workshop=>"Bench",Facility.Infirmary=>"wooden_table_02",Facility.Well=>"Basin",
                    Facility.Generator=>"portable_generator",Facility.Pump=>"Pump",_=>"painted_wooden_nightstand"};
                var built=YardProp(root,model,0,0,0,1.54f,site.kind==Facility.Fence?.22f:1,site.kind==Facility.Fence?1.36f:.85f);
                if(!preview&&site.kind==Facility.Fence)
                {
                    WeatherFence(built,CampConstructionAppearance.Look(site));
                    if(site.braced)AddFenceBraces(root,site);
                }
                if(site.kind==Facility.Infirmary)
                {
                    YardProp(root,"medical_box",0,.86f,0,.52f,.35f,.28f);
                    if(!preview&&site==game.MercyClinicStation)
                    {
                        root.name="Restored Mercy medical workbench";
                        YardProp(root,"Basin",-.51f,.86f,-.05f,.32f,.31f,.14f);
                        YardProp(root,"Water",.53f,.86f,-.17f,.12f,.12f,.24f);
                        if(game.mercyClinicPending)YardProp(root,"Herbs",.52f,.86f,.17f,.28f,.19f,.12f);
                        if(owner.stores.Count(Item.Bandage)>0)YardProp(root,"Bandage",-.38f,.86f,.3f,.29f,.15f,.07f);
                        if(owner.stores.Count(Item.Antiseptic)>0)YardProp(root,"Salve",.47f,.86f,.25f,.15f,.15f,.12f);
                    }
                }
                if(site.kind==Facility.Beacon)YardProp(root,"vintage_radio_transceiver",0,.86f,0,.6f,.45f,.48f);
                if(site.kind==Facility.Workshop)YardProp(root,"Hammer",0,.86f,0,.53f,.17f,.14f);
            }
            if(site.rank>1)YardProp(root,"Boards",0,.12f,-.55f,1.42f,.06f,.12f*site.rank);
            return root;
        }
        void DrawCommunity(float dt)
        {
            var c=game.camp;
            if(drawnCamp!=c)
            {
                drawnCamp=c;previewKey=-1;
                foreach(var actor in neighbors)actor?.Reset();
                for(int i=0;i<yard.Length;i++){ReleaseGeneratorService(yardGeneratorDetails[i]);yardGeneratorDetails[i]=null;yardCollectors[i]=null;if(yard[i])Destroy(yard[i].gameObject);yard[i]=null;}
            }
            bool local=game.level==0 && game.Range(0,0)<31 && (inRun || smoke);
            if(local && !standpipe)
            {
                standpipe=new GameObject("South standpipe").transform;standpipe.position=new Vector3(0,-.1f,-6);
                YardProp(standpipe,"Pump",0,0,0,.67f,.57f,1.2f);
                YardProp(standpipe,"plastic_bottle_gallon",.49f,0,.29f,.22f,.23f,.36f);
            }
            if(standpipe)standpipe.gameObject.SetActive(local);
            for(int i=0;i<suppliesView.Length;i++)
            {
                var cache=Expedition.caches[i];
                bool show=local && (c.salvage&(1<<i))==0 && game.Range(cache.x,cache.z)<16;
                if(show && !suppliesView[i])suppliesView[i]=Put("old_military_crate",cache.x,cache.z,-.08f,i*41,.72f);
                if(suppliesView[i])suppliesView[i].gameObject.SetActive(show);
            }
            DrawSites(c,0);
            for(int index=0;index<game.outposts.Count;index++)DrawSites(game.outposts[index],18*(index+1));
            void DrawSites(Settlement owner,int offset)
            {
              bool nearby=game.level==0 && game.Range(owner.X,owner.Z)<38;
              for(int i=offset;i<offset+18;i++)
              {
                var s=owner.At(i-offset);
                if(s==null){ReleaseGeneratorService(yardGeneratorDetails[i]);yardGeneratorDetails[i]=null;yardCollectors[i]=null;if(yard[i]){Destroy(yard[i].gameObject);yard[i]=null;}continue;}
                int key=(int)s.kind*10000+s.rank*1000+(s.Ready?100:0)+(s.kind==Facility.Collector?0:s.Stage*10+s.crop);
                key+=CampConstructionAppearance.VisualKey(s,economy);
                if(s.kind==Facility.Garden)key=900000000+s.rank*100000+(s.Ready?40000:0)+GardenAppearance.Key(s,economy);
                if(s==game.MercyClinicStation)key+=1000000+(game.mercyClinicPending?1000000:0)+(owner.stores.Count(Item.Bandage)>0?2000000:0)+(owner.stores.Count(Item.Antiseptic)>0?4000000:0);
                if(nearby && (!yard[i] || yardShape[i]!=key))
                {
                    ReleaseGeneratorService(yardGeneratorDetails[i]);yardGeneratorDetails[i]=null;yardCollectors[i]=null;
                    if(yard[i]){yard[i].gameObject.SetActive(false);Destroy(yard[i].gameObject);}
                    yard[i]=FacilityModelWithCollector(s,false,owner,out yardCollectors[i]);yardShape[i]=key;
                    if(s.kind==Facility.Generator&&s.Ready)
                        yardGeneratorDetails[i]=BuildGeneratorService(yard[i],yard[i].Find("portable_generator group"),owner.id*31+s.bay);
                }
                if(yard[i])yard[i].gameObject.SetActive(nearby);
                UpdateGeneratorService(yardGeneratorDetails[i],GeneratorServiceAppearance.CampLook(s,owner),nearby);
                UpdateCollector(yardCollectors[i],owner,nearby);
              }
            }
            for(int i=0;i<c.people.Count;i++)
            {
                var p=c.people[i];
                if(!inRun || p.ride.Seated || game.Range(p.x,p.z)>19 || !(game.SeeStairAgent(p.stair) || !p.stair.InFlight && p.level==game.level && game.VisibleAt(p.x,p.z)))
                {neighbors[i]?.Hide();continue;}
                var actor=neighbors[i]??=new ResidentView(art,0,i==HikerRescue.Index?11:i+1);
                bool work=p.task>0 && !p.team && p.swing<=0;
                var feet=p.stair.InFlight?new Vector3(p.x,game.AgentStairHeight(p.stair)+.054f,p.z):Footing(p.x,p.z);
                feet.y+=game.RideLift(p);
                var heading=p.stair.Active?game.StairAgentHeading(p.stair,p.x,p.z):(p.faceX,p.faceZ);
                actor.Tick(feet,dt,game.QuietCompanion(p)||p.ride.stage is RideStage.Entering or RideStage.Exiting || p.id==HikerRescue.Index&&!p.aided&&!p.joined&&p.hp>0||game.FieldRestSafe(p)&&p.fatigue>=20||work && (p.job==Duty.Farmer || p.job==Duty.Scavenger),p.hp<=0,p.hurt,work?1-Mathf.Repeat(p.task*.81f,1):p.swing/.42f,p.pistol && !work,work,
                    new Vector3(heading.Item1,0,heading.Item2),0,game,p.reload,ZoneHit.Torso,p);
                actor.UpdateNeighborGrime(p.clothingGrime);
                if(!faces[i] && crewPhotoRequests[i]!=crewPhotoGeneration && p.seen && p.hp>0)StartCoroutine(FacePhoto(i,actor));
            }
        }
        void PlanCamera()
        {
            planning=mode==ScreenMode.Camp && section==1 && game.AtCamp && game.Current.claimed;
            if(!planning)
            {
                if(ghost){Destroy(ghost.gameObject);ghost=null;}
                view.transform.rotation=Quaternion.Euler(38,-45,0);Present();return;
            }
            DrawCommunity(0);
            var s=game.Current.At(bay)??Proposed;
            int key=bay*1000+(int)s.kind*10+s.turn;
            if(ghost && (previewKey!=key || game.Current.At(bay)!=null)){Destroy(ghost.gameObject);ghost=null;}
            if(!ghost && game.Current.At(bay)==null){ghost=FacilityModel(s,true,game.Current);previewKey=key;}
            if(ghost)ghost.position=new Vector3(s.X,-.095f,s.Z);
            view.transform.rotation=Quaternion.Euler(66,0,0);
            view.orthographicSize=ghost?7.6f:4.5f;
            float offset=266*scale*2*view.orthographicSize/Screen.height;
            view.transform.position=new Vector3((ghost?focusX:s.X)+offset,.2f,ghost?focusZ:s.Z)-view.transform.forward*32;
        }
    }
}
