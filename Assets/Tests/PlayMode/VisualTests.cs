using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Greywood;

public sealed class VisualTests
{
    [UnityTest]
    public IEnumerator NightWatch()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var g=Object.FindFirstObjectByType<GameBootstrapper>().Current;
        var h=g.ByKey(131);
        void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Travel(0);}
        g.scares=false;g.minutes=900;g.enemies.Clear();
        var door=h.Find(Fixture.Door);var bed=h.Find(Fixture.Bed);
        Stand(h.x,door.Z-1);
        for(int i=0;i<30;i++)yield return null;
        Shot("BellExterior",8.7f);
        Assert.IsFalse(g.Revealed(h,bed.X,bed.Z));
        bool Seen(string name)=>Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name.StartsWith(name+".") && h.Contains(t.position.x,t.position.z));
        Assert.IsFalse(Seen("Chiller"));Assert.IsTrue(Seen("Roof"));
        g.Act(door,"Open");
        for(int i=0;i<22;i++)yield return null;
        Shot("BellThreshold",7);
        Assert.IsFalse(Seen("vintage_day_bed"));
        Stand(h.x,h.z-2);
        for(int i=0;i<25;i++)yield return null;
        Assert.IsTrue(Seen("Chiller"));Assert.IsFalse(Seen("Roof"));Assert.IsFalse(Seen("vintage_day_bed"));
        Shot("BellHall",7);
        var inner=h.Find(Fixture.InnerDoor);
        Stand(inner.X,inner.Z-1);
        Assert.IsFalse(g.Clear(g.X,g.Z,inner.X,inner.Z+1));
        g.Act(inner,"Open");
        Assert.IsTrue(g.Clear(g.X,g.Z,inner.X,inner.Z+1));
        Stand(inner.X,inner.Z+1);
        for(int i=0;i<22;i++)yield return null;
        Assert.IsTrue(Seen("vintage_day_bed"));Shot("BellRoom",5.9f);
        var stairs=h.Find(Fixture.Stairs);
        Stand(stairs.X-1,stairs.Z);g.Act(stairs,"Climb");
        for(int i=0;i<30;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
        Assert.AreSame(h.above,g.inside);Assert.IsFalse(Seen("Chiller"));
        Stand(h.x,h.z-2);
        for(int i=0;i<23;i++)yield return null;
        Shot("BellUpper",7);
        g.minutes=1320;g.FaceX=-1;g.FaceZ=0;
        for(int i=0;i<42;i++)yield return null;
        Shot("BellNight",6.7f);g.flashlight=true;
        for(int i=0;i<26;i++)yield return null;
        Shot("BellTorch",6.7f);
        var back=h.above.Find(Fixture.Stairs);Stand(back.X-1,back.Z);g.Act(back,"Descend");
        for(int i=0;i<30;i++){g.Step(0,0,false,false,false,.05f);yield return null;}
        Assert.IsTrue(g.level==0);
        Stand(h.x,door.Z-1);g.Act(door,"Close");g.flashlight=false;
        for(int i=0;i<35;i++)yield return null;
        Assert.IsTrue(Seen("Roof"));Assert.IsFalse(Seen("Chiller"));Shot("StreetNight",7);
        foreach(int key in new[]{130,132})
        {
            var p=g.ByKey(key);g.minutes=800;Stand(p.x,p.z-p.d-1);
            for(int i=0;i<23;i++)yield return null;
            Shot(key==130?"Hazel":"Hawthorn",9);
            g.Act(p.Find(Fixture.Door),"Open");Stand(p.x,p.z-2);
            for(int i=0;i<20;i++)yield return null;
            Assert.AreSame(p,g.inside);
        }
    }
    [UnityTest]
    public IEnumerator StreamHomesAndReturn()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        var g=controller.Current;
        var h=g.parcels.First(a=>a.plan==Plan.Family && a.zone==7);
        void Visit(Parcel site)
        {
            g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z;
            g.Travel(.016f);
        }
        Visit(h);
        for(int i=0;i<23;i++)yield return null;
        Shot("Family",7.75f);
        var fridge=h.Find(Fixture.Fridge);g.X=g.CameraX=fridge.X+1.1f;g.Z=g.CameraZ=fridge.Z;
        g.Act(fridge,"Open");g.Act(fridge,"Search");g.Travel(2.6f);
        for(int i=0;i<21;i++)yield return null;
        Shot("Kitchen",3.8f);
        Assert.IsTrue(fridge.state.searched);
        Visit(g.parcels.First(a=>a.plan==Plan.Depot));
        for(int i=0;i<21;i++)yield return null;
        Shot("Depot",7.8f);
        foreach(var site in g.parcels.Where(a=>a.id%3==1))
        {
            Visit(site);yield return null;
        }
        Visit(h);yield return null;
        Assert.IsTrue(fridge.state.open);
        int total=Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length;
        TestContext.WriteLine("Active renderer count after streaming "+total);
        Assert.Less(total,2000);
        var clock=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<60;i++)yield return null;
        TestContext.WriteLine("60 batch Play Mode frames ms "+clock.Elapsed.TotalMilliseconds);
        LogAssert.NoUnexpectedReceived();
    }
    static float Bottom(GameObject actor)
    {
        float y=99;string part="";
        var mesh=new Mesh();
        foreach(var r in actor.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            r.BakeMesh(mesh);
            foreach(var v in mesh.vertices)
            {
                var world=r.transform.TransformPoint(v);
                if(world.y<y) { y=world.y;part=r.name+" "+actor.transform.InverseTransformPoint(world); }
            }
        }
        Object.Destroy(mesh);
        TestContext.WriteLine(part);
        return y;
    }

    [UnityTest]
    public IEnumerator CornerCombat()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");
        yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        var g=controller.Current;
        controller.enabled=false;
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        var present=typeof(GameBootstrapper).GetMethod("Present",flags);
        void Set(string name,object value)=>typeof(GameBootstrapper).GetField(name,flags).SetValue(controller,value);
        g.X=g.CameraX=3.59f;g.Z=g.CameraZ=0;
        Set("attackDirection",Vector3.right);
        foreach(var name in new[]{"Bat","wooden_axe","service_pistol"})
        {
            if(name=="wooden_axe"){Assert.IsTrue(g.bag.Add(Item.Axe));g.Equip(System.Array.IndexOf(g.bag.ids,(int)Item.Axe));}
            Set("gunTime",name=="service_pistol"?.45f:0f);
            for(int i=0;i<=15;i++)
            {
                Set("attackTime",.38f*(1-i/16f));
                present.Invoke(controller,null);
                yield return null;
                var prop=GameObject.Find(name);
                var max=prop.GetComponent<MeshRenderer>().bounds.max.x;
                Assert.Less(max,3.92f,name+" crossed closed door on frame "+i);
            }
        }
        Shot("DoorGuard",2.4f);
        Assert.IsFalse(g.Open,"cutaway preserves collision");
        LogAssert.NoUnexpectedReceived();
    }

    [UnityTest]
    public IEnumerator InfectedPoses()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");
        yield return null;
        var g=Object.FindFirstObjectByType<GameBootstrapper>().Current;
        var camera=Object.FindFirstObjectByType<Camera>();
        g.X=7;g.Z=-10;g.minutes=780;
        g.CameraX=8;g.CameraZ=-5;
        foreach(var e in g.enemies) {e.x=24;e.z=22;}
        var ids=new[]{1,4,11,12};
        var names=new[]{"Walker","Runner","Brute","Crawler"};
        var cycles=new[]{"shamble","pursuit","trudge","drag"};
        for(int i=0;i<4;i++)
        {
            var e=g.enemies.First(a=>a.id==ids[i]);
            e.x=6.35f+i*1.1f;e.z=-6.65f+i*1.1f;
            e.intent=Intent.Hunt;e.tx=e.x+2;e.tz=e.z-3;
        }
        for(int i=0;i<32;i++) yield return null;
        var meshes=new System.Collections.Generic.HashSet<Mesh>();
        var subjects=ids.Select(n=>GameObject.Find("Infected "+n)).ToArray();
        var survivor=GameObject.Find("Survivor");
        survivor.SetActive(false);
        var saved=camera.transform.rotation;
        void Pose(string file,float zoom,Vector3 target)
        {
            camera.nearClipPlane=28f;
            camera.transform.rotation=Quaternion.Euler(31,-45,0);
            camera.transform.position=target-camera.transform.forward*32;
            Shot(file,zoom);
            camera.transform.rotation=saved;camera.nearClipPlane=.3f;
        }
        Pose("Horde",1.98f,new Vector3(8,.88f,-5));
        for(int i=0;i<4;i++)
        {
            var a=subjects[i];
            var rig=a.GetComponentInChildren<Animation>();
            var subject=g.enemies.First(e=>e.id==ids[i]);
            Assert.AreEqual(InfectedModelAppearance.Desired(i+1,subject.id,subject.armored,subject.firefighter,subject.variant),rig.name);
            var skin=a.GetComponentsInChildren<SkinnedMeshRenderer>().First(r=>r.name=="Body");
            Assert.IsTrue(meshes.Add(skin.sharedMesh));
            foreach(var clip in new[]{"lurk","maul","recoil",cycles[i]}) Assert.IsNotNull(rig.GetClip("Armature|"+clip));
            float baseY=Bottom(a);
            TestContext.WriteLine(names[i]+" base "+baseY);
            Assert.That(baseY,Is.InRange(-.018f,.035f),names[i]+" footing");
            Pose(names[i],1.18f,a.transform.position+Vector3.up*(i==3?.45f:.93f));
        }
        survivor.SetActive(true);
        var wrists=subjects.Select(a=>a.GetComponentsInChildren<Transform>().First(t=>t.name=="hand_r")).ToArray();
        var start=wrists.Select(t=>t.position).ToArray();
        foreach(var e in g.enemies) e.cooldown=1.24f;
        for(int i=0;i<5;i++) yield return null;
        survivor.SetActive(false);
        Pose("Lunge",1.98f,new Vector3(8,.88f,-5));
        for(int i=0;i<4;i++)
        {
            float reach=Vector3.Distance(start[i],wrists[i].position);
            TestContext.WriteLine(names[i]+" reach "+reach);
            Assert.Greater(reach,.04f,names[i]+" attack");
        }
        foreach(var e in g.enemies) e.hp=0;
        survivor.SetActive(true);
        for(int i=0;i<68;i++) yield return null;
        survivor.SetActive(false);
        Pose("Down",2.15f,new Vector3(8,.38f,-5));
        for(int i=0;i<4;i++)
        {
            var y=Bottom(subjects[i]);
            TestContext.WriteLine(names[i]+" down "+y);
            Assert.That(y,Is.InRange(-.016f,.035f),names[i]+" landing");
        }
        LogAssert.NoUnexpectedReceived();
    }
    [UnityTest]
    public IEnumerator WildInfectedHaveDistinctRiggedAccessories()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        var g=controller.Current;
        g.scares=false;g.enemies.Clear();g.X=7;g.Z=-10;g.CameraX=8;g.CameraZ=-5;g.minutes=780;
        var kinds=new[]{InfectedVariant.Bramble,InfectedVariant.Wader,InfectedVariant.Caller};
        var names=new[]{"Bramble canvas pack","Wader waterproof hood","Caller orange hard hat"};
        for(int i=0;i<kinds.Length;i++)
        {
            var e=Infected.Wild(17801+i,6.35f+i*1.1f,-6.65f+i*1.1f,kinds[i]);
            e.injury=Affliction.Normal; // visible lineup; the ambush itself has a simulation test
            g.enemies.Add(e);
        }
        for(int i=0;i<6;i++) yield return null;
        var colors=new System.Collections.Generic.HashSet<Color>();
        for(int i=0;i<names.Length;i++)
        {
            var item=GameObject.Find(names[i]);
            Assert.NotNull(item,names[i]);
            Assert.That(item.transform.IsChildOf(GameObject.Find("Infected "+(17801+i)).transform));
            var properties=new MaterialPropertyBlock();
            item.GetComponent<Renderer>().GetPropertyBlock(properties);
            Assert.True(colors.Add(properties.GetColor("_BaseColor")),"separate palette");
            Assert.IsNull(item.GetComponent<Collider>(),"visual-only gear");
        }
        Shot("WildInfectedLineup",3.4f);
        LogAssert.NoUnexpectedReceived();
    }

    static void Shot(string image,float zoom)
    {
        var camera=Object.FindFirstObjectByType<Camera>();
        var old=camera.orthographicSize;
        var target=RenderTexture.GetTemporary(1440,900,24);
        var prior=RenderTexture.active;
        camera.targetTexture=target;
        camera.orthographicSize=zoom;
        camera.Render();
        RenderTexture.active=target;
        var color=new Texture2D(1440,900,TextureFormat.RGB24,false);
        color.ReadPixels(new Rect(0,0,1440,900),0,0);
        color.Apply();
        Directory.CreateDirectory("Builds/VisualChecks");
        File.WriteAllBytes("Builds/VisualChecks/"+image+".jpg",color.EncodeToJPG(93));
        Object.Destroy(color);
        RenderTexture.active=prior;
        camera.targetTexture=null;
        camera.orthographicSize=old;
        RenderTexture.ReleaseTemporary(target);
    }
    [UnityTest]
    public IEnumerator RigsAndWorld()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");
        yield return null;
        var g=Object.FindFirstObjectByType<GameBootstrapper>().Current;
        var root=GameObject.Find("Survivor");
        var rig=root.GetComponentInChildren<Animation>();
        Assert.IsNotNull(rig);
        foreach(string clip in new[]{"walk","run","idle_breathe","idle_look"})
            Assert.IsNotNull(rig.GetClip("Armature|"+clip));
        var head=rig.GetComponentsInChildren<Transform>().First(t=>t.name=="head");
        var knee=rig.GetComponentsInChildren<Transform>().First(t=>t.name=="calf_l");
        Assert.That(head.position.y,Is.InRange(1.25f,2.1f));
        Assert.Greater(root.GetComponentsInChildren<SkinnedMeshRenderer>().Length,3);
        Assert.Greater(Resources.Load<GameObject>("Art/Models/covered_car").GetComponent<MeshFilter>().sharedMesh.vertexCount,500);
        var sedan=GameObject.Find(g.fleet[0].Spec.name);
        Assert.IsNotNull(sedan);
        Assert.AreEqual(4,sedan.GetComponentsInChildren<Transform>().Count(t=>t.name=="Axle"));
        Assert.Greater(GameObject.Find("Sash").GetComponent<MeshFilter>().sharedMesh.vertexCount,100);
        Shot("Shelter",5.65f);
        Shot("Portrait",2.4f);
        var initial=knee.localRotation;
        float delta=0;
        for(int i=0;i<22;i++)
        {
            g.X+=.053f;
            yield return null;
            delta=Mathf.Max(delta,Quaternion.Angle(knee.localRotation,initial));
        }
        Assert.Greater(delta,3,"knee animation");
        TestContext.WriteLine("Walking knee range "+delta);
        g.Open=true;
        for(int i=0;i<40;i++) yield return null;
        Shot("Door",4);
        g.X=g.CameraX=13; g.Z=g.CameraZ=0;
        yield return null;
        Shot("Clinic",5);
        g.X=g.CameraX=8; g.Z=g.CameraZ=5;
        yield return null;
        Shot("Street",5);
        g.minutes=1310; g.flashlight=true;
        for(int i=0;i<35;i++)yield return null;
        Shot("Night",5);
        g.minutes=1110;
        yield return null;
        Assert.IsTrue(g.Raining);
        Assert.IsNotNull(GameObject.Find("Downpour"));
        Shot("Rain",4);
        g.minutes=890;
        foreach(var site in Site.All)
        {
            g.X=g.CameraX=site.x+1.4f; g.Z=g.CameraZ=site.z;
            yield return null;
            Shot(site.name.Replace(" ",""),5);
        }
        g.X=g.CameraX=-18; g.Z=g.CameraZ=16;
        yield return null;
        Shot("Infected",3);
        g.X=g.CameraX=8; g.Z=g.CameraZ=4.8f; g.flashlight=false;
        yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        controller.enabled=false;
        var strike=typeof(GameBootstrapper).GetMethod("Strike",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        strike.Invoke(controller,new object[]{false,false});
        var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        var present=typeof(GameBootstrapper).GetMethod("Present",flags);
        var timer=typeof(GameBootstrapper).GetField("attackTime",flags);
        var advance=typeof(GameBootstrapper).GetMethod("AdvanceCombat",flags);
        var walker=g.enemies[0];
        Assert.AreEqual(65,walker.hp,"no damage during windup");
        Assert.Zero(g.weaponDelay,"no premature strike");
        advance.Invoke(controller,new object[]{.19f});
        Assert.Greater(g.weaponDelay,0,"impact frame");
        Assert.AreEqual(31,walker.hp,"contact damage");
        present.Invoke(controller,null);
        yield return null;
        yield return null;
        Assert.IsTrue(GameObject.Find("Bat")!=null);
        Shot("Strike",2.35f);
        g.weaponDelay=0;
        strike.Invoke(controller,new object[]{true,false});
        timer.SetValue(controller,.14f);
        typeof(GameBootstrapper).GetField("gunTime",flags).SetValue(controller,.48f);
        present.Invoke(controller,null);
        yield return null;
        yield return null;
        Assert.IsNotNull(GameObject.Find("service_pistol"));
        Assert.IsNull(GameObject.Find("Bat"));
        Shot("Aim",2.35f);
        // Model origin is beneath the barrel. Check the handle against the knuckles.
        var palm=rig.GetComponentsInChildren<Transform>().First(t=>t.name=="middle_01_r");
        var pistol=GameObject.Find("service_pistol").transform;
        var handle=pistol.TransformPoint(.068f,.047f,0);
        Assert.Less(Vector3.Distance(palm.position,handle),.065f,"pistol grip");
        controller.enabled=true;
        g.health=0;
        for(int i=0;i<65;i++) yield return null;
        Assert.Less(head.position.y,1,"fallen survivor");
        Shot("Fall",3);
        Assert.That(Bottom(root),Is.InRange(-.018f,.032f),"survivor landing");
        LogAssert.NoUnexpectedReceived();
    }
}
