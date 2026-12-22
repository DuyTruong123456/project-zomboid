using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        Transform reedwaterRoot,reedwaterWetFringe,reedwaterShallowShelf;
        TextMesh reedwaterGauge;
        readonly List<Mesh> reedwaterMeshes=new();
        readonly List<Material> reedwaterMaterials=new();
        readonly List<(Reedwater.Tree tree,GameObject crown)> reedwaterCanopies=new();
        readonly List<(Transform wave,float ox,float oz,float phase)> reedwaterWaves=new();
        Material reedwaterWater,reedwaterRipple;
        Material WoodlandFinish(string name,int rgb,float smooth=0)
        {
            var mat=new Material(surface){name=name};
            mat.color=Tint(rgb);
            if(mat.HasProperty("_BaseColor"))mat.SetColor("_BaseColor",Tint(rgb));
            if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",smooth);
            reedwaterMaterials.Add(mat);return mat;
        }
        Mesh WoodlandMesh(string name,List<Vector3> vertices,List<int> triangles,bool flat=false,List<Vector2> uv=null)
        {
            if(flat)
            {
                var points=new List<Vector3>(triangles.Count);var mapped=uv==null?null:new List<Vector2>(triangles.Count);
                for(int i=0;i<triangles.Count;i++){int prior=triangles[i];points.Add(vertices[prior]);if(mapped!=null)mapped.Add(uv[prior]);triangles[i]=i;}
                vertices=points;uv=mapped;
            }
            var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);
            mesh.RecalculateBounds();mesh.RecalculateNormals();if(uv!=null){mesh.SetUVs(0,uv);mesh.RecalculateTangents();}reedwaterMeshes.Add(mesh);return mesh;
        }
        Transform WoodlandPiece(Transform parent,string name,Mesh mesh,Material mat,Vector3 position,Vector3 scale,
            Quaternion rotation=default,bool shadow=true)
        {
            var o=new GameObject(name);var t=o.transform;t.SetParent(parent,false);t.localPosition=position;t.localScale=scale;
            t.localRotation=rotation==default?Quaternion.identity:rotation;o.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
            r.shadowCastingMode=shadow?ShadowCastingMode.On:ShadowCastingMode.Off;
            return t;
        }
        Mesh WoodlandRevolve(string name,(float y,float r)[] profile,int sides,bool flat=true)
        {
            var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
            int stride=sides+1;
            for(int i=0;i<profile.Length;i++)for(int j=0;j<=sides;j++)
            {
                int ring=j%sides;float a=ring*Mathf.PI*2/sides;var (y,r)=profile[i];float k=1+.075f*Mathf.Sin(ring*2.67f);
                v.Add(new Vector3(Mathf.Cos(a)*r*k,y,Mathf.Sin(a)*r*k));uv.Add(new Vector2((float)j/sides*2f,y*3f));
            }
            for(int i=1;i<profile.Length;i++)for(int j=0;j<sides;j++)
            {
                int a=(i-1)*stride+j,b=a+1,c=i*stride+j,d=c+1;
                t.Add(a);t.Add(c);t.Add(b);t.Add(b);t.Add(c);t.Add(d);
            }
            return WoodlandMesh(name,v,t,flat,uv);
        }
        Mesh Bank(string name,float radius,float y)
        {
            const int count=80;
            var v=new List<Vector3>{new(Reedwater.X,y,Reedwater.Z)};var t=new List<int>();
            for(int i=0;i<count;i++)
            {
                float a=i*Mathf.PI*2/count,s=radius*Reedwater.ShoreShape(a);
                v.Add(new Vector3(Reedwater.X+Mathf.Cos(a)*s*Reedwater.RX,y,Reedwater.Z+Mathf.Sin(a)*s*Reedwater.RZ));
            }
            for(int i=0;i<count;i++){t.Add(0);t.Add((i+1)%count+1);t.Add(i+1);}
            var uv=new List<Vector2>(v.Count);
            foreach(var point in v)uv.Add(new Vector2((point.x-Reedwater.X)*.2f,(point.z-Reedwater.Z)*.2f));
            return WoodlandMesh(name,v,t,false,uv);
        }
        Mesh WoodlandCircle(string name,int count=16)
        {
            var v=new List<Vector3>{Vector3.zero};var t=new List<int>();
            for(int i=0;i<count;i++)
            {
                float a=i*Mathf.PI*2/count,r=1+.06f*Mathf.Sin(i*2.4f);
                v.Add(new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r));
                t.Add(0);t.Add((i+1)%count+1);t.Add(i+1);
            }
            var uv=new List<Vector2>(v.Count);foreach(var point in v)uv.Add(new Vector2(.5f+point.x*.5f,.5f+point.z*.5f));
            return WoodlandMesh(name,v,t,false,uv);
        }
        Mesh Blades()
        {
            var v=new List<Vector3>();var t=new List<int>();var rng=new System.Random(728);
            float Next()=>(float)rng.NextDouble();
            for(int i=0;i<9;i++)
            {
                float a=Next()*6.28f,len=.41f+Next()*.67f;
                var p=new Vector3((Next()-.5f)*.5f,0,(Next()-.5f)*.5f);
                var s=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.024f+Next()*.032f);
                int b=v.Count;v.Add(p-s);v.Add(p+s);v.Add(p+s*.59f+Vector3.up*len*.64f);
                v.Add(p+s*2.9f+Vector3.up*len);
                foreach(int k in new[]{0,1,2,0,2,3,2,1,0,3,2,0})t.Add(b+k);
            }
            return WoodlandMesh("Grass blade cluster",v,t,true);
        }
        Mesh Ring()
        {
            var v=new List<Vector3>();var t=new List<int>();
            for(int i=0;i<=20;i++)
            {
                float a=(.48f+i/20f*1.33f)*Mathf.PI;
                v.Add(new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)*.57f));
                v.Add(new Vector3(Mathf.Cos(a)*.97f,0,Mathf.Sin(a)*.537f));
                if(i>0){int k=i*2;t.Add(k-2);t.Add(k-1);t.Add(k);t.Add(k);t.Add(k-1);t.Add(k+1);}
            }
            return WoodlandMesh("Broken wind ripple",v,t);
        }
        void BuildReedwater()
        {
            var root=new GameObject("Alderbreak Forest and Reedwater Pond");reedwaterRoot=root.transform;
            reedwaterRoot.SetParent(terrainRoot,false);
            var bark=art.WoodlandDetail("WoodlandCedarBark");
            var birch=art.WoodlandDetail("WoodlandBirchBark");
            var birchMark=WoodlandFinish("Birch dark cuts",0x4a4841);
            var cedar=new[]{WoodlandFinish("Cedar shade",0x233b30),WoodlandFinish("Cedar branches",0x36523c),WoodlandFinish("Pine tips",0x526044)};
            var broad=new[]{WoodlandFinish("Birch leaves shaded",0x485438),WoodlandFinish("Birch leaves",0x617348),WoodlandFinish("Birch leaves sunlit",0x80784b)};
            var dead=art.WoodlandDetail("WoodlandDeadBark");
            var rock=new[]{WoodlandFinish("Shale dark",0x4b544d),WoodlandFinish("Shale bright",0x6c7163),WoodlandFinish("Mossy boulder",0x59674b)};
            var reed=new[]{WoodlandFinish("Rushes olive",0x71814b),WoodlandFinish("Rushes straw",0x8e8959),WoodlandFinish("Rushes shaded",0x4f633b)};
            var wood=new[]{WoodlandFinish("Pier planks dark oak",0x544639),WoodlandFinish("Pier planks silvered oak",0x867261),WoodlandFinish("Pier planks weathered oak",0x6d5847)};
            var boardwalk=BoardwalkMaterialSet();
            var darkSilt=WoodlandFinish("Reedwater outer leaf litter",0x595447);
            var gravel=WoodlandFinish("Reedwater clay shore",0x77725b);
            var wet=WoodlandFinish("Waterlogged clay",0x4b624c,.32f);
            var shelf=WoodlandFinish("Reedwater shallow water",0x335f57,.63f);
            reedwaterWater=WoodlandFinish("Reedwater open water",0x294c50,.84f);
            // Only the open-water material is changed; shore meshes, hydrology
            // and the fishing/wading collision model remain untouched.
            var pondNormal=Resources.Load<Texture2D>("Art/Maps/pond_ripple_N");
            if(pondNormal&&reedwaterWater.HasProperty("_BumpMap"))
            {
                reedwaterWater.SetTexture("_BumpMap",pondNormal);
                reedwaterWater.EnableKeyword("_NORMALMAP");
            }
            reedwaterRipple=WoodlandFinish("Reedwater moving ripples",0x567e77,.67f);
            var trail=art.WoodlandDetail("WoodlandTrail");
            var leaf=art.WoodlandDetail("WoodlandDuff");
            var fern=WoodlandFinish("Fern beds",0x4b653d);
            var lily=WoodlandFinish("Lily leaves",0x4b683e,.33f);
            var dockCube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            var block=dockCube.GetComponent<MeshFilter>().sharedMesh;Destroy(dockCube);
            var trunk=WoodlandRevolve("Tapered trunk",new (float,float)[]{(0,1.13f),(.08f,1),(.72f,.57f),(1,.26f)},7);
            var skirt=WoodlandRevolve("Cedar layered canopy",new (float,float)[]{(0,.58f),(.18f,1.04f),(.46f,.81f),(.74f,.50f),(1,.03f)},8);
            var crown=WoodlandRevolve("Birch cluster",new (float,float)[]{(0,.1f),(.21f,.76f),(.5f,1),(.81f,.69f),(1,.1f)},7);
            BuildNaturalWoodlandMeshes();
            var stone=WoodlandRevolve("Faceted shale",new (float,float)[]{(0,.72f),(.26f,1),(.76f,.64f),(1,.26f)},6);
            var round=WoodlandCircle("Woodland ground patch");
            var blades=Blades();var ring=Ring();
            var rng=new System.Random(8124);float R(float lo,float hi)=>lo+(hi-lo)*(float)rng.NextDouble();
            Quaternion Turn(float y)=>Quaternion.Euler(0,y,0);
            void Piece(string name,Mesh m,Material s,float x,float y,float z,float wx,float wy,float wz,float yaw=0,bool shadow=true)
                =>WoodlandPiece(reedwaterRoot,name,m,s,new Vector3(x,y,z),new Vector3(wx,wy,wz),Turn(yaw),shadow);

            WoodlandPiece(reedwaterRoot,"Leaf-litter shore",Bank("Outer soil",1.18f,-.077f),darkSilt,Vector3.zero,Vector3.one,shadow:false);
            WoodlandPiece(reedwaterRoot,"Clay shoreline",Bank("Clay lip",1.085f,-.073f),gravel,Vector3.zero,Vector3.one,shadow:false);
            reedwaterWetFringe=WoodlandPiece(reedwaterRoot,"Saturated shoreline",Bank("Wet fringe",.99f,-.067f),wet,Vector3.zero,Vector3.one,shadow:false);
            reedwaterShallowShelf=WoodlandPiece(reedwaterRoot,"Shallow water",Bank("Shallow shelf",.895f,-.063f),shelf,Vector3.zero,Vector3.one,shadow:false);
            WoodlandPiece(reedwaterRoot,"Reedwater Pond surface",Bank("Open water",.745f,-.061f),reedwaterWater,Vector3.zero,Vector3.one,shadow:false);
            foreach(var path in Reedwater.Trails)
            {
                for(int j=1;j<path.Length;j++)
                {
                    var a=path[j-1];var b=path[j];var delta=new Vector2(b.x-a.x,b.z-a.z);
                    Vector2 across=new(-delta.y,delta.x);across=across.normalized;
                    int sections=Mathf.Clamp(Mathf.CeilToInt(delta.magnitude/.95f),2,32);
                    var v=new List<Vector3>();var triangles=new List<int>();var uv=new List<Vector2>();
                    for(int i=0;i<=sections;i++)
                    {
                        float q=i/(float)sections;
                        var at=new Vector2(Mathf.Lerp(a.x,b.x,q),Mathf.Lerp(a.z,b.z,q));
                        float left=WoodlandNaturalAppearance.TrailEdge(j+17,i,i==0||i==sections);
                        float right=WoodlandNaturalAppearance.TrailEdge(j+39,i,i==0||i==sections);
                        foreach(var p in new[]{at+across*left,at-across*right}){v.Add(new Vector3(p.x,-.080f,p.y));uv.Add(new Vector2(p.x*.48f,p.y*.48f));}
                        if(i>0){int n=2*i;triangles.AddRange(new[]{n-2,n,n-1,n-1,n,n+1});}
                    }
                    var m=WoodlandMesh("Textured blazed path ribbon",v,triangles,false,uv);
                    WoodlandPiece(reedwaterRoot,"Blazed hiking path",m,trail,Vector3.zero,Vector3.one,shadow:false);
                    // Preserve the original rounded corner footprint and use
                    // the same world-space UV as adjoining trail segments.
                    var corner=new List<Vector3>();var cornerUV=new List<Vector2>();
                    foreach(var point in round.vertices)
                    {
                        var p=new Vector3(b.x+point.x*.72f,-.079f,b.z+point.z*.73f);
                        corner.Add(p);cornerUV.Add(new Vector2(p.x*.48f,p.z*.48f));
                    }
                    var cornerMesh=WoodlandMesh("Textured trail corner",corner,new List<int>(round.GetTriangles(0)),false,cornerUV);
                    WoodlandPiece(reedwaterRoot,"Trail corner",cornerMesh,trail,Vector3.zero,Vector3.one,shadow:false);
                }
            }

            foreach(var t in Reedwater.Trees)
            {
                var pos=new Vector3(t.x,-.09f,t.z);var crownRoot=new GameObject("Woodland canopy").transform;
                crownRoot.SetParent(reedwaterRoot,false);crownRoot.localPosition=pos;crownRoot.localRotation=Turn(t.yaw);
                var prng=new System.Random(t.seed);
                float Next(float a,float b)=>a+(b-a)*(float)prng.NextDouble();
                Material woodColor=t.type==0?bark:t.type==1?birch:dead;
                Piece(t.type==0?"Cedar trunk":t.type==1?"Silver birch trunk":"Dead snag",trunk,woodColor,t.x,-.09f,t.z,
                    t.radius,t.height*(t.type==2?.94f:.84f),t.radius,t.yaw);
                if(t.type==0)
                {
                    if(pineMedium)
                    {
                        var branch=WoodlandPiece(crownRoot,"Natural cedar boughs",pineMedium,art.WoodlandDetail("WoodlandPineFoliage"),
                            new Vector3(0,t.height*.315f,0),new Vector3(t.height*.47f,t.height*.665f,t.height*.47f));
                        woodlandPineLods.Add((t,branch.GetComponent<MeshFilter>()));
                    }
                    else for(int i=0;i<3;i++)
                    {
                        float width=t.height*(.235f-.05f*i);
                        WoodlandPiece(crownRoot,"Cedar boughs",skirt,cedar[i],new Vector3(Next(-.19f,.19f),t.height*(.315f+i*.19f),Next(-.19f,.19f)),
                            new Vector3(width,t.height*.37f,width),Turn(i*58));
                    }
                }
                else if(t.type==1)
                {
                    var leafMesh=birchCrownMeshes[WoodlandNaturalAppearance.BirchVariant(t.seed)];
                    if(leafMesh)
                    {
                        var crownNode=WoodlandPiece(crownRoot,"Natural birch branch sprays",leafMesh,art.WoodlandDetail("WoodlandBirchBark"),
                            Vector3.zero,Vector3.one*t.height);
                        crownNode.GetComponent<MeshRenderer>().sharedMaterials=new[]{art.WoodlandDetail("WoodlandBirchBark"),art.WoodlandDetail("WoodlandBroadleaf")};
                        woodlandBirchSeasonal.Add((WoodlandNaturalAppearance.BirchVariant(t.seed),crownNode.GetComponent<MeshFilter>()));
                    }
                    else for(int i=0;i<3;i++)
                    {
                        float a=i*2.09f,side=.43f+i*.097f,top=t.height*(.59f+i*.046f);
                        WoodlandPiece(crownRoot,"Birch leaf clusters",crown,broad[i],new Vector3(Mathf.Sin(a)*side,top,Mathf.Cos(a)*side),
                            new Vector3(t.height*.184f,t.height*.28f,t.height*.172f),Turn(i*57));
                        Piece("Birch bark fleck",block,birchMark,t.x+t.radius*.57f,.5f+i*.54f,t.z,
                            t.radius*.97f,.036f+.013f*i,t.radius*1.72f,t.yaw+i*33,false);
                    }
                }
                else
                {
                    for(int i=0;i<2;i++)
                    {
                        var angle=Turn(t.yaw+i*135)*Quaternion.Euler(0,0,48);
                        WoodlandPiece(crownRoot,"Snag branches",trunk,dead,new Vector3(0,t.height*.51f+i*.42f,0),
                            new Vector3(t.radius*.48f,t.height*.37f,t.radius*.48f),angle);
                    }
                }
                reedwaterCanopies.Add((t,crownRoot.gameObject));
                if(t.type!=2)RecordWoodlandPlant(crownRoot,t.seed,false);
                if(Reedwater.TrailGap(t.x,t.z)>2.2f)
                    Piece("Leaf duff",round,leaf,t.x,-.083f,t.z,R(.68f,1.84f),1,R(.8f,1.94f),R(0,360),false);
            }
            for(int i=0;i<148;i++)
            {
                float x=R(-147,-116),z=R(42,87);
                if(Foxglove.Clearing(x,z) || County.StreetDistance(x,z)<4.5f || Reedwater.TrailGap(x,z)<1.35f || Reedwater.Shore(x,z)<1.04f ||
                    Mathf.Abs(x-Reedwater.CabinX)<5.8f && Mathf.Abs(z-Reedwater.CabinZ)<7.1f)continue;
                float f=R(.42f,1.1f);
                Piece("Fern bank",blades,i%5==0?reed[0]:fern,x,-.084f,z,f,f*.76f,f,R(0,360),false);
            }
            for(int i=0;i<53;i++)
            {
                float a=i*6.283185f/53, r=R(.93f,1.128f)*Reedwater.ShoreShape(a);
                float x=Reedwater.X+Mathf.Cos(a)*Reedwater.RX*r,z=Reedwater.Z+Mathf.Sin(a)*Reedwater.RZ*r;
                if(Reedwater.TrailGap(x,z)<1.42f || Mathf.Abs(z-Reedwater.Z)<1.44f && x>Reedwater.PierStart)continue;
                float f=R(.45f,1.22f);
                Piece("Shore rushes",blades,reed[i%3],x,-.071f,z,f,f,f,R(0,360),false);
                RecordWoodlandPlant(reedwaterRoot.GetChild(reedwaterRoot.childCount-1),i*73+14,true);
                if(i%3==0)Piece("Bank stones",stone,rock[i%3],x+.32f,-.092f,z,R(.29f,.69f),R(.16f,.43f),R(.23f,.54f),R(0,360));
            }
            for(int i=0;i<22;i++)
            {
                float a=R(0,6.28318f);float r=R(.52f,.89f)*Reedwater.ShoreShape(a);
                float x=Reedwater.X+Mathf.Cos(a)*Reedwater.RX*r,z=Reedwater.Z+Mathf.Sin(a)*Reedwater.RZ*r;
                if(Reedwater.Pier(x,z))continue;
                Piece("Floating lily leaf",round,lily,x,-.052f,z,R(.14f,.32f),1,R(.11f,.30f),R(0,360),false);
            }
            for(int i=0;i<20;i++)
            {
                float x=Reedwater.X+R(-6.25f,6.25f),z=Reedwater.Z+R(-4.3f,4.3f);
                if(Reedwater.Pier(x,z) || Reedwater.Shore(x,z)>.80f)continue;
                float f=R(.42f,1.47f);
                Piece("Soft pond ripple",ring,reedwaterRipple,x,-.056f,z,f,1,f,R(-25,25),false);
                reedwaterWaves.Add((reedwaterRoot.GetChild(reedwaterRoot.childCount-1),x,z,R(0,6.28f)));
            }
            float start=Reedwater.PierStart,end=Reedwater.PierEnd;
            for(float x=start+.145f;x<=end;x+=.285f)
            {
                Piece("Boardwalk weathered slat",block,boardwalk[rng.Next(boardwalk.Length)],x,.008f+R(-.006f,.008f),Reedwater.Z,
                    .273f,.093f,Reedwater.PierHalf*2.04f,R(-.8f,.8f));
            }
            foreach(int side in new[]{-1,1})
            {
                float z=Reedwater.Z+side*(Reedwater.PierHalf-.19f);
                Piece("Pier stringer",block,wood[0],(start+end)*.5f,-.104f,z,end-start,.144f,.17f);
                for(float x=start+.26f;x<end;x+=1.25f)
                    Piece("Pier pile",trunk,wood[0],x,-.19f,z,.105f,R(.35f,.52f),.105f,R(0,360));
            }
            Piece("Boardwalk end crossbeam",block,wood[1],start+.27f,.13f,Reedwater.Z,.15f,.15f,Reedwater.PierHalf*2.10f);

            TextMesh Sign(string name,string caption,float x,float z,float width)
            {
                Piece(name+" post",block,wood[0],x,.78f,z,.105f,1.75f,.12f);
                Piece(name+" board",block,wood[0],x,1.62f,z,width,.36f,.095f);
                var text=new GameObject(name).AddComponent<TextMesh>();text.transform.SetParent(reedwaterRoot,false);
                text.transform.localPosition=new Vector3(x,1.63f,z-.054f);text.transform.localRotation=Quaternion.Euler(0,0,0);
                text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.fontSize=49;text.characterSize=.079f;
                text.color=Tint(0xcdc5a2);text.text=caption;text.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;return text;
            }
            Sign("Alderbreak trail sign","ALDERBREAK TRAIL", -112.3f,70.95f,2.74f);
            Sign("Reedwater Pond sign","REEDWATER POND",-125.15f,64.42f,2.46f);
            reedwaterGauge=Sign("Reedwater water level gauge","NORMAL WATER",-124.9f,61.45f,2.28f);
            Sign("Ranger cabin sign","RANGER CABIN",-126.52f,73.44f,2.25f);

            BuildBirchLitter();BuildForestGoods();BuildWildBerryPatches();BuildFoxglove();reedwaterRoot.gameObject.SetActive(false);
        }
        void ReedwaterScene(float daylight)
        {
            if(!reedwaterRoot)return;
            bool show=game.level==0 && game.Range(Reedwater.X,Reedwater.Z)<53;
            if(reedwaterRoot.gameObject.activeSelf!=show)reedwaterRoot.gameObject.SetActive(show);
            if(!show){UpdateWoodlandWeather(false);return;}
            float waterScale=game.PondWaterline/.993f;
            void ScaleShore(Transform shore)
            {
                if(!shore)return;
                shore.localScale=new Vector3(waterScale,1,waterScale);
                shore.localPosition=new Vector3(Reedwater.X*(1-waterScale),0,Reedwater.Z*(1-waterScale));
            }
            ScaleShore(reedwaterWetFringe);ScaleShore(reedwaterShallowShelf);
            if(reedwaterGauge&&reedwaterGauge.text!=game.PondLevelLabel.ToUpperInvariant())reedwaterGauge.text=game.PondLevelLabel.ToUpperInvariant();
            UpdateForestGoods();UpdateWildBerryPatches();UpdateFoxglove();
            foreach(var (tree,crown) in reedwaterCanopies)
            {
                bool visible=game.Range(tree.x,tree.z)>WoodlandNaturalAppearance.HideDistance;
                if(crown.activeSelf!=visible)crown.SetActive(visible);
            }
            UpdateSeasonalBirch();
            UpdateBirchLitter();
            UpdateNaturalWoodlandLods();
            UpdateWoodlandWeather(true);
            bool still=economy||prefs.quietCamera;
            if(reedwaterWater.IsKeywordEnabled("_NORMALMAP"))
            {
                // URP Lit samples its normal using the shared transformed base
                // UV. Wrap time to keep offsets bounded in long sessions.
                var offset=still?Vector2.zero:new Vector2(Mathf.Repeat(clock*.016f,1),Mathf.Repeat(clock*.009f,1));
                reedwaterWater.SetTextureOffset("_BaseMap",offset);
                reedwaterWater.SetFloat("_BumpScale",game.Raining?.65f:.38f);
                reedwaterWater.SetFloat("_Smoothness",game.Raining?.69f:.86f);
            }
            if(still)
            {
                foreach(var (wave,x,z,phase) in reedwaterWaves)wave.localPosition=new Vector3(x,wave.localPosition.y,z);
                reedwaterWater.color=Color.Lerp(Tint(0x243b48),Tint(0x376568),daylight);
                reedwaterRipple.color=Color.Lerp(Tint(0x3d5d65),Tint(0x76a19a),daylight*.85f);
                return;
            }
            foreach(var (wave,x,z,phase) in reedwaterWaves)
            {
                var at=wave.localPosition;at.x=x+.15f*Mathf.Sin(clock*.29f+phase);at.z=z+.10f*Mathf.Cos(clock*.39f+phase);
                wave.localPosition=at;
            }
            var water=Color.Lerp(Tint(0x243b48),Tint(0x376568),daylight);
            reedwaterWater.color=Color.Lerp(water,Tint(0x55716b),.035f*(1+Mathf.Sin(clock*.82f)));
            reedwaterRipple.color=Color.Lerp(Tint(0x3d5d65),Tint(0x76a19a),daylight*.85f);
        }
        void FreeReedwater()
        {
            foreach(var m in reedwaterMeshes)if(m)Destroy(m);
            foreach(var m in reedwaterMaterials)if(m)Destroy(m);
        }
    }
}

