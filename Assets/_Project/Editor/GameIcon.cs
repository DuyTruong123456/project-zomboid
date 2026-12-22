using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

/// <summary>Keep the app's launcher identity consistent across all build entry points.</summary>
public static class GameIcon
{
    const string IconPath = "Assets/_Project/Settings/AfterTheFallIcon.png";

    public static void Apply(NamedBuildTarget target)
    {
        // Explicit import settings prevent compressed or downsampled launcher artwork.
        AssetDatabase.ImportAsset(IconPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Greywood Silent County icon asset is missing.");
        if (importer.textureType != TextureImporterType.Default ||
            importer.mipmapEnabled || importer.maxTextureSize < 1024 ||
            importer.textureCompression != TextureImporterCompression.Uncompressed)
        {
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon == null || icon.width != 1024 || icon.height != 1024)
            throw new InvalidOperationException("Expected a square 1024px Greywood Silent County icon.");

        // Generic default covers platforms that do not define their own icon set.
        SetStandardIcons(NamedBuildTarget.Unknown, icon);
        SetStandardIcons(target, icon);

        // Android and iOS also store native launcher icon slots. Set all sizes;
        // adaptive Android icons use the same full-bleed art on each layer, so
        // no platform generates a stock Unity launcher icon.
        if (target == NamedBuildTarget.Android || target == NamedBuildTarget.iOS)
        {
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(target))
            {
                var slots = PlayerSettings.GetPlatformIcons(target, kind);
                foreach (var slot in slots)
                {
                    var layers = new Texture2D[slot.maxLayerCount];
                    for (int i = 0; i < layers.Length; ++i) layers[i] = icon;
                    if (layers.Length > 0) slot.SetTextures(layers);
                }
                PlayerSettings.SetPlatformIcons(target, kind, slots);
            }
        }

        AssetDatabase.SaveAssets();
    }

    static void SetStandardIcons(NamedBuildTarget target, Texture2D icon)
    {
        var sizes = PlayerSettings.GetIconSizes(target, IconKind.Application);
        if (sizes == null || sizes.Length == 0) return;
        var icons = new Texture2D[sizes.Length];
        for (int i = 0; i < icons.Length; ++i) icons[i] = icon;
        PlayerSettings.SetIcons(target, icons, IconKind.Application);
    }
}
