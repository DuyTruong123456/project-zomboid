using UnityEngine;
using UnityEngine.InputSystem;
namespace Greywood
{
    public sealed class SurvivorInput
    {
        public Vector2 Move,Stick;
        public bool Sprint,Crouch,Use,Pause,Dragging;
        public float Scroll;
        public int stickId=-1;
        public float Radius=87;
        public Vector2 Center=new(138,640);
        public void Read(Keyboard testKeyboard=null)
        {
            Move=Stick=Vector2.zero;Sprint=Crouch=Use=Pause=Dragging=false;
            var k=testKeyboard??Keyboard.current;
            if(k!=null)
            {
                Move.x=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0);
                Move.y=(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0);
                Sprint=k.leftShiftKey.isPressed||k.rightShiftKey.isPressed;
                Crouch=k.leftCtrlKey.isPressed||k.cKey.isPressed;
                Use=k.eKey.wasPressedThisFrame;Pause=k.escapeKey.wasPressedThisFrame;
            }
            Scroll=Mouse.current?.scroll.ReadValue().y??0;
        }
        public void Steer(Vector2 point,float dead,float gain)
        {
            Vector2 v=point-Center;
            float r=Mathf.InverseLerp(dead,1,v.magnitude/Radius);
            Stick=v.normalized*Mathf.Clamp01(r*gain);Dragging=true;
            Move=new Vector2(Stick.x,-Stick.y);
        }
    }
}
