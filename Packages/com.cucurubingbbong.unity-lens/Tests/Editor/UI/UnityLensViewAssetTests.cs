using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class UnityLensViewAssetTests
    {
        private const string UiRoot =
            "Packages/com.cucurubingbbong.unity-lens/Editor/UI/";

        [Test]
        public void Window_layout_contains_required_regions()
        {
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UiRoot + "UnityLensWindow.uxml");

            Assert.That(tree, Is.Not.Null);
            var root = tree.CloneTree();
            Assert.That(root.Q("unity-lens-sidebar"), Is.Not.Null);
            Assert.That(root.Q("unity-lens-content"), Is.Not.Null);
            Assert.That(root.Q("unity-lens-empty-state"), Is.Not.Null);
            Assert.That(root.Q("unity-lens-detail"), Is.Not.Null);
            Assert.That(root.Q<ListView>("unity-lens-components"), Is.Not.Null);
            Assert.That(root.Q<ListView>("unity-lens-warnings"), Is.Not.Null);
        }

        [Test]
        public void Window_stylesheet_is_importable()
        {
            var stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(UiRoot + "UnityLensWindow.uss");

            Assert.That(stylesheet, Is.Not.Null);
        }
    }
}
