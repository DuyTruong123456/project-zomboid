using System.IO;
using UnityEngine;
using UnityEditor;

// Reproducible local procedural assets: no downloads or third-party models.
public static class FishArtBake
{
    const string Models="Assets/_Project/Resources/Art/Models/";
    const string Icons="Assets/_Project/Resources/Art/Icons/";
    static Material Finish(string name,Color color)
    {
        string path=Models+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat)
        {
            var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");
            mat=new Material(shader){name=name};AssetDatabase.CreateAsset(mat,path);
        }
        mat.name=name;mat.color=color;if(mat.HasProperty("_BaseColor"))mat.SetColor("_BaseColor",color);
        if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",.35f);
        if(mat.HasProperty("_Cull")&&name=="FishFin")mat.SetInt("_Cull",0);
        EditorUtility.SetDirty(mat);return mat;
    }
    static void Model()
    {
        var back=Finish("FishBack",new Color(.32f,.48f,.45f));
        var belly=Finish("FishBelly",new Color(.76f,.82f,.73f));
        var fin=Finish("FishFin",new Color(.43f,.55f,.52f));
        var eye=Finish("FishEye",new Color(.12f,.16f,.15f));
        var root=new GameObject("Fish");
        void Sphere(string name,Vector3 at,Vector3 scale,Material m)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name=name;
            Object.DestroyImmediate(o.GetComponent<Collider>());o.transform.SetParent(root.transform,false);
            o.transform.localPosition=at;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;
        }
        Sphere("Fish silver back",new Vector3(0,.095f,0),new Vector3(.45f,.16f,.13f),back);
        Sphere("Fish pale belly",new Vector3(-.015f,.059f,0),new Vector3(.37f,.092f,.121f),belly);
        for(int side=-1;side<=1;side+=2)
        {
            Sphere("Fish eye ring",new Vector3(-.150f,.112f,side*.052f),new Vector3(.035f,.035f,.019f),belly);
            Sphere("Fish eye",new Vector3(-.151f,.112f,side*.061f),new Vector3(.019f,.019f,.009f),eye);
            Sphere("Fish gill",new Vector3(-.095f,.105f,side*.058f),new Vector3(.012f,.061f,.010f),fin);
        }
        string meshPath=Models+"FishTail.asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if(!mesh){mesh=new Mesh{name="Fish forked tail"};AssetDatabase.CreateAsset(mesh,meshPath);}
        mesh.Clear();mesh.vertices=new[]{new Vector3(.17f,.08f,0),new Vector3(.34f,.08f,.106f),new Vector3(.29f,.08f,0),new Vector3(.34f,.08f,-.106f)};
        mesh.triangles=new[]{0,1,2,0,2,3};mesh.normals=new[]{Vector3.up,Vector3.up,Vector3.up,Vector3.up};mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
        var tail=new GameObject("Fish tail");tail.transform.SetParent(root.transform,false);
        tail.AddComponent<MeshFilter>().sharedMesh=mesh;tail.AddComponent<MeshRenderer>().sharedMaterial=fin;
        PrefabUtility.SaveAsPrefabAsset(root,Models+"Fish.prefab");Object.DestroyImmediate(root);
    }
    static void Icon()
    {
        const int width=192;var tex=new Texture2D(width,width,TextureFormat.RGBA32,false);
        var pixels=new Color32[width*width];
        Color back=new Color(.29f,.48f,.45f),silver=new Color(.84f,.88f,.80f),fin=new Color(.43f,.57f,.53f);
        for(int y=0;y<width;y++)for(int x=0;x<width;x++)
        {
            Color color=Color.clear;
            float u=(x-80f)/57f,v=(y-96f)/30f,r=u*u+v*v;
            if(x>=124&&x<=169&&Mathf.Abs(y-96)<=.66f*(x-124) && x<169-Mathf.Max(0,10-Mathf.Abs(y-96))*.7f)
                color=Color.Lerp(fin,back,(x-124)/68f);
            if(r<=1.025f)
            {
                float side=Mathf.Clamp01((y-66f)/60f);float sheen=Mathf.Sqrt(Mathf.Max(0,1-r));
                color=Color.Lerp(silver,back,side*.82f)*(.78f+.22f*sheen);color.a=Mathf.Clamp01((1.025f-r)*40);
                if(x>61&&x<123 && Mathf.Abs(Mathf.Repeat(x*.17f+Mathf.Sin(y*.24f)*.3f,1)-.5f)<.055f)color*=.95f;
            }
            float eye=Vector2.Distance(new Vector2(x,y),new Vector2(39,103));
            if(eye<6)color=new Color(.87f,.87f,.70f);if(eye<3.6f)color=new Color(.08f,.11f,.10f);
            if(eye<1.2f&&x<39&&y>102)color=Color.white;
            if(x>=54&&x<=58&&Mathf.Abs(y-96)<19&&color.a>.9f)color*=.73f;
            pixels[y*width+x]=(Color32)color;
        }
        tex.SetPixels32(pixels);tex.Apply();string path=Icons+"Fish.png";
        File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.SaveAndReimport();
    }
    public static void Bake()
    {
        Model();Icon();AssetDatabase.SaveAssets();AssetDatabase.Refresh();CatalogBake.Bake();
        Debug.Log("Procedural fish prefab and transparent icon baked");
    }
}
