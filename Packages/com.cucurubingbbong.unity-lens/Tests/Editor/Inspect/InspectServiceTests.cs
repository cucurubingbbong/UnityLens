using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class InspectServiceTests
    {
        private const string TempFolder = "Assets/UnityLens.Tests.Temp";
        private const string TempAssetPath = TempFolder + "/InspectAsset.asset";

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void None_selection_returns_empty_snapshot()
        {
            var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(null));

            Assert.That(snapshot, Is.SameAs(InspectSnapshot.Empty));
            Assert.That(snapshot.Name, Is.Empty);
            Assert.That(snapshot.Components, Is.Empty);
        }

        [Test]
        public void GameObject_snapshot_contains_identity_and_components()
        {
            var target = new GameObject("Player");
            target.AddComponent<BoxCollider>();
            try
            {
                var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(target));

                Assert.That(snapshot.Name, Is.EqualTo("Player"));
                Assert.That(snapshot.TypeName, Is.EqualTo("GameObject"));
                Assert.That(snapshot.Status, Is.EqualTo("Healthy"));
                Assert.That(
                    snapshot.Components.Select(component => component.TypeName),
                    Is.EqualTo(new[] { "Transform", "BoxCollider" }));
                Assert.That(snapshot.Components[1].Target, Is.SameAs(target.GetComponent<BoxCollider>()));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void GameObject_snapshot_contains_editor_metadata()
        {
            var target = new GameObject("Disabled Player");
            target.SetActive(false);
            try
            {
                var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(target));

                Assert.That(ValueOf(snapshot, "Active"), Is.EqualTo("No"));
                Assert.That(ValueOf(snapshot, "Tag"), Is.EqualTo("Untagged"));
                Assert.That(ValueOf(snapshot, "Layer"), Is.EqualTo("Default"));
                Assert.That(ValueOf(snapshot, "Components"), Is.EqualTo("1"));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Component_snapshot_keeps_owner_context()
        {
            var target = new GameObject("Player");
            var collider = target.AddComponent<BoxCollider>();
            try
            {
                var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(collider));

                Assert.That(snapshot.Name, Is.EqualTo("Player"));
                Assert.That(snapshot.TypeName, Is.EqualTo("BoxCollider"));
                Assert.That(snapshot.Components.Select(component => component.TypeName),
                    Is.EqualTo(new[] { "Transform", "BoxCollider" }));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Asset_snapshot_contains_type_and_path()
        {
            AssetDatabase.CreateFolder("Assets", "UnityLens.Tests.Temp");
            var target = ScriptableObject.CreateInstance<TestAsset>();
            AssetDatabase.CreateAsset(target, TempAssetPath);

            var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(target));

            Assert.That(snapshot.Name, Is.EqualTo("InspectAsset"));
            Assert.That(snapshot.TypeName, Is.EqualTo("TestAsset"));
            Assert.That(ValueOf(snapshot, "Path"), Is.EqualTo(TempAssetPath));
            Assert.That(snapshot.Components, Is.Empty);
        }

        private static string ValueOf(InspectSnapshot snapshot, string label)
        {
            return snapshot.Metadata.Single(item => item.Label == label).Value;
        }

        private sealed class TestAsset : ScriptableObject
        {
        }
    }
}
