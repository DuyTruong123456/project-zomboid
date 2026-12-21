using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform BuildAlderPaperProp()
        {
            var root=new GameObject("Hand-annotated Alderbreak paper map").transform;
            void Piece(string name,Vector3 pos,Vector3 scale,int color,float angle=0)
            {
                var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;var t=o.transform;
                t.SetParent(root,false);t.localPosition=pos;t.localScale=scale;t.localRotation=Quaternion.Euler(0,0,angle);
                var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);
                o.GetComponent<Renderer>().sharedMaterial=Enamel(color);
            }
            Piece("Weathered map sheet",Vector3.zero,new Vector3(.57f,.40f,.012f),0xd1bd91,-2);
            Piece("Fold crease",new Vector3(.012f,0,.008f),new Vector3(.003f,.35f,.003f),0xa7926d,-2);
            Vector2 Plot(float x,float z)=>new Vector2((x+132.6f)*.012f,(z-72)*.012f);
            void Stroke(Vector2 a,Vector2 b,int color,float width)
            {
                var d=b-a;var m=(a+b)*.5f;
                Piece("Pencil annotation",new Vector3(m.x,m.y,.009f),new Vector3(d.magnitude,width,.004f),color,Vector2.SignedAngle(Vector2.right,d));
            }
            foreach(var trail in Reedwater.Trails)
                for(int i=1;i<trail.Length;i++)
                {
                    var a=Plot(trail[i-1].x,trail[i-1].z);var b=Plot(trail[i].x,trail[i].z);
                    if(Mathf.Abs(a.x)>.26f||Mathf.Abs(b.x)>.26f||Mathf.Abs(a.y)>.18f||Mathf.Abs(b.y)>.18f)continue;
                    Stroke(a,b,0x6c5841,.006f);
                }
            var c=Plot(Reedwater.CabinX,Reedwater.CabinZ);Piece("Cabin mark",new Vector3(c.x,c.y,.012f),new Vector3(.027f,.022f,.004f),0x665343);
            var fork=Plot(AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ);
            Stroke(fork+new Vector2(-.016f,-.016f),fork+new Vector2(.016f,.016f),0x9c4436,.007f);
            Stroke(fork+new Vector2(-.016f,.016f),fork+new Vector2(.016f,-.016f),0x9c4436,.007f);
            Stroke(fork+new Vector2(-.02f,.01f),fork+new Vector2(-.075f,.047f),0x9c4436,.006f);
            Stroke(fork+new Vector2(-.075f,.047f),fork+new Vector2(-.055f,.048f),0x9c4436,.006f);
            Piece("Pond outline",new Vector3(-.03f,-.12f,.01f),new Vector3(.13f,.075f,.004f),0x8aa3a0,7);
            Piece("Map drawing pin",new Vector3(0,.183f,.016f),new Vector3(.015f,.015f,.010f),0x78513e);
            root.gameObject.SetActive(false);return root;
        }
        void AlderMapNotebook(float x)
        {
            Text(x,401,410,"Alderbreak pencil map",18,Gold,28);
            Text(x,429,410,game.AlderMapObjective,16,Gold,31);
            // A worn paper copy, drawn from the authored trail rather than a
            // fabricated exact GPS target; north is up.
            var paper=new Rect(x+3,462,408,99);Panel(paper,Tint(0xd5c49a));
            Panel(new Rect(paper.x+2,paper.y+2,paper.width-4,1),Tint(0x9b8053));
            Vector2 Plot(float a,float b)=>new Vector2(paper.x+205+(a+132.6f)*8,paper.y+61-(b-71.5f)*2.6f);
            void Stroke(Vector2 a,Vector2 b,int color,float width)
            {
                var prior=GUI.matrix;GUIUtility.RotateAroundPivot(Vector2.SignedAngle(Vector2.right,b-a),a);
                Panel(new Rect(a.x,a.y-width*.5f,Vector2.Distance(a,b),width),Tint(color));GUI.matrix=prior;
            }
            // Approximate pond contour and actual trail centerline from map geometry.
            var center=Plot(Reedwater.X,Reedwater.Z);
            Circle(new Rect(center.x-55,center.y-13,110,26),Tint(0x789797));
            foreach(var trail in Reedwater.Trails)
                for(int j=1;j<trail.Length;j++)
                {
                    var a=Plot(trail[j-1].x,trail[j-1].z);var b=Plot(trail[j].x,trail[j].z);
                    if(a.x<paper.x+6||a.x>paper.xMax-6||b.x<paper.x+6||b.x>paper.xMax-6||a.y<paper.y+5||b.y<paper.y+5)continue;
                    Stroke(a,b,0x795e40,2);
                }
            var fork=Plot(AlderbreakPaperMap.ForkX,AlderbreakPaperMap.ForkZ);
            var cabin=Plot(Reedwater.CabinX,Reedwater.CabinZ);
            Panel(new Rect(cabin.x-5,cabin.y-5,10,10),Tint(0x604b38));
            Stroke(fork+new Vector2(-5,-5),fork+new Vector2(5,5),0x96483a,2);
            Stroke(fork+new Vector2(-5,5),fork+new Vector2(5,-5),0x96483a,2);
            Stroke(fork+new Vector2(-8,-3),fork+new Vector2(-37,-16),0x96483a,2);
            Stroke(fork+new Vector2(-37,-16),fork+new Vector2(-28,-15),0x96483a,2);
            Text(paper.x+8,paper.y+1,135,"North bank",13,0x59462e,19);
            Text(cabin.x+9,cabin.y-10,101,"Ranger cabin",12,0x59462e,20);
            Text(fork.x+8,fork.y-9,85,"West fork",12,0x96483a,18);
            Text(paper.x+9,paper.y+43,130,"Tin under board",12,0x96483a,20);
            Text(x,564,405,game.AlderMapInstruction,15,Ivory,82);
            if(game.AlderMapActive&&Button(x,653,198,"Track",game.tracking==Expedition.AlderMapTracking,48,16))game.TrackAlderMap();
        }
    }
}
