using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

public static class StationVrBuild
{
    private const string MainScene = "Assets/Resources/Scenes/first.unity";
    private const string SettingsPath = "Assets/XR/Station XR Settings.asset";
    private const string Loader = "UnityEngine.XR.OpenXR.OpenXRLoader";

    [MenuItem("Tools/End of Shift/Configure PC VR")]
    public static void Configure()
    {
        ConfigureTarget(BuildTargetGroup.Standalone, false);
        Debug.Log("[Station VR] OpenXR configured for opt-in Windows PC VR.");
    }

    [MenuItem("Tools/End of Shift/Configure Quest Standalone")]
    public static void ConfigureQuest()
    {
        ConfigureTarget(BuildTargetGroup.Android, true);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.wonder4.endofshift");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
        AssetDatabase.SaveAssets();
        Debug.Log("[Station VR] OpenXR configured for Quest 3 / 3S standalone.");
    }

    private static void ConfigureTarget(BuildTargetGroup target, bool startOnLaunch)
    {
        if (!AssetDatabase.IsValidFolder("Assets/XR")) AssetDatabase.CreateFolder("Assets", "XR");
        var settings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(SettingsPath);
        if (settings == null)
        {
            settings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
        }
        EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, settings, true);
        if (!settings.HasSettingsForBuildTarget(target)) settings.CreateDefaultSettingsForBuildTarget(target);
        if (!settings.HasManagerSettingsForBuildTarget(target)) settings.CreateDefaultManagerSettingsForBuildTarget(target);
        var general = settings.SettingsForBuildTarget(target);
        general.InitManagerOnStart = startOnLaunch;
        if (!XRPackageMetadataStore.IsLoaderAssigned(Loader, target)
            && !XRPackageMetadataStore.AssignLoader(general.Manager, Loader, target))
            throw new InvalidOperationException("Could not assign OpenXR for " + target);
        // Make this available to explicit initialization even with desktop autostart disabled.
        if (target == BuildTargetGroup.Standalone) XRGeneralSettings.Instance = general;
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
        if (target == BuildTargetGroup.Android)
        {
            var quest = xr.GetFeature<MetaQuestFeature>();
            if (quest == null) throw new InvalidOperationException("Missing Meta Quest OpenXR support.");
            quest.enabled = true;
            quest.ForceRemoveInternetPermission = true;
            var serializedQuest = new SerializedObject(quest);
            var devices = serializedQuest.FindProperty("targetDevices");
            for (int i = 0; i < devices.arraySize; i++)
            {
                var device = devices.GetArrayElementAtIndex(i);
                string manifestName = device.FindPropertyRelative("manifestName").stringValue;
                // Meta uses the codename eureka for Quest 3 in Android manifests.
                device.FindPropertyRelative("enabled").boolValue = manifestName == "eureka" || manifestName == "quest3s";
            }
            serializedQuest.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(quest);
        }
        xr.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
        EditorUtility.SetDirty(settings);
        EditorUtility.SetDirty(xr);
        EditorUtility.SetDirty(general);
        EditorUtility.SetDirty(general.Manager);
        AssetDatabase.SaveAssets();
    }

    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "EndOfShift.exe");

    public static void BuildQuest()
    {
        ConfigureQuest();
        EditorUserBuildSettings.buildAppBundle = false;
        SetAndroidToolPath("sdkRootPath", "EOS_ANDROID_SDK");
        SetAndroidToolPath("ndkRootPath", "EOS_ANDROID_NDK");
        SetAndroidToolPath("jdkRootPath", "EOS_ANDROID_JDK");
        Build(BuildTarget.Android, "EndOfShift-Quest.apk");
    }

    private static void SetAndroidToolPath(string property, string environmentVariable)
    {
        string path = Environment.GetEnvironmentVariable(environmentVariable);
        if (string.IsNullOrWhiteSpace(path)) return;
        if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
        var settings = Type.GetType("UnityEditor.Android.AndroidExternalToolsSettings, UnityEditor.Android.Extensions");
        var option = settings?.GetProperty(property);
        if (option == null) throw new InvalidOperationException("Unity Android tool setting missing: " + property);
        option.SetValue(null, path);
    }

    private static void Build(BuildTarget target, string fileName)
    {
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
            locationPathName = Path.Combine(destination, fileName),
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"{target} build failed: {report.summary.result}, {report.summary.totalErrors} errors");
        if (target == BuildTarget.StandaloneWindows64)
            File.WriteAllText(Path.Combine(destination, "Play-VR.cmd"),
                "@echo off\r\npushd \"%~dp0\"\r\nstart \"\" \"%~dp0EndOfShift.exe\" -station-vr -force-d3d11\r\npopd\r\n");
        Debug.Log($"[Station VR] {target} build succeeded ({report.summary.totalSize} bytes).");
    }
}
