using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class SelectionContextFactoryTests
    {
        private const string TempFolder = "Assets/UnityLens.Tests.Temp";
        private const string TempAssetPath = TempFolder + "/Selection.asset";

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void Null_selection_is_none()
        {
            var context = SelectionContextFactory.Create(null);

            Assert.That(context.Kind, Is.EqualTo(SelectionKind.None));
            Assert.That(context.Target, Is.Null);
            Assert.That(context.DisplayName, Is.Empty);
        }

        [Test]
        public void GameObject_selection_is_scene_game_object()
        {
            var target = new GameObject("Player");
            try
            {
                var context = SelectionContextFactory.Create(target);

                Assert.That(context.Kind, Is.EqualTo(SelectionKind.SceneGameObject));
                Assert.That(context.Target, Is.SameAs(target));
                Assert.That(context.DisplayName, Is.EqualTo("Player"));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Component_selection_is_component()
        {
            var target = new GameObject("Player");
            try
            {
                var context = SelectionContextFactory.Create(target.transform);

                Assert.That(context.Kind, Is.EqualTo(SelectionKind.Component));
                Assert.That(context.Target, Is.SameAs(target.transform));
                Assert.That(context.DisplayName, Is.EqualTo("Transform"));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Persistent_asset_selection_is_asset()
        {
            AssetDatabase.CreateFolder("Assets", "UnityLens.Tests.Temp");
            var target = ScriptableObject.CreateInstance<TestAsset>();
            AssetDatabase.CreateAsset(target, TempAssetPath);

            var context = SelectionContextFactory.Create(target);

            Assert.That(context.Kind, Is.EqualTo(SelectionKind.PersistentAsset));
            Assert.That(context.Target, Is.SameAs(target));
            Assert.That(context.DisplayName, Is.EqualTo("Selection"));
        }

        [Test]
        public void Non_persistent_object_is_unsupported()
        {
            var target = ScriptableObject.CreateInstance<TestAsset>();
            try
            {
                Assert.That(
                    SelectionContextFactory.Create(target).Kind,
                    Is.EqualTo(SelectionKind.Unsupported));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        private sealed class TestAsset : ScriptableObject
        {
        }
    }
}
