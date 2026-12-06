using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class BuildiOS
{
    [MenuItem("Overcooked2/1. Apply iOS ASTC Texture Compression (1024 / ASTC 6x6)")]
    public static void ApplyiOSTextureSettings6x6()
    {
        ApplyiOSTextureSettings(TextureImporterFormat.ASTC_RGBA_6x6, TextureImporterFormat.ASTC_RGB_6x6, 1024, 2048);
    }

    [MenuItem("Overcooked2/1b. Apply iOS ASTC Texture Compression (1024 / ASTC 8x8 - Smaller)")]
    public static void ApplyiOSTextureSettings8x8()
    {
        ApplyiOSTextureSettings(TextureImporterFormat.ASTC_RGBA_8x8, TextureImporterFormat.ASTC_RGB_8x8, 1024, 1024);
    }

    private static void ApplyiOSTextureSettings(TextureImporterFormat rgbaFmt, TextureImporterFormat rgbFmt, int max3DSize, int maxUISize)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D");
        Debug.Log("[BuildiOS] Configuring iOS texture import settings for " + guids.Length + " textures...");
        int changed = 0;

        AssetDatabase.StartAssetEditing();
        try
        {
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool isUI = importer.textureType == TextureImporterType.Sprite ||
                            path.ToLowerInvariant().Contains("/gui/") ||
                            path.ToLowerInvariant().Contains("/sprite/");
                bool isNormal = importer.textureType == TextureImporterType.NormalMap;

                TextureImporterPlatformSettings ios = importer.GetPlatformTextureSettings("iPhone");
                int targetSize = isUI ? maxUISize : max3DSize;
                TextureImporterFormat targetFmt = (isNormal || importer.DoesSourceTextureHaveAlpha()) ? rgbaFmt : rgbFmt;

                if (!ios.overridden || ios.maxTextureSize != targetSize || ios.format != targetFmt)
                {
                    ios.name = "iPhone";
                    ios.overridden = true;
                    ios.maxTextureSize = targetSize;
                    ios.format = targetFmt;
                    ios.compressionQuality = 50;
                    importer.SetPlatformTextureSettings(ios);
                    importer.SaveAndReimport();
                    changed++;
                }

                if ((i + 1) % 250 == 0)
                {
                    Debug.Log("[BuildiOS] Texture progress: " + (i + 1) + "/" + guids.Length + " (changed " + changed + ")");
                }
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        Debug.Log("[BuildiOS] Done configuring textures. Changed: " + changed + "/" + guids.Length);
    }

    [MenuItem("Overcooked2/2. Export iOS Xcode Project (ASTC 6x6)")]
    public static void ExportXcodeProject6x6()
    {
        ExportXcodeProjectInternal(false);
    }

    public static void ExportXcodeProject8x8()
    {
        ExportXcodeProjectInternal(true);
    }

    private static void ExportXcodeProjectInternal(bool use8x8)
    {
        Debug.Log("[BuildiOS] Switching build target to iOS...");
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);

        PlayerSettings.companyName = "LocalPort";
        PlayerSettings.productName = "Overcooked2";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.local.overcooked2");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.iOS.buildNumber = "1";
        PlayerSettings.iOS.targetOSVersionString = "12.0";
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.statusBarHidden = true;

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // 1 = ARM64 in Unity 2017.4
        PlayerSettings.stripEngineCode = false;

        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new GraphicsDeviceType[] { GraphicsDeviceType.Metal });

        // Texture iOS ASTC 6x6 settings are pre-applied directly in .meta files via tools/apply_ios_astc_meta.ps1
        // to avoid reimporting all textures twice.

        List<string> scenes = new List<string>();
        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
        {
            if (s.enabled && !string.IsNullOrEmpty(s.path))
            {
                scenes.Add(s.path);
            }
        }

        string outDir = @"C:\oc2\ios_xcode_project";
        if (Directory.Exists(outDir))
        {
            Directory.Delete(outDir, true);
        }

        Debug.Log("[BuildiOS] Building iOS Xcode project with " + scenes.Count + " scenes to " + outDir + "...");
        string result = BuildPipeline.BuildPlayer(scenes.ToArray(), outDir, BuildTarget.iOS, BuildOptions.None);
        if (!string.IsNullOrEmpty(result))
        {
            Debug.LogError("[BuildiOS] BuildPlayer FAILED: " + result);
            EditorApplication.Exit(1);
            return;
        }
        Debug.Log("[BuildiOS] BuildPlayer SUCCEEDED! Output: " + outDir);
    }
}
