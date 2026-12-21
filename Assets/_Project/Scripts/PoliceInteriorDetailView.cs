using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        void DressPoliceFloor(Chunk c,Transform parent)
        {
            var h=c.parcel;
            if(!c.detailed||!PoliceInteriorAppearance.Supports(h))return;
            var floor=VisualMesh("Quad");floor.name=PoliceInteriorAppearance.Upper(h)?"Police worn detention floor":"Police worn reception floor";
            c.tiles=floor.transform;c.tiles.SetParent(parent,false);
            c.tiles.SetPositionAndRotation(new Vector3(h.x,h.Elevation+.062f,h.z),Quaternion.Euler(90,0,0));
            c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
            floor.GetComponent<Renderer>().sharedMaterial=art.PoliceFloorFinish(PoliceInteriorAppearance.Upper(h));
        }
        static string PoliceDigit(char c)=>c switch
        {
            '0'=>"111101101101111",'1'=>"010110010010111",'2'=>"111001111100111",
            '3'=>"111001111001111",'4'=>"101101111001001",'5'=>"111100111001111",
            '6'=>"111100111101111",'7'=>"111001010010010",'8'=>"111101111101111",
            '9'=>"111101111001111",_=>"000000000000000"
        };
        // Genuine old permanent public-room wall furniture, not actual
        // mission notes or evidence. Plane sits on the measured rear wall
        // face and is parented to that exact streamed wall for cutaway.
        void DressPoliceWallDetails(Chunk c)
        {
            if(!c.detailed||c.decay==null)return;
            foreach(var p in PoliceInteriorAppearance.Layout(c.parcel))
            {
                var wall=c.walls[p.Wall];
                if(!RenderBounds(wall,out var bounds)||p.X-p.Width*.5f<bounds.min.x+.02f||p.X+p.Width*.5f>bounds.max.x-.02f)continue;
                var mesh=new DecayMesh();float left=-p.Width*.5f,right=p.Width*.5f,top=p.Height;
                void Rect(float x,float y,float w,float h,int tint,float lift=0)
                {
                    float z=-lift-mesh.vertices.Count*.0000006f;
                    mesh.Quad(new Vector3(x,y,z),new Vector3(x+w,y,z),new Vector3(x+w,y+h,z),new Vector3(x,y+h,z),tint);
                }
                void Digits(string text,float x,float y,float pixel)
                {
                    foreach(char ch in text)
                    {
                        string cells=PoliceDigit(ch);
                        for(int i=0;i<cells.Length;i++)if(cells[i]=='1')
                            Rect(x+i%3*pixel,y+(4-i/3)*pixel,pixel*.76f,pixel*.82f,2,.006f);
                        x+=4*pixel;
                    }
                }
                Rect(left,0,p.Width,p.Height,0);
                Rect(left+.028f,.028f,p.Width-.056f,p.Height-.056f,1,.003f);
                if(p.Kind==PoliceWallDetailKind.BookingScale)
                {
                    // Physical height marks at 10cm increments from the
                    // original floor, not arbitrary texture-space lines.
                    Rect(left+.055f,.04f,.11f,top-.08f,2,.006f);
                    for(int cm=90;cm<=210;cm+=10)
                    {
                        bool major=cm%20==0;float y=cm*.01f-p.Bottom;
                        Rect(left+.21f,y,major?.31f:.18f,major?.013f:.008f,2,.006f);
                        if(major)Digits(cm.ToString(),right-.22f,y-.025f,.014f);
                    }
                }
                else
                {
                    Rect(left+.055f,top-.22f,p.Width-.11f,.14f,2,.006f);
                    // Empty file catalog pockets, visibly weathered paper
                    // outlines only. No item icons, names, or actionable text.
                    for(int i=0;i<3;i++)for(int j=0;j<2;j++)
                    {
                        float x=left+.09f+i*.39f,y=.08f+j*.29f;
                        Rect(x,y,.32f,.23f,0,.005f);
                        Rect(x+.025f,y+.025f,.27f,.18f,1,.009f);
                        Rect(x+.055f,y+.135f,.20f,.018f,2,.012f);
                        Digits((i+j*3+1).ToString(),x+.05f,y+.048f,.013f);
                    }
                }
                // Dirt in the lower frame and worn corners; static,
                // non-interactive graphic texture detail.
                int scuffs=economy?3:7;
                for(int i=0;i<scuffs;i++)
                {
                    float x=left+.04f+FixtureWearPlanner.Sample(p.Room,1800+i)*(.13f+p.Width-.22f);
                    float y=.04f+FixtureWearPlanner.Sample(p.Room,1880+i)*.12f;
                    Rect(x,y,.035f+FixtureWearPlanner.Sample(p.Room,1920+i)*.045f,.013f,0,.015f);
                }
                string title=p.Kind==PoliceWallDetailKind.BookingScale?"Detention • worn booking chart":"Detention • empty evidence catalog";
                var root=DecayPatch(c,mesh,title,new Vector3(p.X,c.parcel.Elevation+p.Bottom,bounds.min.z-.014f),wall,0x737d77,0xc0c1ab,0x425b65);
                c.indoor.Add(root);
            }
        }
    }
}
