using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        [System.Serializable] sealed class Preferences
        {
            public bool smooth=true,leftHand,contrast,compact,quietCamera,help=true,vi,spatial=true,vsync,infectedCaptions;
            public float fieldZoom=5.65f,stick=90,stickX=138,stickY=638,dead=.13f,gain=1,buttons=1,alpha=.9f,offsetX,offsetY,master=.52f,effects=1,ambient=1,brightness=.22f,flash=1,type=1,ui=1,aimGain=1;
            public int shortcut,quality=1,gore=1;
        }
        Preferences prefs=new();
        static readonly Key[] shortcuts={Key.X,Key.T,Key.G,Key.Z};
        const float Hold=.27f;
        int wheelFinger=-1,aimFinger=-1,wheelIndex=-1;
        Mouse smokeMouse; // Isolated standalone-test device; null in ordinary play.
        Keyboard smokeKeyboard;
        readonly List<int> weapons=new(7);
        float heldSince;
        bool holding,wheel,aiming;
        Vector2 wheelOrigin,aimOrigin;
        Vector3 AimDirection=>new Vector3(game.FaceX,0,game.FaceZ);
        float topInset;
        Vector2 ScreenPoint(Vector2 pixel)=>new Vector2((pixel.x-inset)/scale,(Screen.height-pixel.y-topInset)/scale);
        void Measure()
        {
            Rect safe=Application.isMobilePlatform?Screen.safeArea:new Rect(0,0,Screen.width,Screen.height);
            scale=Mathf.Max(.01f,Mathf.Min(safe.height/800f,safe.width/1100f)*(float.IsNaN(prefs.ui)?1:Mathf.Clamp(prefs.ui,.85f,1)));
            w=safe.width/scale;inset=safe.xMin;topInset=Screen.height-safe.yMax+(safe.height-800*scale)*.5f;
            controls.Center=new Vector2(prefs.leftHand?w-prefs.stickX:prefs.stickX,prefs.stickY);
            controls.Radius=prefs.stick;
        }
        enum Pad {Attack,Aim,Swap,Push,Use,Reload,Lamp,Sprint,Crouch,Board}
        Rect Zone(Pad id)
        {
            float size=prefs.buttons;
            (float x,float y,float d)=id switch {
                Pad.Attack=>(134,648,136),Pad.Aim=>(288,674,104),Pad.Swap=>(288,533,112),
                Pad.Push=>(115,501,96),Pad.Use=>(111,381,108),Pad.Reload=>(422,676,92),
                Pad.Lamp=>(421,539,92),Pad.Sprint=>(-85,428,86),Pad.Crouch=>(-201,428,86),_=>(-320,428,90)};
            float cx=x<0?-x:w-x-prefs.offsetX;
            if(x>0)y-=prefs.offsetY;
            if(prefs.leftHand)cx=w-cx;
            d*=size;return new Rect(cx-d*.5f,y-d*.5f,d,d);
        }
        bool Available(Pad id)=>id switch {
            Pad.Aim or Pad.Reload=>game.FirearmDrawn,Pad.Use=>focus!=null || game.Prompt.Length>0 || game.TalkNear()!=null,
            Pad.Board=>game.AtDoor,_=>true};
        void ResetInput()
        {
            holding=aiming=wheel=false;aimFinger=wheelFinger=controls.stickId=-1;
            useNext=false;drag=-1;dropConfirm=-1;
        }
        bool Switch(int key,int index=-1)
        {
            if(swingPending || attackTime>0 || game.weaponDelay>0 || game.HandsBusy)return false;
            if(!game.Draw(key,index))return false;
            aiming=false;gunTime=reloadTime=0;aimFinger=-1;return true;
        }
        void StartWheel(Vector2 point,int finger)
        {
            holding=true;wheel=false;heldSince=Time.unscaledTime;wheelIndex=-1;wheelOrigin=point;wheelFinger=finger;game.Choices(weapons);
        }
        void UpdateWheel(Vector2 point,bool finish)
        {
            if(!holding)return;
            wheel=Time.unscaledTime-heldSince>=Hold;
            var d=point-wheelOrigin;
            float part=Mathf.PI*2/weapons.Count;
            wheelIndex=d.magnitude<33?-1:(Mathf.RoundToInt(Mathf.Atan2(d.x,-d.y)/part)+weapons.Count)%weapons.Count;
            if(!finish)return;
            if(!wheel)Switch(game.QuickWeapon);else if(wheelIndex>=0)Switch(weapons[wheelIndex]);
            holding=wheel=false;wheelFinger=-1;
        }
        void SetAim(Vector2 v)
        {
            if(v.magnitude*prefs.aimGain<10)return;
            var dir=new Vector2(v.x+v.y,v.x-v.y).normalized;
            game.FaceX=dir.x;game.FaceZ=dir.y;
        }
        void ReadTouch()
        {
            var screen=Touchscreen.current;if(screen==null)return;
            foreach(var finger in screen.touches)
            {
                if(!finger.press.isPressed && !finger.press.wasReleasedThisFrame)continue;
                var point=ScreenPoint(finger.position.ReadValue());
                int id=finger.touchId.ReadValue();
                bool end=finger.press.wasReleasedThisFrame;
                if(finger.press.wasPressedThisFrame && !holding && !context)
                {
                    if((point-controls.Center).magnitude<controls.Radius*1.23f && controls.stickId<0)
                        controls.stickId=id;
                    else if(!context && game.searching==null && point.y>239)
                    {
                        for(Pad pad=Pad.Attack;pad<=Pad.Board;pad++)
                        {
                            if(!Available(pad))continue;
                            var zone=Zone(pad);
                            if(Vector2.Distance(zone.center,point)>zone.width*.5f)continue;
                            switch(pad)
                            {
                                case Pad.Attack:Strike(game.FirearmDrawn);break;
                                case Pad.Aim:aimOrigin=point;aimFinger=id;aiming=true;break;
                                case Pad.Swap:StartWheel(point,id);break;
                                case Pad.Push:game.Push();break;
                                case Pad.Use:useNext=true;break;
                                case Pad.Lamp:ToggleLight();break;
                                case Pad.Sprint:touchSprint=!touchSprint;touchCrouch=false;break;
                                case Pad.Crouch:touchCrouch=!touchCrouch;touchSprint=false;break;
                                case Pad.Board:game.Barricade();break;
                                case Pad.Reload:ReloadWeapon();break;
                            }
                            break;
                        }
                    }
                }
                if(id==controls.stickId){if(end)controls.stickId=-1;else controls.Steer(point,prefs.dead,prefs.gain);}
                if(id==aimFinger){SetAim(point-aimOrigin);if(end){aimFinger=-1;aiming=false;}}
                if(id==wheelFinger){if(finger.phase.ReadValue()==UnityEngine.InputSystem.TouchPhase.Canceled)ResetInput();else UpdateWheel(point,end);}
            }
        }
        void ToggleLight(){if(game.battery<=0)game.Tell("Flashlight battery empty");else {game.flashlight=!game.flashlight;if(!game.flashlight)game.CancelInezWalk();}}
        void CombatInput(Keyboard k)
        {
            if(Application.isMobilePlatform){ReadTouch();return;}
            var mouse=smokeMouse??Mouse.current;
            var point=mouse!=null?ScreenPoint(mouse.position.ReadValue()):Vector2.zero;
            if(k!=null && !context)
            {
                var key=k[shortcuts[prefs.shortcut]];
                if(key.wasPressedThisFrame)StartWheel(new Vector2(w/2,400),0);
                if(holding)UpdateWheel(point,!key.isPressed);
                if(holding || key.wasReleasedThisFrame)return;
                if(k.digit1Key.wasPressedThisFrame)Switch(game.gear[5]);
                if(k.digit2Key.wasPressedThisFrame)Switch(Expedition.Sidearm);
                if(k.digit3Key.wasPressedThisFrame)Switch(0);
                if(k.digit4Key.wasPressedThisFrame)Switch(Expedition.FieldRifle);
                if(k.digit5Key.wasPressedThisFrame)game.Consume(Item.Food);
                if(k.digit6Key.wasPressedThisFrame)game.Consume(Item.Water);
                if(k.digit7Key.wasPressedThisFrame)game.Consume(Item.Bandage);
                if(k.digit8Key.wasPressedThisFrame)game.Consume(Item.Kit);
                if(k.rKey.wasPressedThisFrame)ReloadWeapon();
                if(k.vKey.wasPressedThisFrame)game.Push();
                if(k.yKey.wasPressedThisFrame && !swingPending && attackTime<=0)AimScrap(mouse);
                if(k.uKey.wasPressedThisFrame && !swingPending && attackTime<=0)AimCharge(mouse);
                if(k.fKey.wasPressedThisFrame)ToggleLight();
                if(k.bKey.wasPressedThisFrame)game.Barricade();
                if(k.f5Key.wasPressedThisFrame){Save();game.Tell(status);}
                if(k.spaceKey.wasPressedThisFrame)Strike(game.FirearmDrawn);
                if(k.equalsKey.wasPressedThisFrame)zoom=Mathf.Max(2.35f,zoom-.5f);
                if(k.minusKey.wasPressedThisFrame)zoom=Mathf.Min(11,zoom+.5f);
            }
            if(mouse==null || context || holding){aiming=false;return;}
            if(controls.Scroll!=0)
            {
                if(k!=null && (k.leftAltKey.isPressed || k.rightAltKey.isPressed))zoom=Mathf.Clamp(zoom-Mathf.Sign(controls.Scroll)*.35f,2.35f,11);
                else
                {
                    game.Choices(weapons);int n=weapons.Count;
                    Switch(weapons[(weapons.IndexOf(game.Drawn)+(controls.Scroll>0?1:n-1))%n]);
                }
            }
            aiming=game.FirearmDrawn && mouse.rightButton.isPressed;
            if(aiming)SetAim(point-ScreenPoint(view.WorldToScreenPoint(new Vector3(game.X,FloorHeight+.85f,game.Z))));
            if(mouse.leftButton.wasPressedThisFrame && point.y>159 && point.y<750 && !(point.x<225 && point.y<285) &&
                !(point.x>w-192 && point.y<490) && !(Mathf.Abs(point.x-w/2)<230 && point.y>530))
                Strike(game.FirearmDrawn,game.FirearmDrawn || game.Primary==Item.Axe);
        }
    }
}
