using System.IO;
using UnityEngine;
using UnityEditor;
// Locally generated prop and inventory icon, reproducible without downloaded artwork.
public static class AppleArtBake
{
    const string Models="Assets/_Project/Resources/Art/Models/";
    const string Icons="Assets/_Project/Resources/Art/Icons/";
    static Material Finish(string name,Color color)
    {
        var path=Models+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")){name=name};AssetDatabase.CreateAsset(m,path);}
        m.name=name;m.color=color;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);
        if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.30f);EditorUtility.SetDirty(m);return m;
    }
    static void Model()
    {
        var red=Finish("AppleSkin",new Color(.73f,.19f,.13f));
        var stem=Finish("AppleStem",new Color(.36f,.24f,.12f));
        var leaf=Finish("AppleLeaf",new Color(.30f,.47f,.21f));
        var root=new GameObject("Apple");
        Transform Shape(string n,PrimitiveType type,Vector3 pos,Vector3 scale,Material m)
        {
            var o=GameObject.CreatePrimitive(type);o.name=n;Object.DestroyImmediate(o.GetComponent<Collider>());
            o.transform.SetParent(root.transform,false);o.transform.localPosition=pos;o.transform.localScale=scale;
            o.GetComponent<Renderer>().sharedMaterial=m;return o.transform;
        }
        Shape("Red apple body",PrimitiveType.Sphere,new Vector3(0,.108f,0),new Vector3(.224f,.203f,.225f),red);
        Shape("Apple shoulder A",PrimitiveType.Sphere,new Vector3(-.042f,.147f,0),new Vector3(.134f,.131f,.180f),red);
        Shape("Apple shoulder B",PrimitiveType.Sphere,new Vector3(.042f,.147f,0),new Vector3(.134f,.131f,.180f),red);
        var twig=Shape("Apple stem",PrimitiveType.Cylinder,new Vector3(.006f,.224f,0),new Vector3(.018f,.033f,.018f),stem);twig.localRotation=Quaternion.Euler(0,0,-12);
        var blade=Shape("Apple leaf",PrimitiveType.Sphere,new Vector3(.043f,.23f,0),new Vector3(.102f,.020f,.055f),leaf);blade.localRotation=Quaternion.Euler(8,12,18);
        PrefabUtility.SaveAsPrefabAsset(root,Models+"Apple.prefab");Object.DestroyImmediate(root);
    }
    static void Icon()
    {
        const int w=192;var tex=new Texture2D(w,w,TextureFormat.RGBA32,false);var pixels=new Color32[w*w];
        for(int y=0;y<w;y++)for(int x=0;x<w;x++)
        {
            Color c=Color.clear;
            float u=(x-96f)/51f,v=(y-88f)/49f,r=u*u+v*v;
            float a=(x-77f)/32f,b=(y-112f)/28f,r1=a*a+b*b;
            a=(x-115f)/32f;r1=Mathf.Min(r1,a*a+b*b);float k=Mathf.Min(r,r1);
            if(k<1.025f)
            {
                float shade=.72f+.28f*Mathf.Sqrt(Mathf.Max(0,1-k));
                c=Color.Lerp(new Color(.44f,.075f,.045f),new Color(.92f,.28f,.12f),Mathf.Clamp01((y-38f)/92f))*shade;
                float yellow=Mathf.Exp(-((x-62f)*(x-62f)+(y-119f)*(y-119f))/1000f);
                c=Color.Lerp(c,new Color(.97f,.59f,.21f),yellow*.57f);
                float shine=Mathf.Exp(-((x-67f)*(x-67f)+(y-116f)*(y-116f))/160f);
                c=Color.Lerp(c,new Color(.99f,.84f,.57f),shine*.66f);
                c.a=Mathf.Clamp01((1.025f-k)*36);
            }
            if(y>=132&&y<158&&Mathf.Abs(x-(95+(y-132)*.16f))<3.4f)c=new Color(.40f,.27f,.13f);
            float lx=(x-119)*.87f+(y-153)*.50f,ly=-(x-119)*.50f+(y-153)*.87f;
            float lr=lx*lx/490+ly*ly/83;
            if(lr<1.02f){c=Color.Lerp(new Color(.23f,.39f,.12f),new Color(.50f,.69f,.23f),Mathf.Clamp01((ly+9)/18));c.a=Mathf.Clamp01((1.02f-lr)*35);}
            pixels[y*w+x]=(Color32)c;
        }
        tex.SetPixels32(pixels);tex.Apply();var path=Icons+"Apple.png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.SaveAndReimport();
    }
    public static void Bake(){Model();Icon();AssetDatabase.SaveAssets();AssetDatabase.Refresh();CatalogBake.Bake();Debug.Log("Procedural apple prefab and icon baked");}
}

