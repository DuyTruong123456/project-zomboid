using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Reusable gate for actual authored static art: compares source manifest,
// real imported geometry, and the same runtime material factory as the game.
public static class StaticArtValidation
{
    const string Models="Assets/_Project/Resources/Art/Models/";
    const string Manifests="Docs/ArtValidation";
    [Serializable] sealed class Manifest
    {
        public string asset,units,validation,fbx_sha256;
        public float[] dims,minimum,maximum;
        public int triangles,triangle_budget;
        public long fbx_bytes;
        public string[] materials,errors;
    }
    [Serializable] sealed class AssetResult
    {
        public string asset,path,sha256,validation;
        public float[] unity_dimensions,unity_minimum;
        public int imported_triangles,imported_vertices,triangle_budget;
        public string[] imported_materials,runtime_materials,errors,warnings;
    }
    [Serializable] sealed class Report
    {
        public string generated_utc,unity_version,validation;
        public int count,passed;
        public string[] global_errors;
        public AssetResult[] assets;
    }
    static readonly Dictionary<string,string> BaseMaps=new()
    {
        {"RailBallast","rail_ballast"},{"RailTie","wood_planks_dirt"},{"RailPaint","rusty_painted_metal"},
        {"RailDoor","rusty_painted_metal"},{"RailRust","rusty_painted_metal"},{"RailDark","rusty_painted_metal"},
        {"RailStencil","rusty_painted_metal"},{"RailSafety","rusty_painted_metal"},{"RailCargo","wood_planks_dirt"},
        {"MedicalLinen","medical_linen"},{"MedicalWallPaint","blue_plaster_weathered"},
        {"MedicalWallGuard","plastered_wall_02"},{"MedicalExteriorPanel","plastered_wall_02"},
        {"MedicalExteriorBase","cracked_concrete_02"},{"MedicalRoofSurface","worn_asphalt"},
        {"MedicalWorktop","plastered_wall_02"},{"PoliceStone","plastered_wall_02"},{"PoliceMasonry","painted_brick"},{"PolicePlinth","cracked_concrete_02"},{"PoliceWallPaint","plastered_wall_02"},{"FireRedPaint","rusty_painted_metal"},{"FireBrick","painted_brick"},{"FireConcrete","cracked_concrete_02"},{"FireInteriorPaint","plastered_wall_02"},{"CinemaFabric","denim_fabric"},{"CinemaCurtain","denim_fabric"},{"CinemaStone","plastered_wall_02"},{"AirportFabric","denim_fabric"},{"AirportWallPaint","plastered_wall_02"},{"AirportConcrete","cracked_concrete_02"}
    };
    static string Sha(string path)
    {
        using var algorithm=SHA256.Create();using var input=File.OpenRead(path);
        return BitConverter.ToString(algorithm.ComputeHash(input)).Replace("-","").ToLowerInvariant();
    }
    static float[] Vector(Vector3 v)=>new[]{v.x,v.y,v.z};
    static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    static bool Finite(Vector3 v)=>Finite(v.x)&&Finite(v.y)&&Finite(v.z);
    static void Check(bool ok,string why,List<string> errors){if(!ok)errors.Add(why);}
    [MenuItem("Greywood/Validate authored static art library")]
    public static void Validate()
    {
        var assets=new List<AssetResult>();var globals=new List<string>();
        var paths=Directory.GetFiles(Manifests,"*.json").OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        var declared=new HashSet<string>(StringComparer.Ordinal);
        var paint=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Settings/Paint.mat");
        if(!paint)globals.Add("Missing real game base surface");
        Type artType=typeof(Greywood.GameBootstrapper).Assembly.GetType("Greywood.ArtLibrary");
        var runtime=paint&&artType!=null?Activator.CreateInstance(artType,new object[]{paint}):null;
        var place=artType?.GetMethod("Place",BindingFlags.Public|BindingFlags.Instance);
        if(runtime==null||place==null)globals.Add("Cannot resolve original runtime art mapper");
        var transientMaterials=new HashSet<Material>();
        try
        {
            foreach(string manifestPath in paths)
            {
                var errors=new List<string>();var warnings=new List<string>();
                Manifest m=null;
                try{m=JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestPath));}
                catch(Exception e){errors.Add("Invalid manifest: "+e.Message);}
                if(m==null||string.IsNullOrWhiteSpace(m.asset)||!declared.Add(m.asset)||
                    m.asset!=Path.GetFileNameWithoutExtension(manifestPath)||m.asset!=Path.GetFileName(m.asset))
                {globals.Add("Invalid/duplicate manifest identity: "+manifestPath);continue;}
                var item=new AssetResult{asset=m.asset,path=Models+m.asset+".fbx",triangle_budget=m.triangle_budget};
                assets.Add(item);GameObject imported=null;Transform placed=null;
                void Capture(string log,string trace,LogType severity)
                {
                    if(severity==LogType.Warning)warnings.Add(log);
                    else if(severity==LogType.Error||severity==LogType.Assert||severity==LogType.Exception)errors.Add(log);
                }
                Application.logMessageReceived+=Capture;
                try
                {
                    Check(m.validation=="PASS"&&(m.errors==null||m.errors.Length==0),"Blender validation did not pass",errors);
                    Check(m.units=="metres"&&m.dims?.Length==3&&m.minimum?.Length==3&&m.maximum?.Length==3,"Invalid metric envelope",errors);
                    Check(m.materials!=null&&m.materials.Length>0,"No expected source material slots",errors);
                    if(!File.Exists(item.path)){errors.Add("Source FBX missing");continue;}
                    item.sha256=Sha(item.path);
                    Check(item.sha256==m.fbx_sha256&&new FileInfo(item.path).Length==m.fbx_bytes,"Source bytes differ from validated Blender export",errors);
                    AssetDatabase.ImportAsset(item.path,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
                    var importer=AssetImporter.GetAtPath(item.path) as ModelImporter;
                    Check(importer!=null&&!importer.importAnimation&&!importer.addCollider&&Mathf.Abs(importer.globalScale-1)<.0001f,"Unexpected static model import flags",errors);
                    var model=AssetDatabase.LoadAssetAtPath<GameObject>(item.path);
                    if(!model){errors.Add("Missing imported GameObject");continue;}
                    imported=Object.Instantiate(model);
                    var renderers=imported.GetComponentsInChildren<MeshRenderer>(true);
                    var mats=new HashSet<string>(StringComparer.Ordinal);var meshFilters=imported.GetComponentsInChildren<MeshFilter>(true);
                    Check(renderers.Length>0&&meshFilters.Length>0,"No static render geometry",errors);
                    Check(imported.GetComponentsInChildren<Collider>(true).Length==0,"Unexpected mesh/prefab collider",errors);
                    if(renderers.Length>0)
                    {
                        var bounds=renderers[0].bounds;
                        foreach(var r in renderers)
                        {
                            bounds.Encapsulate(r.bounds);
                            foreach(var material in r.sharedMaterials)
                                if(!material)errors.Add("Null imported material");else mats.Add(material.name);
                        }
                        item.unity_dimensions=Vector(bounds.size);item.unity_minimum=Vector(bounds.min);
                        Check(Finite(bounds.size)&&Finite(bounds.min),"Nonfinite imported envelope",errors);
                        if(m.dims?.Length==3)
                        {
                            Check(Mathf.Abs(bounds.size.x-m.dims[0])<.025f&&Mathf.Abs(bounds.size.y-m.dims[2])<.025f&&Mathf.Abs(bounds.size.z-m.dims[1])<.025f,"Unity import changed Blender dimensions/orientation",errors);
                            Check(Mathf.Abs(bounds.min.y)<.025f&&Mathf.Abs(bounds.center.x)<.04f&&Mathf.Abs(bounds.center.z)<.04f,"Incorrect imported floor/origin",errors);
                        }
                    }
                    foreach(var filter in meshFilters)
                    {
                        var mesh=filter.sharedMesh;
                        if(!mesh){errors.Add("Null imported mesh");continue;}
                        item.imported_vertices+=mesh.vertexCount;
                        Check(mesh.vertexCount>0&&Finite(mesh.bounds.size)&&mesh.HasVertexAttribute(VertexAttribute.Normal)&&mesh.HasVertexAttribute(VertexAttribute.TexCoord0),"Empty, invalid normal or missing UV import",errors);
                        for(int i=0;i<mesh.subMeshCount;i++)
                        {
                            Check(mesh.GetTopology(i)==MeshTopology.Triangles,"Unexpected non-triangle topology",errors);
                            item.imported_triangles+=(int)mesh.GetIndexCount(i)/3;
                        }
                    }
                    Check(item.imported_triangles>0&&item.imported_triangles<=m.triangle_budget&&item.imported_triangles==m.triangles,"Imported triangle count differs or exceeds approved bound",errors);
                    item.imported_materials=mats.OrderBy(x=>x).ToArray();
                    Check(m.materials!=null&&mats.SetEquals(m.materials),"Imported named material slots differ",errors);
                    if(runtime!=null&&place!=null)
                    {
                        placed=(Transform)place.Invoke(runtime,new object[]{m.asset,Vector3.zero,0f,1f,0});
                        var runtimeNames=new HashSet<string>(StringComparer.Ordinal);
                        foreach(var r in placed.GetComponentsInChildren<Renderer>(true))
                        foreach(var mat in r.sharedMaterials)
                        {
                            if(!mat){errors.Add("Missing runtime material");continue;}
                            if(!AssetDatabase.Contains(mat))transientMaterials.Add(mat);
                            runtimeNames.Add(mat.name);
                            Check(mat.shader&&mat.shader.isSupported&&mat.HasProperty("_BaseColor")&&mat.HasProperty("_Metallic")&&mat.HasProperty("_Smoothness"),"Unsupported runtime PBR shader: "+mat.name,errors);
                            if(BaseMaps.TryGetValue(mat.name,out var expected))
                            {
                                var normal=mat.name=="MedicalLinen"?"denim_fabric_N":expected+"_N";
                                Check(mat.GetTexture("_BaseMap")?.name==expected,"Missing/wrong runtime albedo: "+mat.name,errors);
                                Check(mat.GetTexture("_BumpMap")?.name==normal&&mat.IsKeywordEnabled("_NORMALMAP"),"Missing/wrong runtime normal: "+mat.name,errors);
                            }
                        }
                        item.runtime_materials=runtimeNames.OrderBy(x=>x).ToArray();
                        Check(m.materials!=null&&runtimeNames.SetEquals(m.materials),"Runtime material names differ",errors);
                        Check(placed.GetComponentsInChildren<Collider>(true).Length==0,"Unexpected runtime collider",errors);
                    }
                }
                catch(Exception e){errors.Add("Validation exception: "+(e.InnerException?.Message??e.Message));}
                finally
                {
                    Application.logMessageReceived-=Capture;
                    if(imported)Object.DestroyImmediate(imported);
                    if(placed)Object.DestroyImmediate(placed.gameObject);
                    item.errors=errors.Distinct().ToArray();item.warnings=warnings.Distinct().ToArray();
                    item.validation=item.errors.Length==0&&item.warnings.Length==0?"PASS":"FAIL";
                }
            }
            if(runtime!=null)
            {
                var floor=artType.GetProperty("ClinicalDispensingFloor")?.GetValue(runtime) as Material;
                if(floor)transientMaterials.Add(floor);
                Check(floor&&floor.GetTexture("_BaseMap")?.name=="medical_vinyl_sheet","Clinical vinyl runtime color map is missing or wrong",globals);
                Check(floor&&floor.GetTexture("_BumpMap")?.name=="medical_vinyl_sheet_N"&&floor.IsKeywordEnabled("_NORMALMAP"),"Clinical vinyl runtime normal is missing or wrong",globals);
                Check(floor&&Mathf.Abs(floor.GetFloat("_BumpScale")-.33f)<.001f&&floor.GetTextureScale("_BaseMap")==Vector2.one*4,"Clinical vinyl runtime relief or repeat differs",globals);
            }
        }
        finally{foreach(var mat in transientMaterials)if(mat)Object.DestroyImmediate(mat);}
        // Explicit pilot asset family must have a pre-export manifest. Legacy
        // unrelated assets are not silently marked as approved by this gate.
        foreach(var f in Directory.GetFiles(Models,"*.fbx"))
        {
            var name=Path.GetFileNameWithoutExtension(f);
            if((name.StartsWith("Medical",StringComparison.Ordinal)||name.StartsWith("Police",StringComparison.Ordinal)||name.StartsWith("Fire",StringComparison.Ordinal)||name.StartsWith("Cinema",StringComparison.Ordinal)||name.StartsWith("Airport",StringComparison.Ordinal)||name.StartsWith("WildBerr",StringComparison.Ordinal)||name.StartsWith("School",StringComparison.Ordinal)||name.StartsWith("Mall",StringComparison.Ordinal)||name.StartsWith("Fort",StringComparison.Ordinal)||name.StartsWith("Public",StringComparison.Ordinal)||name.StartsWith("Blackridge",StringComparison.Ordinal)||name.StartsWith("OverturnedWreck",StringComparison.Ordinal)||name is "DrawerMedicalReception" or "DrawerPoliceReception" or "DrawerSchoolDesk" or "DrawerMallElectronics" or "DrawerFortDesk" or "DrawerBlackridgeIntake")&&!declared.Contains(name))
                globals.Add("Clinical asset missing pre-export manifest: "+name);
        }
        int passed=assets.Count(x=>x.validation=="PASS");
        var report=new Report{generated_utc=DateTime.UtcNow.ToString("o"),unity_version=Application.unityVersion,
            count=assets.Count,passed=passed,assets=assets.ToArray(),global_errors=globals.ToArray(),
            validation=assets.Count>0&&passed==assets.Count&&globals.Count==0?"PASS":"FAIL"};
        string output=Environment.GetEnvironmentVariable("GREYWOOD_ART_VALIDATION_REPORT");
        if(string.IsNullOrEmpty(output))output=Path.Combine("Builds","ArtValidation","StaticImport-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".json");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
        File.WriteAllText(output,JsonUtility.ToJson(report,true));
        Debug.Log($"Static imported art validation: {passed}/{assets.Count}; {report.validation}; {output}");
        if(report.validation!="PASS")throw new InvalidOperationException("Static art import validation failed; see report "+output);
    }
}
