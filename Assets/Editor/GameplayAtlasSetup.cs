using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;

[InitializeOnLoad]
static class GameplayAtlasSetup
{
    const string AtlasPath = "Assets/Settings/Gameplay.spriteatlasv2";

    static GameplayAtlasSetup()
    {
        EditorApplication.delayCall += CreateIfMissing;
    }

    static void CreateIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(AtlasPath))
            return;

        SpriteAtlasAsset atlas = new SpriteAtlasAsset();

        string[] folders =
        {
            "Assets/ThirdParty/Tiny Swords",
            "Assets/Sprites",
            "Assets/Prefabs"
        };

        List<Object> packables = new List<Object>();
        for (int i = 0; i < folders.Length; i++)
        {
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(folders[i]);
            if (folder != null)
                packables.Add(folder);
        }

        if (packables.Count == 0)
            return;

        atlas.Add(packables.ToArray());
        SpriteAtlasAsset.Save(atlas, AtlasPath);
        AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceUpdate);

        SpriteAtlasImporter importer = AssetImporter.GetAtPath(AtlasPath) as SpriteAtlasImporter;
        if (importer == null)
            return;

        importer.includeInBuild = true;

        SpriteAtlasPackingSettings packing = importer.packingSettings;
        packing.enableRotation = false;
        packing.enableTightPacking = false;
        packing.padding = 2;
        importer.packingSettings = packing;

        SpriteAtlasTextureSettings texture = importer.textureSettings;
        texture.filterMode = FilterMode.Point;
        texture.generateMipMaps = false;
        texture.readable = false;
        importer.textureSettings = texture;

        TextureImporterPlatformSettings platform = importer.GetPlatformSettings("DefaultTexturePlatform");
        platform.maxTextureSize = 4096;
        platform.overridden = true;
        importer.SetPlatformSettings(platform);

        importer.SaveAndReimport();
        SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget, false);
        Debug.Log("Atlas de gameplay creado. Volvé a medir Batches en una wave.");
    }
}
