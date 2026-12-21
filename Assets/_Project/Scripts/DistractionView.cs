using UnityEngine;
using UnityEngine.InputSystem;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform scrapModel;
        Light chargeLight;LineRenderer chargeRing;
        void AimCharge(Mouse mouse)
        {
            float x=game.X+5*game.FaceX,z=game.Z+5*game.FaceZ;
            if(mouse!=null)
            {
                var ray=view.ScreenPointToRay(mouse.position.ReadValue());
                if(Mathf.Abs(ray.direction.y)>.001f){var target=ray.GetPoint((FloorHeight+.03f-ray.origin.y)/ray.direction.y);x=target.x;z=target.z;}
            }
            if(game.TossSignalCharge(x,z)){aiming=false;var face=new Vector2(x-game.X,z-game.Z).normalized;game.FaceX=face.x;game.FaceZ=face.y;}
        }
        void DrawSignalCharge()
        {
            bool show=game.chargeFlash>0 && game.chargeFloor==game.level;
            if(!show){if(chargeLight)chargeLight.intensity=0;if(chargeRing)chargeRing.enabled=false;return;}
            if(!chargeLight)chargeLight=Bulb("Signal pulse",Vector3.zero,Tint(0x82d9ec),6.5f,0);
            if(!chargeRing)
            {
                chargeRing=new GameObject("Signal pulse ring").AddComponent<LineRenderer>();
                chargeRing.positionCount=48;chargeRing.loop=true;chargeRing.useWorldSpace=true;chargeRing.widthMultiplier=.045f;chargeRing.sharedMaterial=surface;
                var color=new MaterialPropertyBlock();color.SetColor("_BaseColor",Tint(0x82d9ec));chargeRing.SetPropertyBlock(color);
            }
            var center=Footing(game.chargeX,game.chargeZ)+Vector3.up*.08f;
            float progress=1-game.chargeFlash/.85f,span=Mathf.Lerp(.18f,Expedition.ChargePulseRadius,progress);
            chargeLight.transform.position=center+Vector3.up*.4f;chargeLight.intensity=5f*game.chargeFlash*prefs.flash;
            chargeRing.enabled=true;chargeRing.widthMultiplier=.085f*game.chargeFlash;
            for(int i=0;i<chargeRing.positionCount;i++){float angle=i*(Mathf.PI*2/chargeRing.positionCount);chargeRing.SetPosition(i,center+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*span);}
        }
        void AimScrap(Mouse mouse)
        {
            float x=game.X+6*game.FaceX,z=game.Z+6*game.FaceZ;
            if(mouse!=null)
            {
                var ray=view.ScreenPointToRay(mouse.position.ReadValue());
                if(Mathf.Abs(ray.direction.y)>.001f)
                {
                    var target=ray.GetPoint((FloorHeight+.03f-ray.origin.y)/ray.direction.y);
                    x=target.x;z=target.z;
                }
            }
            if(game.TossScrap(x,z)){aiming=false;var face=new Vector2(x-game.X,z-game.Z).normalized;game.FaceX=face.x;game.FaceZ=face.y;}
        }

        void DrawThrownScrap()
        {
            bool show=game.scrapFlight>0 && game.scrapFloor==game.level;
            if(!show)
            {
                if(scrapModel)scrapModel.gameObject.SetActive(false);
                return;
            }
            if(!scrapModel)scrapModel=Put("Scrap",game.scrapFromX,game.scrapFromZ,0,0,.57f);
            scrapModel.gameObject.SetActive(true);
            float t=Mathf.Clamp01(1-game.scrapFlight/Expedition.ScrapFlight);
            var start=Footing(game.scrapFromX,game.scrapFromZ)+Vector3.up*.98f;
            var end=Footing(game.scrapToX,game.scrapToZ)+Vector3.up*.084f;
            scrapModel.SetPositionAndRotation(Vector3.Lerp(start,end,t)+Vector3.up*(1.04f*Mathf.Sin(t*Mathf.PI)),
                Quaternion.Euler(34+t*522,125+t*411,20+t*331));
        }
    }
}

