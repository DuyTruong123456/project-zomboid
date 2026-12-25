using UnityEngine;
namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        readonly Material[] tileFinish=new Material[5];
        Material TiledFloor(int i)
        {
            bool hospital=i==0;
            if(tileFinish[i])return tileFinish[i];
            var m=tileFinish[i]=new Material(surface);
            var texture=new Texture2D(256,256,TextureFormat.RGBA32,true);
            Color baseColor=Tint(hospital?0xb6c6bd:0xbdac8f),stripe=Tint(hospital?0x417a7f:0x8e4434);
            var pixels=new Color32[65536];var rng=new System.Random(44);
            for(int k=0;k<pixels.Length;k++)
            {
                int x=k%256,y=k/256;
                Color c=hospital?(x>114 && x<143 || y>24 && y<31?stripe:baseColor):((x/32+y/32)%2==0?baseColor:stripe);
                if(i>=2)
                {
                    bool edge=x<14 || x>241 || y<14 || y>241;
                    bool lane=x>113 && x<142;
                    c=Tint(i==2?(edge?0x417063:0xcab78e):i==3?(lane?0xac8648:0x838d8d):
                        (edge?0x25474a:lane?0xc39766:0xcebda9));
                }
                if(x%16==0 || y%16==0)c*=.71f;
                float scuff=Mathf.PerlinNoise(x*.042f,y*.052f);
                pixels[k]=c*(.54f+.52f*scuff+.12f*(float)rng.NextDouble());
            }
            texture.SetPixels32(pixels);texture.Apply(true,true);
            m.mainTexture=texture;m.SetFloat("_Smoothness",.26f);return m;
        }
        // Real circuit state, not a fictitious patient waveform. A powered
        // abandoned monitor shows muted standby; a blackout makes it dark.
        void UpdateClinicalDisplays(Chunk c)
        {
            if(c.clinicalDisplays.Count==0)return;
            bool powered=c.parcel.Power;
            if(c.clinicalPower==powered)return;
            c.clinicalPower=powered;
            var block=new MaterialPropertyBlock();
            foreach(var binding in c.clinicalDisplays)
            {
                if(!binding.renderer)continue;
                binding.renderer.GetPropertyBlock(block,binding.index);
                block.SetColor("_BaseColor",powered?Tint(0x3c645b):Tint(0x182222));
                block.SetColor("_EmissionColor",powered?new Color(.065f,.18f,.11f):Color.black);
                binding.renderer.SetPropertyBlock(block,binding.index);block.Clear();
            }
        }
        // Only the fitted ward cabinet gets these small original identifying marks.
        // Keep them on the pooled body and destroy them on chunk retirement.
        Transform WardMedicineLabel(Transform body,int side)
        {
            var label=new GameObject("Ward Rx identity").AddComponent<TextMesh>();
            label.transform.SetParent(body,false);
            label.transform.localPosition=new Vector3(side*.446f,1.17f,.09f);
            label.transform.localRotation=Quaternion.Euler(0,-side*90,0);
            label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.GetComponent<MeshRenderer>().sharedMaterial=label.font.material;
            label.fontSize=56;label.fontStyle=FontStyle.Bold;label.characterSize=.024f;label.text="RX";label.color=Tint(0x304b4b);
            return label.transform;
        }
        void UpdateWardMedicineStatus(Prop p)
        {
            if(!p.wardStatus)return;
            int state=!p.o.house.Power?0:p.o.state.locked?1:2;
            if(p.wardStatusState==state)return;
            p.wardStatusState=state;
            var block=new MaterialPropertyBlock();p.wardStatus.GetPropertyBlock(block,p.wardStatusIndex);
            // This is cabinet access only, not an all-clear signal. The
            // existing real alarm circuit/isolator remains authoritative.
            block.SetColor("_BaseColor",Tint(state==0?0x303b3c:state==1?0xb69a43:0xb2c9c0));
            block.SetColor("_EmissionColor",state==0?Color.black:state==1?new Color(.16f,.09f,.015f):new Color(.07f,.10f,.09f));
            p.wardStatus.SetPropertyBlock(block,p.wardStatusIndex);
        }
        void ClinicalSign(Chunk c,Transform root,string title,float x,float atY,float z,float width,bool outside=false,int color=0x315b61,bool rearFacing=false,float yaw=0)
        {
            if(string.IsNullOrEmpty(title))return;
            var plaque=Structure(root,new Vector3(x,atY,z),new Vector3(width,.34f,.08f),color);
            plaque.name="Clinical plaque / "+title;
            var label=new GameObject(title).AddComponent<TextMesh>();label.transform.SetParent(root,false);
            var orientation=Quaternion.Euler(0,rearFacing?180:yaw,0);
            plaque.localRotation=orientation;label.transform.localRotation=orientation;
            label.transform.localPosition=new Vector3(x,atY,z)+orientation*Vector3.back*.052f;
            label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.GetComponent<MeshRenderer>().sharedMaterial=label.font.material;
            label.fontSize=56;label.fontStyle=FontStyle.Bold;label.characterSize=Mathf.Min(.058f,width/(title.Length*4.9f));
            label.text=title;label.color=Tint(0xe9eade);
            var list=outside?c.facade:c.indoor;list.Add(plaque);list.Add(label.transform);
        }
        // A distinct main walk-in canopy only. It uses the real existing
        // ground floor breaker and a single bounded exterior point light.
        // No new circuit, movement obstacle, accessibility gate or item.
        sealed class MercyEntryRig
        {
            public Transform canopy,apron;
            public Mesh apronMesh;
            public Renderer diffuser;
            public int index;
            public Light light;
            public bool? active;
        }
        void DressMercyEntry(Chunk c,Transform canopy)
        {
            var h=c.parcel;
            if(h.id!=Parcel.Mercy||h.Find(Fixture.Door)==null||!canopy)return;
            var rig=c.mercyEntry=new MercyEntryRig{canopy=canopy};
            foreach(var renderer in canopy.GetComponentsInChildren<Renderer>(true))
            {
                var mats=renderer.sharedMaterials;
                for(int j=0;j<mats.Length;j++)if(mats[j].name=="MercyEntryDiffuser"){rig.diffuser=renderer;rig.index=j;break;}
                if(rig.diffuser)break;
            }
            if(rig.diffuser)
            {
                // All three fixtures share a restrained downward wash. A
                // point light shone through the opaque roof in the actual night
                // capture; the directed beam keeps the streetlight independent.
                rig.light=Bulb("Mercy walk-in canopy courtesy light",canopy.position+Vector3.down*.028f+Vector3.back*.28f,Tint(0xd0e8e5),3.8f,0);
                rig.light.type=LightType.Spot;rig.light.spotAngle=82;rig.light.innerSpotAngle=54;
                rig.light.transform.rotation=Quaternion.LookRotation(new Vector3(0,-1,.20f));
                rig.light.enabled=false;
            }
            // Sign uses the actual original inset on FBX; no second floating
            // plaque. Adjust exact face-plane after validated Blender bounds.
            var text=new GameObject("WALK-IN").AddComponent<TextMesh>();
            text.transform.SetParent(c.details,false);
            text.transform.localPosition=new Vector3(0,2.51f,-h.d-1.553f);
            text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
            text.fontSize=56;text.fontStyle=FontStyle.Bold;text.characterSize=.041f;
            text.text="WALK-IN";text.color=Tint(0x304b4b);
            c.facade.Add(text.transform);
            DressMercyArrivalApproach(c,rig);
            UpdateMercyEntry(c);
        }
        // Original render-only walk-in approach and service-window identity.
        // The real existing door/window, stairs, routes, stocks and save IDs
        // remain authoritative. Build one three-material mesh, not prop spam.
        void DressMercyArrivalApproach(Chunk c,MercyEntryRig rig)
        {
            var h=c.parcel;var entry=h.Find(Fixture.Door);var rear=h.Find(Fixture.Window);
            if(entry==null||rear==null)return;
            // Road ends at its original sidewalk edge. Derive safe apron
            // bounds from actual current parcel and road coordinates, not a
            // decorative slab projected into the carriageway.
            float road=float.NegativeInfinity;
            foreach(var z in County.RoadsZ)if(z<entry.Z&&z>road)road=z;
            float sidewalk=road+County.StreetHalfWidth+.025f,end=entry.Z-.16f;
            if(end-sidewalk<.65f||end-sidewalk>5.5f)return;
            float half=1.51f,cx=entry.X;
            if(cx-half<h.x-h.w+.15f||cx+half>h.x+h.w-.15f)return;
            foreach(float x in new[]{cx-half,cx+half})
                foreach(float z in new[]{sidewalk,end})
                    if(County.StreetDistance(x,z)<County.StreetHalfWidth)return;
            var vertices=new System.Collections.Generic.List<Vector3>();
            var uv=new System.Collections.Generic.List<Vector2>();
            var normals=new System.Collections.Generic.List<Vector3>();
            var indices=new System.Collections.Generic.List<int>[] {new(),new(),new()};
            // Surface y follows known outdoor grade, not player-level
            // Footing/Elevation (chunk may be spawned from upstairs).
            const float y=-.082f;
            void Quad(float x1,float z1,float x2,float z2,float yAt,int layer)
            {
                if(x2<=x1||z2<=z1)return;
                int i=vertices.Count;
                foreach(var p in new[]{new Vector3(x1-h.x,yAt,z1-h.z),new Vector3(x1-h.x,yAt,z2-h.z),
                    new Vector3(x2-h.x,yAt,z1-h.z),new Vector3(x2-h.x,yAt,z2-h.z)})
                {
                    vertices.Add(p);normals.Add(Vector3.up);uv.Add(new Vector2(p.x*.48f,p.z*.48f));
                }
                indices[layer].AddRange(new[]{i,i+1,i+2,i+2,i+1,i+3});
            }
            // Slightly staggered casting joints, washed concrete in three
            // long bays, with interrupted queue-line paint rather than a
            // pristine glowing marker. All are visually flat.
            Quad(cx-half,sidewalk,cx+half,end,y,0);
            float length=end-sidewalk;
            foreach(float t in new[]{.33f,.69f})
            {
                float seam=sidewalk+t*length;
                Quad(cx-half+.025f,seam-.009f,cx+half-.035f,seam+.009f,y+.003f,1);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=cx+1.12f*side;
                for(int i=0;i<5;i++)
                {
                    float z=sidewalk+(.08f+i*.19f)*length;
                    float seg=.095f*length*(i==3&&side<0?.52f:1f);
                    Quad(x-.041f,z,x+.041f,z+seg,y+.005f,2);
                }
            }
            // Interrupted transverse waiting marks at actual public approach;
            // they stop short of the central two-metre accessible passage.
            foreach(float sx in new[]{-1f,1f})
            {
                float x=cx+sx*1.28f;
                Quad(x-.105f,sidewalk+.22f*length,x+.105f,sidewalk+.235f*length,y+.005f,2);
            }
            // The fixed isometric cutaway hides north-facing wall signage
            // during actual rear approach. A painted maintenance landing
            // on the real window's outside ground conveys function even
            // when the wall is clipped. Reuse the existing mesh/materials.
            float ax=rear.X-1.20f,bx=rear.X+1.20f,az=rear.Z+.18f,bz=rear.Z+2.60f;
            bool rearClear=true;
            foreach(float x in new[]{ax,bx})foreach(float z in new[]{az,bz})
                if(County.StreetDistance(x,z)<County.StreetHalfWidth)rearClear=false;
            foreach(var parcel in game.parcels)
                if(parcel!=h&&parcel.Level==0&&ax<parcel.x+parcel.w&&bx>parcel.x-parcel.w&&
                   az<parcel.z+parcel.d&&bz>parcel.z-parcel.d){rearClear=false;break;}
            if(rearClear)
            {
                Quad(ax,az,bx,bz,y,0);
                Quad(ax+.025f,az+1.10f,bx-.025f,az+1.118f,y+.003f,1);
                // Original simple 3x5 stencil geometry, not a billboard or
                // glowing objective. The layout is readable from above.
                string[] letters={"111101111001111","111100110100111","110101110101101","101101101101010",
                    "111010010010111","111100100100111","111100110100111"};
                const float dot=.068f;float x0=rear.X-letters.Length*dot*2;
                float z0=az+1.52f;
                for(int glyph=0;glyph<letters.Length;glyph++)for(int row=0;row<5;row++)for(int col=0;col<3;col++)
                {
                    if(letters[glyph][row*3+col]!='1')continue;
                    float px=x0+(glyph*4+col)*dot,pz=z0+(4-row)*dot;
                    Quad(px,pz,px+dot*.86f,pz+dot*.86f,y+.005f,2);
                }
                // Two quiet, interrupted edge stripes at the real window,
                // leaving the center approach unobstructed.
                foreach(float x in new[]{ax+.12f,bx-.12f})
                    for(int k=0;k<3;k++)
                    {
                        float z=az+.10f+k*.34f;
                        Quad(x-.032f,z,x+.032f,z+.21f,y+.005f,2);
                    }
            }
            // Draw a worn maintenance walk around the east wall to the public
            // sidewalk. It joins the actual service landing, does not cross
            // hospital rooms, and is never a promise that the route is safe.
            bool OutsideRect(float x1,float z1,float x2,float z2)
            {
                if(x2<=x1||z2<=z1)return false;
                foreach(var lane in County.RoadsX)if(x1<lane+County.StreetHalfWidth&&x2>lane-County.StreetHalfWidth)return false;
                foreach(var lane in County.RoadsZ)if(z1<lane+County.StreetHalfWidth&&z2>lane-County.StreetHalfWidth)return false;
                foreach(var parcel in game.parcels)
                    if(parcel.Level==0&&x1<parcel.x+parcel.w+.10f&&x2>parcel.x-parcel.w-.10f&&
                      z1<parcel.z+parcel.d+.10f&&z2>parcel.z-parcel.d-.10f)return false;
                return true;
            }
            float east=h.x+h.w+.66f,eastEdge=east+1.32f,back=rear.Z+1.40f,backEdge=back+1.20f;
            if(rearClear&&OutsideRect(bx,back,eastEdge,backEdge)&&OutsideRect(east,sidewalk,eastEdge,back))
            {
                Quad(bx,back,eastEdge,backEdge,y,0);
                Quad(east,sidewalk,eastEdge,back,y,0);
                // Construction seams are ordinary environmental geometry,
                // not quest markers. Cracked joints fade near the rear yard.
                for(float seam=sidewalk+1.45f;seam<back-.1f;seam+=1.55f)
                    Quad(east+.025f,seam-.012f,eastEdge-.04f,seam+.012f,y+.003f,1);
                for(float seam=bx+1.4f;seam<eastEdge-.15f;seam+=1.55f)
                    Quad(seam-.009f,back+.025f,seam+.009f,backEdge-.03f,y+.003f,1);
                for(int k=0;k<4;k++)
                {
                    float z=sidewalk+.20f+k*.48f;
                    Quad(east+.10f,z,east+.15f,z+.28f,y+.005f,2);
                }
            }
            rig.apron=new GameObject("Mercy original walk-in apron").transform;
            rig.apron.position=new Vector3(h.x,h.Elevation,h.z);
            rig.apronMesh=new Mesh{name="Mercy textured concrete approach and worn painted queue"};
            rig.apronMesh.SetVertices(vertices);rig.apronMesh.SetNormals(normals);rig.apronMesh.SetUVs(0,uv);
            rig.apronMesh.subMeshCount=indices.Length;
            for(int i=0;i<indices.Length;i++)rig.apronMesh.SetTriangles(indices[i],i);
            rig.apronMesh.RecalculateBounds();
            rig.apron.gameObject.AddComponent<MeshFilter>().sharedMesh=rig.apronMesh;
            var renderer=rig.apron.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=new[]{art.MercyApproachFinish,Enamel(0x77756d),Enamel(0xb2a476)};
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            // A real service-yard window, not a fictitious emergency door.
            // Sign is fixed to original rear wall; no sign marks a route safe.
            float rearX=rear.X-h.x;
            float signX=rearX>0?Mathf.Max(-h.w+1.25f,rearX-2.35f):Mathf.Min(h.w-1.25f,rearX+2.35f);
            if(Mathf.Abs(signX-rearX)>1.6f)
                ClinicalSign(c,c.details,"SERVICE WINDOW",signX,2.18f,h.d+.12f,1.88f,true,0x526965,true);
        }
        void UpdateMercyEntry(Chunk c)
        {
            var rig=c.mercyEntry;if(rig==null||!rig.diffuser)return;
            bool active=c.parcel.Power&&(game.Night||game.Dusk)&&rig.canopy.gameObject.activeInHierarchy;
            if(rig.light)
            {
                rig.light.enabled=active&&game.Range(rig.canopy.position.x,rig.canopy.position.z)<10;
                rig.light.intensity=rig.light.enabled?1.45f:0;
            }
            if(rig.active==active)return;
            rig.active=active;
            var block=new MaterialPropertyBlock();rig.diffuser.GetPropertyBlock(block,rig.index);
            block.SetColor("_BaseColor",Tint(active?0xd4eee9:0x4d615f));
            block.SetColor("_EmissionColor",active?new Color(.20f,.34f,.31f):Color.black);
            rig.diffuser.SetPropertyBlock(block,rig.index);
        }
        void ReleaseMercyEntry(Chunk c)
        {
            var rig=c.mercyEntry;if(rig==null)return;
            if(rig.diffuser)rig.diffuser.SetPropertyBlock(null,rig.index);
            if(rig.light)Destroy(rig.light.gameObject);
            if(rig.apron)Destroy(rig.apron.gameObject);
            if(rig.apronMesh)Destroy(rig.apronMesh);
            c.mercyEntry=null;
        }
        void DressMedicalStores(Chunk c)
        {
            var h=c.parcel;var root=c.details=new GameObject("Medical stores wayfinding").transform;
            root.position=new Vector3(h.x,h.Elevation,h.z);
            ClinicalSign(c,root,MedicalCampusAppearance.ExteriorName(h.id),0,2.81f,-h.d-.17f,4.65f,true,0x455b59);
            ClinicalSign(c,root,MedicalCampusAppearance.FrontLabel(h.id),-2.1f,2.05f,-h.d+1.45f,2.35f,false,0x455b59);
            ClinicalSign(c,root,MedicalCampusAppearance.RearLabel(h.id),2.0f,2.05f,h.d-.18f,3.05f,false,0x455b59);
        }
        sealed class ClinicalLampRig
        {
            public Transform root;
            public Renderer renderer;
            public int index,seed,wall=-1;
            public PublicLightStyle style;
            public Light light;
            public float last=-1;
        }
        // Cool institutional lighting uses the actual parcel circuit and revealed
        // room. Only the nearest enabled fixture gets a real point light.
        void UpdateClinicalLighting(Chunk c,bool inside)
        {
            if(c.clinicalLamps.Count==0)return;
            bool powered=c.parcel.Power;ClinicalLampRig nearest=null;float best=8;
            if(powered&&inside)foreach(var rig in c.clinicalLamps)
            {
                if(!rig.root||!rig.root.gameObject.activeInHierarchy||
                    !game.Revealed(c.parcel,rig.root.position.x,rig.root.position.z))continue;
                float distance=game.Range(rig.root.position.x,rig.root.position.z);
                if(distance<best){best=distance;nearest=rig;}
            }
            foreach(var rig in c.clinicalLamps)
            {
                bool lit=powered&&inside&&rig.root&&rig.root.gameObject.activeInHierarchy;
                // One damaged fixture in some locations has modest continuous
                // flicker, never a rapid strobe. Respect existing accessibility.
                float intensity=lit?1:0;
                if(lit&&rig.seed%5==1&&prefs.flash>0&&!prefs.quietCamera&&!economy)
                    intensity=1-.12f*Mathf.Clamp01(prefs.flash)*(.5f+.5f*Mathf.Sin(clock*1.7f+rig.seed));
                rig.light.enabled=rig==nearest;
                bool warm=rig.style==PublicLightStyle.Theatre;
                float brightness=rig.style switch {PublicLightStyle.Theatre=>.54f,PublicLightStyle.Utility=>.72f,PublicLightStyle.Shop=>.90f,_=>1f};
                rig.light.intensity=(game.Night?3.2f:1.35f)*intensity*brightness;
                // A cutaway wall is a camera convention, not a power failure.
                // Keep the actual light contribution but never float its housing.
                if(rig.wall>=0&&c.walls[rig.wall].position.y<c.parcel.Elevation-.04f)
                    rig.root.gameObject.SetActive(false);
                if(Mathf.Abs(rig.last-intensity)<.018f)continue;
                rig.last=intensity;
                var block=new MaterialPropertyBlock();rig.renderer.GetPropertyBlock(block,rig.index);
                block.SetColor("_BaseColor",Color.Lerp(Tint(warm?0x786d58:0x667776),Tint(warm?0xffe3af:0xd7eee9),intensity));
                block.SetColor("_EmissionColor",(warm?new Color(.46f,.29f,.13f):new Color(.24f,.43f,.41f))*intensity);
                rig.renderer.SetPropertyBlock(block,rig.index);
            }
        }
        void DressPublicLighting(Chunk c)
        {
            if(!c.detailed)return;
            var h=c.parcel;
            foreach(var mount in PublicLightingPlan.Layout(h))
            {
                var t=Rent(PublicLightingPlan.Model(mount.style),new Vector3(mount.x,h.Elevation+2.13f,mount.z),mount.yaw);
                c.models.Add(t);c.indoor.Add(t);
                bool warm=mount.style==PublicLightStyle.Theatre;
                foreach(var renderer in t.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=renderer.sharedMaterials;
                    for(int index=0;index<mats.Length;index++)if(mats[index].name==(warm?"PublicLightWarm":"PublicLightDiffuser"))
                    {
                        var lamp=Bulb("Public wall luminaire",t.position+t.forward*.31f+Vector3.down*.09f,
                            Tint(warm?0xffd09c:0xd4efea),warm?4.2f:5.6f,0);
                        lamp.enabled=false;
                        c.clinicalLamps.Add(new ClinicalLampRig{root=t,renderer=renderer,index=index,light=lamp,seed=mount.seed,style=mount.style,wall=mount.wall});
                    }
                }
            }
        }
        void DressLandmark(Chunk c)
        {
            var h=c.parcel;bool hospital=h.id!=Parcel.Market;
            float y=h.Level==0?.062f:2.862f;
            var floor=VisualMesh("Quad");
            floor.name=h.name+" tile";
            c.tiles=floor.transform;c.tiles.SetPositionAndRotation(new Vector3(h.x,y,h.z),Quaternion.Euler(90,0,0));
            c.tiles.localScale=new Vector3(h.w*2-.19f,h.d*2-.19f,1);
            
            floor.GetComponent<Renderer>().sharedMaterial=MedicalCampusAppearance.StaffFinish(h.id)?art.ClinicalDispensingFloor:TiledFloor(hospital?0:1);
            Transform Detail(string name,float a,float b,float lift,float angle,float width,float height,float depth)
            {
                var at=new Vector3(h.x+a,y+lift,h.z+b);
                var t=Rent(name,at,angle);
                var bounds=t.GetComponentInChildren<Renderer>().bounds;
                foreach(var renderer in t.GetComponentsInChildren<Renderer>())bounds.Encapsulate(renderer.bounds);
                float sx=width/Mathf.Max(.001f,bounds.size.x),sz=depth/Mathf.Max(.001f,bounds.size.z);
                t.localScale=new Vector3(angle%180==0?sx:sz,height/Mathf.Max(.001f,bounds.size.y),angle%180==0?sz:sx);
                bounds=t.GetComponentInChildren<Renderer>().bounds;
                foreach(var renderer in t.GetComponentsInChildren<Renderer>())bounds.Encapsulate(renderer.bounds);
                t.position+=at-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                c.models.Add(t);c.indoor.Add(t);return t;
            }
            if(hospital)
            {
                // Actual wayfinding is attached to this streamed floor. The
                // existing entrance, ward and pharmacy directions remain true.
                var root=c.details=new GameObject("Mercy clinical wayfinding").transform;
                root.position=new Vector3(h.x,h.Elevation,h.z);c.tiles.SetParent(root,true);
                int plaque=MedicalCampusAppearance.StaffFinish(h.id)?0x536d69:0x315b61;
                if(h.Level==0)ClinicalSign(c,root,MedicalCampusAppearance.ExteriorName(h.id),0,3.18f,-h.d-.20f,5.15f,true,plaque);
                if(h.id==Parcel.Mercy)
                {
                    // Wayfinding at actual openings, not additional doors or
                    // imaginary ambulance access. Keep all plaques wall-mounted.
                    var entry=h.Find(Fixture.Door);var rear=h.Find(Fixture.Window);
                    // The front walk-in text is now mounted directly on the original dedicated canopy sign field.
                    if(rear!=null)ClinicalSign(c,root,"WARD WINDOWS",h.w+.20f,1.94f,h.d-1.4f,2.2f,true,0x455b59,false,-90);
                }
                ClinicalSign(c,root,MedicalCampusAppearance.FrontLabel(h.id),-2.40f,2.13f,h.Divider-h.z-.15f,2.75f,false,plaque);
                ClinicalSign(c,root,MedicalCampusAppearance.RearLabel(h.id),2.22f,2.13f,h.Divider-h.z-.15f,3.28f,false,plaque);
                for(int room=0;room<2;room++)
                {
                    float divide=h.Divider-h.z,along=room==0?(-h.d+divide)*.5f:(h.d+divide)*.5f;
                    var fitting=Detail("MedicalFluorescent",-h.w+.16f,along,2.17f,90,.178f,.126f,.92f);
                    foreach(var renderer in fitting.GetComponentsInChildren<Renderer>(true))
                    {
                        var mats=renderer.sharedMaterials;
                        for(int index=0;index<mats.Length;index++)if(mats[index].name=="MedicalLampDiffuser")
                        {
                            var lamp=Bulb("Clinical wall luminaire",fitting.position+Vector3.right*.20f+Vector3.down*.05f,Tint(0xcdeff0),5.6f,0);
                            lamp.enabled=false;
                            c.clinicalLamps.Add(new ClinicalLampRig{root=fitting,renderer=renderer,index=index,light=lamp,seed=h.id*2+room});
                        }
                    }
                }
                foreach(var o in h.items)
                {
                    if(o.kind==Fixture.Bed&&MedicalCampusAppearance.PatientBay(h.id))
                    {
                        // Actual wall service rail and monitor above the real bed head.
                        // Both are mounted high against the west wall; no aisle object,
                        // new collider, fabricated patient data or gameplay device.
                        Detail("MedicalHeadwall",-h.w+.17f,o.Z-h.z,1.19f,90,.16f,.28f,1.14f);
                        var monitor=Detail("MedicalPatientMonitor",-h.w+.26f,o.Z-h.z,1.57f,90,.22f,.35f,.49f);
                        foreach(var renderer in monitor.GetComponentsInChildren<Renderer>(true))
                        {
                            var mats=renderer.sharedMaterials;
                            for(int i=0;i<mats.Length;i++)if(mats[i].name=="MedicalDisplay")c.clinicalDisplays.Add((renderer,i));
                        }
                    }
                    if(MedicalCampusAppearance.TheatreTable(o))
                    {
                        // Actual theatre table and suspended broad examination
                        // lens with mounting plate above cutaway head height.
                        var suspended=Detail("MedicalOperatingLight",o.X-h.x+.22f,o.Z-h.z,2.11f,0,1.12f,.57f,.68f);
                        foreach(var renderer in suspended.GetComponentsInChildren<Renderer>(true))
                        {
                            var mats=renderer.sharedMaterials;
                            for(int index=0;index<mats.Length;index++)if(mats[index].name=="MedicalLampDiffuser")
                            {
                                var lamp=Bulb("Clinical theatre overhead light",suspended.position+Vector3.left*.22f+Vector3.down*.05f,Tint(0xcdeff0),5.6f,0);
                                lamp.enabled=false;
                                c.clinicalLamps.Add(new ClinicalLampRig{root=suspended,renderer=renderer,index=index,light=lamp,seed=0});
                            }
                        }
                    }
                }
                if(h.id is Parcel.Mercy or Parcel.WardFloor)Detail("Cross",0,5.03f,1.25f,180,.9f,.9f,.1f);
                if(h.id==Parcel.Mercy)Detail("wheelchair_01",-4.16f,-.66f,.0f,90,.75f,1.06f,.88f);
                else if(h.id==Parcel.WardFloor)Detail("industrial_wall_lamp",2.2f,4.96f,1.9f,180,.78f,.26f,.16f);
            }
            else
            {
                foreach(int side in new[]{-1,1})
                {
                    float a=side*2.23f;
                    for(int j=0;j<3;j++)
                    {
                        Detail("Plank",a,.77f,1.04f+j*.41f,0,1.16f,.067f,.64f);
                        for(int k=0;k<4;k++)
                        {
                            if((j*3+k+side)%3==0)continue;
                            bool can=(k+j)%2==0;
                            Detail(can?"Beans":"Water",a-.43f+.27f*k,.71f,1.111f+j*.41f,k*90,.17f,can?.2f:.3f,.17f);
                        }
                    }
                    for(int k=-1;k<=1;k+=2)Detail("Plank",a+.55f*k,.77f,.87f,0,.07f,1.18f,.65f);
                }
                Detail("Monitor",2.3f,-1.89f,.85f,180,.54f,.4f,.18f);
                Detail("cardboard_box_01",1.72f,4.44f,.7f,90,.7f,.44f,.56f);
            }
        }
    }
}
