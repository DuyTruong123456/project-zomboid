using System.IO;
using UnityEngine;
using UnityEditor;
// Reproducible local inventory art in the existing catalog style.
public static class VenisonArtBake
{
    const string Models="Assets/_Project/Resources/Art/Models/";
    const string Icons="Assets/_Project/Resources/Art/Icons/";
    static Material Finish(string name,Color color)
    {
        var path=Models+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")){name=name};AssetDatabase.CreateAsset(m,path);}
        m.color=color;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);
        if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.27f);EditorUtility.SetDirty(m);return m;
    }
    static void Model()
    {
        var meat=Finish("VenisonMeat",new Color(.52f,.22f,.19f));var fat=Finish("VenisonFat",new Color(.85f,.74f,.63f));
        var root=new GameObject("Venison");
        void Shape(string n,Vector3 pos,Vector3 scale,Material m,float yaw=0)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name=n;Object.DestroyImmediate(o.GetComponent<Collider>());
            o.transform.SetParent(root.transform,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.transform.localRotation=Quaternion.Euler(0,yaw,0);o.GetComponent<Renderer>().sharedMaterial=m;
        }
        Shape("Natural edge",new Vector3(0,.039f,0),new Vector3(.34f,.078f,.23f),fat,17);
        Shape("Venison cut",new Vector3(.007f,.048f,.007f),new Vector3(.305f,.078f,.20f),meat,17);
        Shape("Marbling",new Vector3(-.035f,.086f,0),new Vector3(.12f,.007f,.013f),fat,28);
        Shape("Marbling fine",new Vector3(.06f,.084f,.027f),new Vector3(.083f,.006f,.009f),fat,-22);
        PrefabUtility.SaveAsPrefabAsset(root,Models+"Venison.prefab");Object.DestroyImmediate(root);
    }
    static void Icon()
    {
        const int w=192;var pixels=new Color32[w*w];var tex=new Texture2D(w,w,TextureFormat.RGBA32,false);
        for(int y=0;y<w;y++)for(int x=0;x<w;x++)
        {
            float a=(x-96f)*.94f+(y-94f)*.342f,b=-(x-96f)*.342f+(y-94f)*.94f;
            float r=a*a/(73*73)+b*b/(49*49);
            r+=.065f*Mathf.Sin(a*.071f)*Mathf.Cos(b*.09f);
            Color c=Color.clear;
            if(r<1.03f)
            {
                float light=.68f+.32f*Mathf.Sqrt(Mathf.Max(0,1-r));
                c=r>.79f?new Color(.81f,.67f,.55f)*light:Color.Lerp(new Color(.35f,.11f,.095f),new Color(.69f,.30f,.25f),Mathf.Clamp01((y-43f)/112))*light;
                float vein=Mathf.Abs(b-(.15f*a+5*Mathf.Sin(a*.08f)+9));
                if(r<.65f&&vein<2.1f)c=Color.Lerp(c,new Color(.77f,.55f,.44f),.72f);
                float shine=Mathf.Exp(-((x-72)*(x-72)+(y-117)*(y-117))/680f);
                c=Color.Lerp(c,new Color(.85f,.43f,.32f),shine*.22f);c.a=Mathf.Clamp01((1.03f-r)*38);
            }
            pixels[y*w+x]=(Color32)c;
        }
        tex.SetPixels32(pixels);tex.Apply();var path=Icons+"Venison.png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.SaveAndReimport();
    }
    public static void Bake(){Model();Icon();AssetDatabase.SaveAssets();AssetDatabase.Refresh();CatalogBake.Bake();Debug.Log("Venison prefab and item icon baked");}
}
