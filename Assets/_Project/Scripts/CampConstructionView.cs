using UnityEngine;
using UnityEngine.Rendering;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        // Sites already occupy their full intended footprint throughout works,
        // including destroyed installations. Never imply new walkable gaps or
        // show separately lootable piles. All parts remain inside existing bay.
        void ConstructionModel(Transform root,Installation site,CampBuildLook look)
        {
            int count=0;int cap=CampConstructionAppearance.Cap(economy);
            root.name="Camp build / "+site.Plan.name+" / "+look;
            const int dark=0x665443,board=0x887052,metal=0x62665b,cloth=0x918568;
            void Part(string label,float x,float y,float z,float w,float h,float d,int color,float roll=0,float pitch=0)
            {
                if(count>=cap)return;
                var go=VisualMesh("Cube");go.name="Committed structure / "+label;
                var t=go.transform;t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);
                t.localRotation=Quaternion.Euler(pitch,0,roll);t.localScale=new Vector3(w,h,d);
                var r=go.GetComponent<Renderer>();r.sharedMaterial=DecayFinish(color);r.shadowCastingMode=ShadowCastingMode.Off;count++;
            }
            if(look==CampBuildLook.Wreck)
            {
                // Low ruined structure, still occupies the original reserved
                // bay. No usable tool or salvaged resource graphics.
                Part("Collapsed base",0,.08f,0,1.40f,.15f,.81f,dark,2);
                Part("Slumped support",-.43f,.15f,.10f,.22f,.23f,.73f,board,-14,12);
                Part("Bent panel",.22f,.18f,-.13f,.80f,.16f,.37f,metal,14,-8);
                Part("Broken beam",.02f,.24f,.08f,1.28f,.08f,.12f,dark,-6);
                if(site.kind==Facility.Fence)Part("Fallen fence lap",.09f,.13f,-.32f,1.30f,.12f,.22f,board,3);
                return;
            }
            if(site.kind==Facility.Collector)
            {
                Part("Collector support boards",0,.08f,0,.95f,.12f,.83f,board);
                if(look==CampBuildLook.MaterialsSet)
                    Part("Unfitted catchment sheet",0,.17f,0,.70f,.09f,.69f,metal,7);
                else
                {
                    YardProp(root,"Barrel_01",0,.05f,0,.82f,.82f,1);
                    if(look==CampBuildLook.FinalFit)CollectorFunnel(root,0,1.05f,0,8);
                }
                return;
            }
            bool fence=site.kind==Facility.Fence,mechanical=site.kind==Facility.Generator;
            if(fence)
            {
                float height=look==CampBuildLook.MaterialsSet?.35f:look==CampBuildLook.Framework?.87f:1.20f;
                Part("Anchored sill",0,.09f,0,1.46f,.18f,.48f,dark);
                Part("Left post",-.64f,height*.5f,0,.13f,height,.17f,board);
                Part("Right post",.64f,height*.5f,0,.13f,height,.17f,board);
                // Closed low framework across the entire width reflects the
                // reserved footprint, not a misleading passable fence opening.
                Part("Lower structure",0,height*.30f,0,1.34f,.16f,.15f,dark);
                if(look!=CampBuildLook.MaterialsSet)
                {
                    Part("Upper rail",0,height*.79f,0,1.34f,.115f,.14f,board);
                    Part("Cross bracing",0,height*.52f,-.065f,1.18f,.09f,.07f,board,look==CampBuildLook.Framework?20:12);
                    if(look==CampBuildLook.FinalFit)Part("New panel",0,height*.53f,.012f,.98f,.65f,.15f,board);
                }
                return;
            }
            Part("Secured foundation",0,.07f,0,1.38f,.14f,.90f,dark);
            if(look==CampBuildLook.MaterialsSet)
            {
                Part("Bound rough frame",0,.18f,0,1.24f,.10f,.76f,board);
                Part("Temporary crossband",-.36f,.24f,0,.09f,.028f,.78f,cloth);
                Part("Temporary crossband",.36f,.24f,0,.09f,.028f,.78f,cloth);
                return;
            }
            float h=look==CampBuildLook.Framework?.46f:.68f;
            Part("Left framework",-.52f,h*.5f,0,.17f,h,.82f,mechanical?metal:board);
            Part("Right framework",.52f,h*.5f,0,.17f,h,.82f,mechanical?metal:board);
            Part("Temporary upper crossbar",0,h,0,1.15f,.09f,.13f,mechanical?metal:dark);
            if(look==CampBuildLook.FinalFit)
            {
                Part(mechanical?"Fitted but disconnected housing":"Fastened unfinished top",0,h+.045f,0,1.20f,.10f,.83f,mechanical?metal:board);
                Part("Lower structural rail",0,.20f,-.29f,1.15f,.08f,.07f,dark);
            }
            else Part("Open rear crossbrace",0,h*.48f,.32f,1.1f,.08f,.07f,dark,17);
        }
        void AddFenceBraces(Transform root,Installation site)
        {
            // Two fixed wood diagonals stay inside the same reserved bay and
            // align to the existing real fence panel (depth .22 m).
            for(int i=-1;i<=1;i+=2)
            {
                var beam=YardProp(root,"Plank",0,.64f,-.16f,1.30f,.10f,.11f);
                beam.localRotation=Quaternion.Euler(0,0,i*36);
                WeatherFence(beam,CampConstructionAppearance.Look(site));
                beam.name="Installed palisade cross-brace";
            }
        }
        void WeatherFence(Transform model,CampBuildLook look)
        {
            if(look!=CampBuildLook.Worn&&look!=CampBuildLook.Battered)return;
            float shade=CampConstructionAppearance.FenceShade(look);
            var block=new MaterialPropertyBlock();
            foreach(var r in model.GetComponentsInChildren<Renderer>())
            {
                var mats=r.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    var mat=mats[i];if(!mat)continue;
                    Color dry=mat.GetColor("_BaseColor");
                    block.SetColor("_BaseColor",new Color(dry.r*shade,dry.g*shade,dry.b*shade,dry.a));
                    block.SetFloat("_Smoothness",.04f);r.SetPropertyBlock(block,i);block.Clear();
                }
            }
            model.name=look==CampBuildLook.Battered?"Palisade / battered wood and metal":"Palisade / weathered damage";
        }
    }
}
