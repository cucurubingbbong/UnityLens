using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class UnityLensWindow : EditorWindow
    {
        private const string UiRoot =
            "Packages/com.cucurubingbbong.unity-lens/Editor/UI/";

        private UnitySelectionSource selectionSource;
        private InspectPresenter presenter;

        [MenuItem("Window/Unity Lens")]
        internal static UnityLensWindow Open()
        {
            var window = GetWindow<UnityLensWindow>();
            window.titleContent = new GUIContent(
                "Unity Lens",
                EditorGUIUtility.IconContent("d_Search Icon").image);
            window.minSize = new Vector2(420, 320);
            window.Show();
            return window;
        }

        public void CreateGUI()
        {
            DisposePresenter();
            rootVisualElement.Clear();

            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                UiRoot + "UnityLensWindow.uxml");
            var stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(
                UiRoot + "UnityLensWindow.uss");

            if (!tree || !stylesheet)
            {
                rootVisualElement.Add(new Label("Unity Lens UI assets could not be loaded."));
                return;
            }

            tree.CloneTree(rootVisualElement);
            rootVisualElement.styleSheets.Add(stylesheet);

            foreach (var name in new[]
                     {
                         "nav-references",
                         "nav-changes",
                         "nav-watch",
                         "nav-compare",
                         "nav-bookmarks",
                         "unity-lens-settings"
                     })
            {
                var button = rootVisualElement.Q<Button>(name);
                button?.SetEnabled(false);
                if (button != null)
                {
                    button.tooltip = "Planned for a later Unity Lens release.";
                }
            }

            var view = new InspectView(rootVisualElement);
            selectionSource = new UnitySelectionSource();
            presenter = new InspectPresenter(selectionSource, new InspectService(), view);
            new UnityLensUserSettings().LastDestination = "Inspect";
            presenter.Refresh();

            rootVisualElement.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
        }

        private void OnDisable()
        {
            rootVisualElement.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            DisposePresenter();
        }

        internal void RefreshSelection()
        {
            presenter?.Refresh();
        }

        private void OnGeometryChanged(GeometryChangedEvent changeEvent)
        {
            var root = rootVisualElement.Q("unity-lens-root");
            root?.EnableInClassList("unity-lens-root--narrow", changeEvent.newRect.width < 560);
        }

        private void DisposePresenter()
        {
            presenter?.Dispose();
            presenter = null;
            selectionSource?.Dispose();
            selectionSource = null;
        }
    }
}
