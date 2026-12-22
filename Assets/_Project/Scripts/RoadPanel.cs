using UnityEngine;
using UnityEngine.InputSystem;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Vehicle inspecting;
        int repairPart;bool cargo,cargoWhole;
        string motorNote="";
        void InspectCar(Vehicle v)
        {
            cargo=cargoWhole=false;repairPart=0;inspecting=v;motorNote="";Show(ScreenMode.Vehicle);
        }
        void SortVisibleVehicleInventory(bool trunk,PackSortMode order)
        {
            motorNote=game.SortVehicleInventory(inspecting,trunk,order);
            selected=drag=dropConfirm=-1;split=false;
        }
        void RoadPanel()
        {
            var v=inspecting;float x=w/2-471;
            Panel(new Rect(x,77,942,641),ink);x+=30;
            Text(x,99,590,v.Spec.name.ToUpper(),27,Gold,44);
            if(Button(x+732,99,148,"Close")){Show(ScreenMode.Play);return;}
            Text(x,157,850,$"{v.Status}     /     {v.fuel:0.0} of {v.Spec.tank} L     /     {v.trunk.Load} of {v.trunk.limit} kg     /     {(v.locked?"Locked":v.owned?"Claimed":"Unclaimed")}",19);
            if(cargo)
            {
                for(int column=0;column<2;column++)
                {
                    var pack=column==0?game.bag:v.trunk;float a=x+column*447;
                    Text(a,198,418,(column==0?"PACK • store":"CARGO • take")+$"     {pack.Load}/{pack.limit} kg",17,Gold);
                    for(int k=0;k<12;k++)
                    {
                        if(pack.counts[k]==0)continue;
                        int id=pack.ids[k];
                        if(Button(a+k%2*211,239+k/2*49,203,$"{Pack.Labels[id]}  ×{pack.counts[k]}   {Pack.Weight[id]*pack.counts[k]} kg",false,43,15))
                        {
                            if(!cargoWhole)motorNote=game.Cargo(v,column==1,k);
                            else
                            {
                                int qty=pack.counts[k],moved=game.MoveCargoStack(v,column==1,k);
                                motorNote=moved>0?Tr(column==1?"Took stack":"Stored stack")+" • "+moved+"/"+qty+" "+Tr(Pack.Labels[id]):Tr(moved<0&&game.switching>0?"Finish equipping first":moved<0?"No access":"No space");
                            }
                            return;
                        }
                    }
                }
                if(Button(x,555,155,"Inspection")){cargo=false;motorNote="";}
                if(Button(x+164,555,173,"Pack category",false,48,14)){SortVisibleVehicleInventory(false,PackSortMode.Category);return;}
                if(Button(x+346,555,173,"Pack oldest food",false,48,14)){SortVisibleVehicleInventory(false,PackSortMode.OldestFood);return;}
                if(Button(x+528,555,173,"Cargo category",false,48,14)){SortVisibleVehicleInventory(true,PackSortMode.Category);return;}
                if(Button(x+710,555,173,"Cargo oldest food",false,48,14)){SortVisibleVehicleInventory(true,PackSortMode.OldestFood);return;}
                if(Button(x,608,225,cargoWhole?"Move whole stack":"Move one item",cargoWhole,39,15))cargoWhole=!cargoWhole;
                Text(x+237,608,650,motorNote==""?(cargoWhole?"Select a stack to move as much as fits":"Select a stack to move one item"):motorNote,16,Green,44);return;
            }
            for(int i=0;i<10;i++)
            {
                float a=x+(i%2)*451,b=222+i/2*60;
                if(Button(a,b-6,141,((CarPart)i).ToString(),repairPart==i,43,16)){repairPart=i;motorNote="";}
                Panel(new Rect(a+154,b+11,182,9),Tint(0x3c413b));
                Panel(new Rect(a+154,b+11,1.82f*v.parts[i],9),Tint(v.parts[i]<30?Red:v.parts[i]<70?Gold:Green));
                Text(a+357,b,68,v.parts[i]+"%",17);
            }
            string warning=v.bodyWeatherDamage>0&&!v.Ruined?Tr("Rain-weathered body")+" • "+v.bodyWeatherDamage+"%":"";
            if(v.FuelLeakPerHour>0)warning+=(warning.Length>0?"    /    ":"")+Tr("Fuel leak")+" • "+v.FuelLeakPerHour.ToString("0.00")+" L/"+Tr("hours");
            if(warning.Length>0)Text(x,510,880,warning,15,Gold,28,localize:false);
            if(Button(x+204,552,156,v.locked?"Force lock":"Cargo",false,61))
            {
                if(v.locked)motorNote=game.Service(v,"Force");else{cargo=true;motorNote="";}
            }
            if(Button(x+372,552,144,"Siphon 4 L",false,61))motorNote=game.Service(v,"Siphon");
            if(!v.Ruined && Button(x+528,552,137,"Fill 4 L",false,61))motorNote=game.Service(v,"Fill");
            if(!v.Ruined && Button(x+678,552,200,"Fix "+(CarPart)repairPart,false,61))motorNote=game.Service(v,"Fix",repairPart);
            if(!v.Ruined && !v.locked && Button(x,552,193,"Enter driver seat",true,61))
            {if(game.Board(v))Show(ScreenMode.Play);else motorNote=game.noticeTime>0?game.notice:v.Status;}
            Text(x,645,885,motorNote!=""?motorNote:v.Ruined?"Permanent wreck    /    Check the cargo for salvage":v.locked?"Force lock • 1 scrap, breaks glass and triggers alarm":repairPart==1?"Replace • 1 battery, 6 min":repairPart==0?"Engine • hammer, 2 scrap, 25 min":"Repair • hammer, 1 scrap, 12 min",17,Gold);
        }
        void RoadHud()
        {
            var v=game.Car;if(v==null)return;
            string rainLabel=game.VehicleRainLabel??game.VehicleFrostLabel??game.VehicleGlassFrostLabel;
            bool cabinWeather=rainLabel!=null||game.wetness>=15||game.chill>=35;
            Panel(new Rect(23,22,385,(cabinWeather?188:150)+(v.FuelLeakPerHour>0?35:0)),ink);
            Text(43,34,348,$"{Mathf.Abs(v.speed)*3.6f:0} km/h     {(v.speed<-.1f?"R":v.speed>.1f?"D":"N")}     /     {v.fuel:0.0} L",24,Gold,42);
            Text(43,80,353,$"Engine {v.parts[0]}%    Body {v.parts[6]}%    Glass {v.parts[7]}%",16,v.parts[7]==0?Red:Ivory);
            Text(43,120,349,(v.running?"Running":"Engine off")+"    /    "+(v.lights?"Lights on":"Lights off"),17,v.running?Green:Gold);
            if(cabinWeather)
                Text(43,150,349,(rainLabel==null?"":Tr(rainLabel)+" • ")+Tr(game.WetState)+" / "+Tr(game.ChillState),15,rainLabel!=null?Gold:0x96cadd,34,localize:false);
            if(v.FuelLeakPerHour>0)Text(43,cabinWeather?186:150,349,Tr("Fuel leak")+" • "+v.FuelLeakPerHour.ToString("0.00")+" L/"+Tr("hours"),15,Red,30,localize:false);
            if(Mathf.Abs(v.speed)<=.35f&&game.boarding==0&&Button(w-249,26,108,"Map",false,41,16))Show(ScreenMode.Map);
            if(Button(w-133,26,108,"Pause"))Show(ScreenMode.Pause);
            if(game.PassengerCount>0 || game.WaitingPassengers>0)
            {
                float passengerX=Mobile?w/2-192:23,passengerY=Mobile?80:cabinWeather?211:173;
                Panel(new Rect(passengerX,passengerY,385,42),ink);
                Text(passengerX+20,passengerY+7,350,$"Passengers {game.PassengerCount}/{game.PassengerCapacity}  •  waiting {game.WaitingPassengers}",16,game.WaitingPassengers>0?Gold:Green);
                if(game.WaitingPassengers>0)
                {
                    if(Button(w/2-148,240,296,Mobile?"Leave waiting survivors":"J • Leave waiting survivors",false,48,15))game.LeaveWaitingPassengers();
                }
            }
            if(game.noticeTime>0)Text(w/2-240,183,480,game.notice,19,Gold,45,TextAnchor.MiddleCenter);
            if(Mobile)
            {
                for(int i=0;i<5;i++)
                {
                    var p=RoadPad(i);Panel(p,ink);
                    Text(p.x,p.y,p.width,roadLabels[i],20,i==4?Red:Gold,p.height,TextAnchor.MiddleCenter);
                }
                if(Button(26,202,170,v.running?"Stop engine":"Start engine",!v.running,66))game.Ignition();
                if(Button(26,281,170,"Lights",v.lights,66))game.Headlights();
                if(Button(w-186,117,157,"Exit",false,68))game.Disembark();
                if(Button(w-186,198,157,"Horn",false,68))game.Horn();
            }
            else
            {
                Panel(new Rect(w/2-489,714,978,60),ink);
                Text(w/2-485,723,970,"W S   Drive / reverse      A D   Steer      Space   Brake      R   Ignition      F   Lights      H   Horn      M   Map      E   Exit",16,Ivory,40,TextAnchor.MiddleCenter);
            }
        }
        Rect RoadPad(int i)
        {
            float size=Mathf.Clamp(prefs.buttons*113,94,137);
            float a=Mathf.Clamp(34+prefs.offsetX,12,108);
            float y=Mathf.Clamp(757+prefs.offsetY-size,545,782-size);
            float x=i<2?a+i*(size+14):w-a-size-(i-2)*(size+14);
            return new Rect(prefs.leftHand?w-x-size:x,y,size,size);
        }
        static readonly string[] roadLabels={"Left","Right","Drive","Reverse","Brake"};
        void MotorInput(Keyboard keys)
        {
            float dt=Time.deltaTime;
            if(keys!=null && game.driver!=0)
            {
                if(keys.mKey.wasPressedThisFrame&&game.Car is Vehicle current)
                {
                    if(Mathf.Abs(current.speed)<=.35f&&game.boarding==0){Show(ScreenMode.Map);return;}
                    game.Tell("Stop the vehicle to plan");
                }
                if(keys.eKey.wasPressedThisFrame)game.Disembark();
                if(keys.jKey.wasPressedThisFrame)game.LeaveWaitingPassengers();
                if(keys.rKey.wasPressedThisFrame)game.Ignition();
                if(keys.hKey.wasPressedThisFrame)game.Horn();
                if(keys.fKey.wasPressedThisFrame)game.Headlights();
            }
            float wheelAxis=controls.Move.x,pedal=controls.Move.y;
            bool brake=keys!=null && keys.spaceKey.isPressed;
            if(Mobile && Touchscreen.current is Touchscreen screen)
            {
                foreach(var finger in screen.touches)if(finger.press.isPressed)
                {
                    var pt=ScreenPoint(finger.position.ReadValue());
                    if(RoadPad(0).Contains(pt))wheelAxis=-1;
                    if(RoadPad(1).Contains(pt))wheelAxis=1;
                    if(RoadPad(2).Contains(pt))pedal=1;
                    if(RoadPad(3).Contains(pt))pedal=-1;
                    if(RoadPad(4).Contains(pt))brake=true;
                }
            }
            game.Drive(pedal,wheelAxis,brake,dt);
            game.elapsed+=dt;game.Progress();clock+=dt;Present();
            if(game.health<=0){if(game.hardcore)Save();Show(ScreenMode.Death);}
            else if((autoSave+=dt)>35 && !game.Combat)Save();
        }
    }
}
