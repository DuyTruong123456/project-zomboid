using System.IO;
using UnityEditor;
using UnityEngine;

// Original stylized game props; these are only cosmetic silhouettes.
public static class WeaponsArtBake
{
    const string Models="Assets/_Project/Resources/Art/Models/";
    const string Icons="Assets/_Project/Resources/Art/Icons/";
    static Material Finish(string label,Color color)
    {
        string path=Models+label+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")){name=label};AssetDatabase.CreateAsset(m,path);}
        m.name=label;m.color=color;EditorUtility.SetDirty(m);return m;
    }
    static void Shape(GameObject root,string label,PrimitiveType type,Vector3 position,Vector3 size,Material material)
    {
        var o=GameObject.CreatePrimitive(type);o.name=label;
        Object.DestroyImmediate(o.GetComponent<Collider>());o.transform.SetParent(root.transform,false);
        o.transform.localPosition=position;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=material;
    }
    static void Save(GameObject root)
    {
        PrefabUtility.SaveAsPrefabAsset(root,Models+root.name+".prefab");Object.DestroyImmediate(root);
    }
    static void BuildModels()
    {
        var steel=Finish("Steel",new Color(.45f,.53f,.56f));
        var rubber=Finish("Rubber",new Color(.15f,.19f,.21f));
        var grip=Finish("Grip",new Color(.32f,.22f,.13f));
        var brass=Finish("Brass",new Color(.67f,.53f,.32f));
        var signal=Finish("Rescue",new Color(.78f,.14f,.10f));
        var rifle=new GameObject("FieldRifle");
        Shape(rifle,"Field silhouette",PrimitiveType.Cube,new Vector3(-.11f,.10f,0),new Vector3(.54f,.10f,.087f),grip);
        Shape(rifle,"Metal finish",PrimitiveType.Cube,new Vector3(-.36f,.112f,0),new Vector3(.29f,.047f,.049f),steel);
        Shape(rifle,"Dark rear",PrimitiveType.Cube,new Vector3(.18f,.084f,0),new Vector3(.18f,.13f,.095f),rubber);
        Shape(rifle,"Lower silhouette",PrimitiveType.Cube,new Vector3(.005f,.013f,0),new Vector3(.09f,.13f,.073f),rubber);
        Shape(rifle,"Surface accent",PrimitiveType.Cube,new Vector3(-.16f,.16f,0),new Vector3(.12f,.025f,.045f),steel);
        Save(rifle);
        var supply=new GameObject("RifleRounds");
        for(int i=0;i<3;i++)Shape(supply,"Ammo supply",PrimitiveType.Capsule,new Vector3((i-1)*.032f,.056f,0),new Vector3(.025f,.052f,.025f),brass);
        Shape(supply,"Supply card",PrimitiveType.Cube,new Vector3(0,.014f,0),new Vector3(.125f,.027f,.079f),rubber);
        Save(supply);
        var pulse=new GameObject("SignalCharge");
        Shape(pulse,"Fictional pulse casing",PrimitiveType.Sphere,new Vector3(0,.105f,0),new Vector3(.20f,.19f,.20f),rubber);
        Shape(pulse,"Signal accent",PrimitiveType.Cube,new Vector3(0,.11f,.097f),new Vector3(.075f,.067f,.013f),signal);
        Shape(pulse,"Rescue marking",PrimitiveType.Cube,new Vector3(0,.11f,.106f),new Vector3(.036f,.013f,.012f),brass);
        Save(pulse);
    }
    static void Icon(string id, int kind)
    {
        const int w=192;var tex=new Texture2D(w,w,TextureFormat.RGBA32,false);var pixels=new Color32[w*w];
        var dark=new Color(.14f,.18f,.19f);var metal=new Color(.52f,.62f,.63f);var wood=new Color(.46f,.32f,.19f);
        var brass=new Color(.86f,.64f,.31f);var pulse=new Color(.84f,.22f,.13f);
        for(int y=0;y<w;y++)for(int x=0;x<w;x++)
        {
            float u=(x-96)*.866f+(y-96)*.5f,v=-(x-96)*.5f+(y-96)*.866f;
            bool Box(float a,float b,float hx,float hy)=>Mathf.Abs(u-a)<hx && Mathf.Abs(v-b)<hy;
            Color color=Color.clear;
            if(kind==0)
            {
                if(Box(-13,8,46,12))color=wood;
                if(Box(-55,10,31,5))color=metal;
                if(Box(52,1,26,18))color=dark;
                if(Box(11,-13,8,20))color=dark;
                if(Box(-5,23,16,4))color=metal;
            }
            else if(kind==1)
            {
                if(Box(0,-27,48,13))color=dark;
                for(int i=-1;i<=1;i++)if(Box(i*28,4,10,35))color=brass;
                for(int i=-1;i<=1;i++)if(Box(i*28,34,8,7))color=metal;
            }
            else
            {
                float radius=u*u+v*v;
                if(radius<45*45)color=Color.Lerp(dark,metal,.35f*Mathf.Clamp01((v+45)/90));
                if(Box(0,0,21,18))color=pulse;
                if(Box(0,0,12,4)||Box(0,0,4,12))color=brass;
            }
            if(color.a>0)color*=.8f+.2f*Mathf.Clamp01((y-12)/150f);
            pixels[y*w+x]=(Color32)color;
        }
        tex.SetPixels32(pixels);tex.Apply();string path=Icons+id+".png";
        File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaIsTransparency=true;importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
    }
    [MenuItem("Greywood/Bake field arsenal art")]
    public static void Bake()
    {
        BuildModels();Icon("FieldRifle",0);Icon("RifleRounds",1);Icon("SignalCharge",2);
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();CatalogBake.Bake();
        Debug.Log("Baked original visual field arsenal model and icon pairs");
    }
}
