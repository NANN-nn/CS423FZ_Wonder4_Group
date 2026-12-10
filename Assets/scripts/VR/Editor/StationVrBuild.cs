using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Interactions;

public static class StationVrBuild
{
    private const string MainScene = "Assets/Resources/Scenes/first.unity";
    private const string SettingsPath = "Assets/XR/Station XR Settings.asset";
    private const string Loader = "UnityEngine.XR.OpenXR.OpenXRLoader";

    [MenuItem("Tools/End of Shift/Configure PC VR")]
    public static void Configure()
    {
        if (!AssetDatabase.IsValidFolder("Assets/XR")) AssetDatabase.CreateFolder("Assets", "XR");
        var settings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(SettingsPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
        }
        EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, settings, true);
        ConfigureStandalone(settings);
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log("[Station VR] OpenXR configured for opt-in Windows PC VR.");
    }

    private static void ConfigureStandalone(XRGeneralSettingsPerBuildTarget settings)
    {
        const BuildTargetGroup target = BuildTargetGroup.Standalone;
        if (!settings.HasSettingsForBuildTarget(target)) settings.CreateDefaultSettingsForBuildTarget(target);
        if (!settings.HasManagerSettingsForBuildTarget(target)) settings.CreateDefaultManagerSettingsForBuildTarget(target);
        var general = settings.SettingsForBuildTarget(target);
        general.InitManagerOnStart = false;
        if (!XRPackageMetadataStore.IsLoaderAssigned(Loader, target)
            && !XRPackageMetadataStore.AssignLoader(general.Manager, Loader, target))
            throw new InvalidOperationException("Could not assign OpenXR for " + target);
        // Make this available to explicit initialization even with desktop autostart disabled.
        XRGeneralSettings.Instance = general;
        FeatureHelpers.RefreshFeatures(target);
        OpenXRSettings xr = OpenXRSettings.GetSettingsForBuildTargetGroup(target);
        var touch = xr.GetFeature<OculusTouchControllerProfile>();
        if (touch == null) throw new InvalidOperationException("Missing Oculus Touch profile for " + target);
        touch.enabled = true;
        EditorUtility.SetDirty(touch);
        var plus = xr.GetFeature<MetaQuestTouchPlusControllerProfile>();
        if (plus != null)
        {
            plus.enabled = true;
            EditorUtility.SetDirty(plus);
        }
        xr.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
        EditorUtility.SetDirty(xr);
        EditorUtility.SetDirty(general);
        EditorUtility.SetDirty(general.Manager);
    }

    public static void BuildWindows()
    {
        const BuildTarget target = BuildTarget.StandaloneWindows64;
        string destination = Environment.GetEnvironmentVariable("EOS_VR_BUILD_OUTPUT");
        if (string.IsNullOrWhiteSpace(destination))
            throw new InvalidOperationException("Set EOS_VR_BUILD_OUTPUT to an output directory outside Assets.");
        Directory.CreateDirectory(destination);
        if (!BuildPipeline.IsBuildTargetSupported(BuildPipeline.GetBuildTargetGroup(target), target))
            throw new InvalidOperationException("Install " + target + " Build Support for Unity 6000.4.10f1.");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { MainScene },
            target = target,
            locationPathName = Path.Combine(destination, "EndOfShift.exe"),
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"{target} build failed: {report.summary.result}, {report.summary.totalErrors} errors");
        File.WriteAllText(Path.Combine(destination, "Play-VR.cmd"),
            "@echo off\r\npushd \"%~dp0\"\r\nstart \"\" \"%~dp0EndOfShift.exe\" -station-vr -force-d3d11\r\npopd\r\n");
        Debug.Log($"[Station VR] {target} build succeeded ({report.summary.totalSize} bytes).");
    }
}
