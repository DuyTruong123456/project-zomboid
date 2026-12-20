using UnityEngine;
using UnityEngine.InputSystem;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform scrapModel;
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

