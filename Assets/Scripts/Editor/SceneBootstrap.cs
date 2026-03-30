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
            cameraObj.AddComponent<FitRogue.Camera.DynamicCamera>();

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

            // UI Panels (children of Canvas)
            CreateUIPanel<FitRogue.UI.MainMenuPanel>("MainMenuPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.HUDController>("HUDController", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.PauseMenu>("PauseMenu", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.ResultPanel>("ResultPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.SkillSelectPanel>("SkillSelectPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.ModeSelectPanel>("ModeSelectPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.SettingsPanel>("SettingsPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.DailyRecPanel>("DailyRecPanel", canvasObj.transform);
            CreateUIPanel<FitRogue.UI.TrainingRecordPanel>("TrainingRecordPanel", canvasObj.transform);

            // Player Container
            new GameObject("Players");

            // Enemy Container
            new GameObject("Enemies");

            // Effect Container
            new GameObject("Effects");

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            Debug.Log("[SceneBootstrap] Scene created successfully at Assets/Scenes/Main.unity");
        }

        private static void CreateUIPanel<T>(string name, Transform parent) where T : Component
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rect = obj.GetComponent<RectTransform>();
            if (rect == null) rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            obj.AddComponent<T>();
        }
    }
}
#endif
