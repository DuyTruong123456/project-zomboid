using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace Greywood.Tests
{
    public sealed class StreetSetbackMigrationTests
    {
        [Serializable] sealed class LegacyRecord {public int version=1;public bool ended;public string data;}
        static void Legacy(string path,Expedition game)
            =>File.WriteAllText(path,JsonUtility.ToJson(new LegacyRecord{data=JsonUtility.ToJson(game)}));
        static bool Exterior(Expedition game,float x,float z)=>!game.shelter.Contains(x,z)&&!game.parcels.Exists(p=>p.Contains(x,z));
        static bool Clear(Expedition game,float x,float z)=>!game.obstacles.Exists(b=>b.Overlaps(x,z));
        [Test] public void LegacyExteriorActorsDropAndTraceMigrateOnce()
        {
            string path=Path.GetTempFileName();
            try
            {
                var game=new Expedition{X=-78.6f,Z=-42,day=2,minutes=740};
                game.enemies.Clear();game.enemies.Add(new Infected(180000,game.X,game.Z));
                game.camp.people[0].x=game.X;game.camp.people[0].z=game.Z;
                game.changes.Add(new Change{id=game.nextDrop++,x=game.X,z=game.Z,stock=1,item=(int)Item.Food});
                game.bloodTraces.Add(new BloodTrace{id=1,floor=0,x=-70,z=-42,life=10});game.bloodTraceSerial=1;
                game.marks.Add(new Mark{x=-70,z=-42,text="Original world note",labelKind=2});
                Legacy(path,game);
                var recovered=SaveSlots.Read(path);Assert.NotNull(recovered);
                Assert.True(Exterior(recovered,recovered.X,recovered.Z)&&Clear(recovered,recovered.X,recovered.Z));
                var survivor=recovered.camp.people[0];var infected=recovered.enemies.Find(e=>e.id==180000);
                Assert.NotNull(infected);Assert.True(Exterior(recovered,survivor.x,survivor.z)&&Clear(recovered,survivor.x,survivor.z));
                Assert.True(Exterior(recovered,infected.x,infected.z)&&Clear(recovered,infected.x,infected.z));
                var drop=recovered.changes.Single(c=>c.id>=100000);Assert.True(Exterior(recovered,drop.x,drop.z)&&Clear(recovered,drop.x,drop.z));
                Assert.AreEqual(-72,recovered.bloodTraces[0].x,.001f);Assert.AreEqual(-42,recovered.bloodTraces[0].z,.001f);Assert.AreEqual(10,recovered.bloodTraces[0].life,.001f);
                Assert.AreEqual(-70,recovered.marks[0].x,.001f);Assert.AreEqual(-42,recovered.marks[0].z,.001f);
                Assert.AreEqual(game.day,recovered.day);Assert.AreEqual(game.minutes,recovered.minutes);Assert.AreEqual(game.visited.Count,recovered.visited.Count);Assert.AreEqual(game.explored.Count,recovered.explored.Count);
                Assert.True(SaveSlots.Write(path,recovered));StringAssert.Contains("\"streetSetbacks\":true",File.ReadAllText(path));
                var again=SaveSlots.Read(path);Assert.NotNull(again);
                Assert.AreEqual(recovered.X,again.X,.001f);Assert.AreEqual(recovered.Z,again.Z,.001f);
                Assert.AreEqual(recovered.bloodTraces[0].x,again.bloodTraces[0].x,.001f);
                Assert.AreEqual(recovered.changes.Single(c=>c.id>=100000).x,again.changes.Single(c=>c.id>=100000).x,.001f);
            }
            finally{File.Delete(path);}
        }
        [TestCase(true)]
        [TestCase(false)]
        public void LegacyCarRelocatesWithCargoAndOccupant(bool driving)
        {
            string path=Path.GetTempFileName();
            try
            {
                var game=new Expedition{X=8,Z=80,day=2,minutes=740};game.enemies.Clear();
                var car=game.fleet.First(v=>!v.Ruined);car.x=-78.6f;car.z=-42;car.trunk.Add(Item.Food,1);
                if(driving)
                {
                    game.X=car.x;game.Z=car.z;game.driver=car.id;
                    var person=game.camp.people[0];person.ride.vehicle=car.id;person.ride.seat=1;person.ride.stage=RideStage.Seated;person.x=car.x;person.z=car.z;
                }
                Legacy(path,game);
                var restored=SaveSlots.Read(path);Assert.NotNull(restored);var v=restored.fleet.Single(q=>q.id==car.id);
                Assert.True(v.x!=car.x||v.z!=car.z);Assert.True(Exterior(restored,v.x,v.z));
                Assert.AreEqual(car.yaw,v.yaw);Assert.AreEqual(car.fuel,v.fuel);Assert.AreEqual(1,v.trunk.Count(Item.Food));
                if(driving){Assert.AreEqual(v.x,restored.X,.001f);Assert.AreEqual(v.z,restored.Z,.001f);Assert.AreEqual(v.id,restored.driver);Assert.True(restored.camp.people[0].ride.Seated&&v.Contains(restored.camp.people[0].x,restored.camp.people[0].z,.1f));}
                else{Assert.AreEqual(game.X,restored.X);Assert.AreEqual(game.Z,restored.Z);Assert.AreEqual(0,restored.driver);}
                Assert.True(SaveSlots.Write(path,restored));var again=SaveSlots.Read(path);Assert.NotNull(again);var againCar=again.fleet.Single(q=>q.id==car.id);
                Assert.AreEqual(v.x,againCar.x,.001f);Assert.AreEqual(v.z,againCar.z,.001f);
            }
            finally{File.Delete(path);}
        }
        [Test] public void LegacyUpperFloorKeepsParcelAndLocalPosition()
        {
            string path=Path.GetTempFileName();
            try
            {
                var game=new Expedition();var room=game.ByKey(Parcel.ProjectionBooth);
                game.X=room.x;game.Z=room.z-3;game.level=room.id;Legacy(path,game);
                var restored=SaveSlots.Read(path);Assert.NotNull(restored);
                Assert.AreEqual(room.id,restored.level);Assert.AreEqual(room.x,restored.X,.001f);Assert.AreEqual(room.z,restored.Z,.001f);
            }
            finally{File.Delete(path);}
        }
    }
}
