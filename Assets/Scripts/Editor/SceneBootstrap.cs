#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FitRogue.Editor
{
    public static class SceneBootstrap
    {
        [MenuItem("FitRogue/Bootstrap Scene")]
        public static void Bootstrap()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Main Camera
            var cameraObj = new GameObject("Main Camera");
            var camera = cameraObj.AddComponent<UnityEngine.Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 10f;
            camera.clearFlags = UnityEngine.CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
            cameraObj.tag = "MainCamera";
            cameraObj.transform.position = new Vector3(0, 0, -10);

            // Canvas
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Event System
            var eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // ConfigManager
            var configObj = new GameObject("[ConfigManager]");
            configObj.AddComponent<FitRogue.Core.ConfigManager>();

            // GameManager
            var gameObj = new GameObject("[GameManager]");
            gameObj.AddComponent<FitRogue.Core.GameManager>();

            // Player Container
            new GameObject("Players");

            // Enemy Container
            new GameObject("Enemies");

            // Effect Container
            new GameObject("Effects");

            // UI Containers
            new GameObject("HUD");
            new GameObject("CameraWindows");

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            Debug.Log("[SceneBootstrap] Scene created successfully at Assets/Scenes/Main.unity");
        }
    }
}
#endif
