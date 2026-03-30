#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace FitRogue.Editor
{
    public static class AndroidBuildSettings
    {
        [MenuItem("FitRogue/Setup Layers")]
        public static void SetupLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layersProp = tagManager.FindProperty("layers");

            string[] requiredLayers = { "Obstacle" };

            foreach (var layerName in requiredLayers)
            {
                if (LayerMask.NameToLayer(layerName) >= 0) continue;

                bool added = false;
                for (int i = 8; i < layersProp.arraySize; i++)
                {
                    var elem = layersProp.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(elem.stringValue))
                    {
                        elem.stringValue = layerName;
                        added = true;
                        break;
                    }
                }

                if (!added)
                {
                    layersProp.arraySize++;
                    layersProp.GetArrayElementAtIndex(layersProp.arraySize - 1).stringValue = layerName;
                }
            }

            tagManager.ApplyModifiedProperties();
            Debug.Log("[AndroidBuildSettings] Layers configured: Obstacle");
        }

        [MenuItem("FitRogue/Configure Android Build")]
        public static void Configure()
        {
            // Resolution & Orientation
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            // Graphics
            PlayerSettings.gpuSkinning = true;

            // Scripting
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

            // Android-specific
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Camera & Microphone permissions (AndroidManifest auto-includes when APIs are used)
            PlayerSettings.Android.forceInternetPermission = true;

            // Performance - disable shadows and set quality
            QualitySettings.SetQualityLevel(0, true);
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.shadowDistance = 0f;
            QualitySettings.antiAliasing = 0;

            // Build scenes
            var scene = new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true);
            EditorBuildSettings.scenes = new[] { scene };

            Debug.Log("[AndroidBuildSettings] Android build configured successfully!");
            Debug.Log("  - Landscape mode");
            Debug.Log("  - IL2CPP + ARM64");
            Debug.Log("  - Internet permission");
            Debug.Log("  - Shadows disabled");
            Debug.Log("  - Build scene: Main.unity");
        }

        [MenuItem("FitRogue/Build Android APK")]
        public static void BuildAPK()
        {
            var scenePaths = new string[EditorBuildSettings.scenes.Length];
            for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
            {
                scenePaths[i] = EditorBuildSettings.scenes[i].path;
            }

            if (scenePaths.Length == 0)
            {
                Debug.LogError("[AndroidBuildSettings] No scenes in Build Settings!");
                return;
            }

            var outputPath = "Build/Android/FitRogueLike.apk";
            BuildPipeline.BuildPlayer(scenePaths, outputPath, BuildTarget.Android, BuildOptions.None);
            Debug.Log("[AndroidBuildSettings] APK build completed: " + outputPath);
        }
    }
}
#endif
