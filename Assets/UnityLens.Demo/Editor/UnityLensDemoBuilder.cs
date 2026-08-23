using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityLensDemo.Editor
{
    public static class UnityLensDemoBuilder
    {
        private const string ScenePath =
            "Assets/UnityLens.Demo/UnityLensDemoScene.unity";

        [MenuItem("Tools/Unity Lens/Create Demo Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            var gameManager = new GameObject("GameManager");
            var ground = new GameObject("Ground");
            ground.AddComponent<BoxCollider>();
            ground.transform.position = new Vector3(0f, -1.25f, 0f);
            ground.transform.localScale = new Vector3(8f, 0.5f, 8f);

            var player = new GameObject("Player");
            player.tag = "Player";
            player.AddComponent<Rigidbody>();
            player.AddComponent<CapsuleCollider>();
            var demo = player.AddComponent<UnityLensDemoComponent>();
            demo.Configure(gameManager);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.transform.position = new Vector3(0f, 3f, -8f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Selection.activeGameObject = player;
            AssetDatabase.SaveAssets();
        }

        public static void OpenForCapture()
        {
            Build();
            EditorApplication.ExecuteMenuItem("Window/Unity Lens");
            EditorApplication.delayCall += PositionWindow;
        }

        private static void PositionWindow()
        {
            var window = Resources.FindObjectsOfTypeAll<EditorWindow>()
                .FirstOrDefault(candidate => candidate.titleContent.text == "Unity Lens");
            if (window == null)
            {
                return;
            }

            window.position = new Rect(260f, 120f, 760f, 640f);
            window.Focus();
            window.Repaint();
        }
    }
}
