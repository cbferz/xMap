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

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.productName = "xMap";
            PlayerSettings.applicationIdentifier = "com.cbferz.xmap";
            PlayerSettings.bundleVersion = "0.1";
            PlayerSettings.Android.bundleVersionCode = Mathf.Max(1, PlayerSettings.Android.bundleVersionCode);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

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
            Debug.Log("xMap APK created: " + OutputPath);
        }

        private static void EnsureScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Map Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 18f;
            camera.transform.position = new Vector3(0f, 0f, -30f);
            camera.backgroundColor = new Color(0.055f, 0.065f, 0.075f);
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<MapCameraController>();

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var map = GameObject.CreatePrimitive(PrimitiveType.Plane);
            map.name = "World Map";
            map.transform.position = Vector3.zero;
            map.transform.localScale = new Vector3(6f, 1f, 4f);
            var renderer = map.GetComponent<Renderer>();
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (material.shader == null) material.shader = Shader.Find("Standard");
            material.color = new Color(0.12f, 0.16f, 0.18f);
            renderer.sharedMaterial = material;

            var bootstrap = new GameObject("xMap Bootstrap");
            bootstrap.AddComponent<XMap.Core.XMapBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }
    }
}
