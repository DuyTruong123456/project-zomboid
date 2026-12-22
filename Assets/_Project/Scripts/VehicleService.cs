using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public string Cargo(Vehicle v,bool unload,int slot)
        {
            if(v==null || NearCar()!=v || v.locked || (uint)slot>=12)return "No access";
            if(switching>0)return "Finish equipping first";
            var from=unload?v.trunk:bag;var to=unload?bag:v.trunk;
            if(from.counts[slot]==0)return "Empty";
            var item=(Item)from.ids[slot];
            int before=ColdChainCarriedBeforeMove();
            if(!from.TransferOne(to,slot))return "No space";
            ColdChainAfterInventoryMove(before);
            return (unload?"Took ":"Stored ")+Pack.Labels[(int)item];
        }
        public string Service(Vehicle v,string action,int part=0)
        {
            if(v==null || NearCar()!=v || Combat || (uint)part>=10)return "Get close and lose pursuers first";
            if(action=="Siphon")
            {
                if(v.fuel<4 || !bag.Add(Item.Fuel))return "Need 4 L and pack space";
                v.fuel-=4;Advance(3);Noise(X,Z,7,"pour");return "Recovered 4 L";
            }
            if(v.Ruined)return "Permanent wreck • salvage only";
            if(action=="Force" && v.locked)
            {
                if(!bag.Take(Item.Parts))return "Need one scrap";
                v.locked=false;v.parts[7]=0;v.alarm=9;Advance(5);Noise(X,Z,39,"glass");return "Lock forced • alarm triggered";
            }
            if(action=="Fill")
            {
                float capacity=v.Spec.tank*(.5f+.005f*v.parts[2]);
                if(capacity-v.fuel<4 || !bag.Take(Item.Fuel))return "Need one fuel can and 4 L free";
                v.fuel+=4;Advance(3);Noise(X,Z,8,"pour");return "Added 4 L";
            }
            if(action!="Fix" || v.parts[part]>=100)return "No repair needed";
            bool cell=part==(int)CarPart.Battery;
            if(!cell && bag.Count(Item.Hammer)==0 && Primary!=Item.Hammer)return "Carry or equip a hammer";
            if(part==0 && v.parts[0]<20 && !(v.id==FireEngineId && fireWaterOnline && Range(21.88f,-9.6f)<5) && !(AtCamp && Current.Levels(Facility.Workshop)>0) &&
               !camp.people.Exists(p=>p.hp>0 && p.joined && p.job==Duty.Mechanic && p.level==0 && p.Gap(X,Z)<12))
                return "Engine rebuild needs a workshop, nearby mechanic, or powered fire bay";
            int cost=cell?1:part==0?2:1;
            if(!bag.Take(cell?Item.Cell:Item.Parts,cost))return cell?"Need battery":"Need "+cost+" scrap";
            int previous=v.parts[part];
            v.parts[part]=Math.Min(100,v.parts[part]+(cell?100:40));
            if(part==(int)CarPart.Body){v.bodyWeatherDamage=Math.Max(0,v.bodyWeatherDamage-(v.parts[part]-previous));v.bodyWeatherMinutes=0;}
            Advance(cell?6:VehicleRepairMinutes(part==0?25:12));if(!cell)GainMechanicsPractice();if(part==(int)CarPart.Tank)ObserveCalderRoadRepair(v,previous);Noise(X,Z,17,"repair");return ((CarPart)part)+" serviced";
        }
        void MotorTime(float minutesPassed)
        {
            foreach(var v in fleet)
            {
                if(v.FuelLeakPerMinute>0)v.fuel=Math.Max(0,v.fuel-minutesPassed*v.FuelLeakPerMinute);
                if(v.fuel<=0)v.running=false;
                if(v.alarm>0)
                {
                    int last=(int)(v.alarm/2);
                    v.alarm=Math.Max(0,v.alarm-minutesPassed);
                    if(last!=(int)(v.alarm/2))Noise(v.x,v.z,42,"alarm");
                }
                if(v.running || v.lights)
                {
                    v.charge+=minutesPassed*(v.running?.28f:-.35f);
                    int amount=(int)v.charge;v.charge-=amount;
                    v.parts[1]=Math.Min(100,Math.Max(0,v.parts[1]+amount));
                    if(v.parts[1]==0)v.lights=false;
                }
            }
        }
    }
}
