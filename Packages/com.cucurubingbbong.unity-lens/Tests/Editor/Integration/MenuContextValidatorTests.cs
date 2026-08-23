using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class MenuContextValidatorTests
    {
        private const string TempFolder = "Assets/UnityLens.Tests.Temp";
        private const string TempAssetPath = TempFolder + "/MenuAsset.asset";

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void Inspect_menu_accepts_game_objects_and_components()
        {
            var gameObject = new GameObject("Player");
            try
            {
                Assert.That(MenuContextValidator.CanInspect(gameObject), Is.True);
                Assert.That(MenuContextValidator.CanInspect(gameObject.transform), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void Inspect_menu_accepts_persistent_assets()
        {
            AssetDatabase.CreateFolder("Assets", "UnityLens.Tests.Temp");
            var asset = ScriptableObject.CreateInstance<TestAsset>();
            AssetDatabase.CreateAsset(asset, TempAssetPath);

            Assert.That(MenuContextValidator.CanInspect(asset), Is.True);
        }

        [Test]
        public void Inspect_menu_rejects_null_and_transient_assets()
        {
            var asset = ScriptableObject.CreateInstance<TestAsset>();
            try
            {
                Assert.That(MenuContextValidator.CanInspect(null), Is.False);
                Assert.That(MenuContextValidator.CanInspect(asset), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }

        private sealed class TestAsset : ScriptableObject
        {
        }
    }
}
