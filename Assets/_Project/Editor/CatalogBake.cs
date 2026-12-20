using UnityEngine;
using UnityEditor;
using Greywood;
public static class CatalogBake
{
    public static void Bake()
    {
        const string path="Assets/_Project/Resources/Art/Catalog.asset";
        var book=AssetDatabase.LoadAssetAtPath<ItemCatalog>(path);
        if(!book){book=ScriptableObject.CreateInstance<ItemCatalog>();AssetDatabase.CreateAsset(book,path);}
        book.icons=new Texture2D[Pack.Labels.Length];
        for(int i=0;i<book.icons.Length;i++)
        {
            var id=ItemCatalog.Models[i];
            book.icons[i]=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Resources/Art/Icons/"+id+".png");
            if(!book.icons[i] || book.icons[i].width!=192 ||
                (!AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Resources/Art/Models/"+id+".fbx") &&
                 !AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Resources/Art/Models/"+id+".prefab")))
                throw new System.Exception("Catalog failure "+id);
        }
        EditorUtility.SetDirty(book);AssetDatabase.SaveAssets();
        Debug.Log("Validated icon and model pairs "+book.icons.Length);
    }
}
