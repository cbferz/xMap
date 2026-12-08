using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using XMap.Map;

namespace XMap.Editor
{
    public static class XMapBuild
    {
        private const string ScenePath = "Assets/Scenes/XMap.unity";
        private const string OutputPath = "Builds/Android/xMap.apk";

        public static void BuildAndroid()
        {
            Directory.CreateDirectory("Assets/Scenes");
            EnsureScene();
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                throw new System.Exception("Не удалось переключить Unity на Android.");

            PlayerSettings.productName = "xMap";
            PlayerSettings.applicationIdentifier = "com.cbferz.xmap";
            PlayerSettings.bundleVersion = "0.1";
            PlayerSettings.Android.bundleVersionCode = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.defaultScreenWidth = 960;
            PlayerSettings.defaultScreenHeight = 540;
            PlayerSettings.runInBackground = false;

            Directory.CreateDirectory("Builds/Android");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.Exception("Android build failed: " + report.summary.result);
            if (!File.Exists(OutputPath) || new FileInfo(OutputPath).Length < 1024 * 100)
                throw new System.Exception("APK отсутствует или имеет подозрительно малый размер.");
            Debug.Log("xMap APK created: " + OutputPath + " (" + new FileInfo(OutputPath).Length + " bytes)");
        }

        private static void EnsureScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Map Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 20f;
            camera.transform.position = new Vector3(0f, 0f, -30f);
            camera.backgroundColor = new Color(0.025f, 0.045f, 0.075f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<MapCameraController>();

            var world = new GameObject("xMap World");
            world.AddComponent<XMap.Core.MapGameController>();
            world.AddComponent<XMap.UI.MapHud>();

            var ambient = new GameObject("Ambient Light");
            var light = ambient.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.65f;
            light.transform.rotation = Quaternion.Euler(45f, -25f, 0f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }
    }
}
