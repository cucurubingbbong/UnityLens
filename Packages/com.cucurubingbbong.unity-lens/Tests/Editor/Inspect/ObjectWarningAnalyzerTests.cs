using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class ObjectWarningAnalyzerTests
    {
        [TestCase(0, false)]
        [TestCase(42, true)]
        public void Null_reference_is_broken_only_when_instance_id_remains(int instanceId, bool expected)
        {
            Assert.That(
                MissingObjectReferenceWarningRule.IsBroken(null, instanceId),
                Is.EqualTo(expected));
        }

        [Test]
        public void Existing_object_is_not_a_broken_reference()
        {
            var target = ScriptableObject.CreateInstance<ReferenceHolder>();
            try
            {
                Assert.That(
#if UNITY_6000_7_OR_NEWER
                    MissingObjectReferenceWarningRule.IsBroken(target, target.GetEntityId()),
#else
                    MissingObjectReferenceWarningRule.IsBroken(target, target.GetInstanceID()),
#endif
                    Is.False);
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Missing_script_count_becomes_one_warning()
        {
            var rule = new MissingScriptWarningRule(_ => 2);
            var target = new GameObject("Broken");
            try
            {
                var warnings = rule.Analyze(target);

                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(warnings[0].Code, Is.EqualTo("missing-script"));
                Assert.That(warnings[0].Severity, Is.EqualTo(InspectWarningSeverity.Error));
                Assert.That(warnings[0].Message, Does.Contain("2"));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Valid_null_reference_is_not_reported()
        {
            var holder = ScriptableObject.CreateInstance<ReferenceHolder>();
            try
            {
                Assert.That(new MissingObjectReferenceWarningRule().Analyze(holder), Is.Empty);
            }
            finally
            {
                Object.DestroyImmediate(holder);
            }
        }

        [Test]
        public void Existing_reference_is_not_reported()
        {
            var holder = ScriptableObject.CreateInstance<ReferenceHolder>();
            var target = ScriptableObject.CreateInstance<ReferenceHolder>();
            holder.target = target;
            try
            {
                Assert.That(new MissingObjectReferenceWarningRule().Analyze(holder), Is.Empty);
            }
            finally
            {
                Object.DestroyImmediate(holder);
                Object.DestroyImmediate(target);
            }
        }

        [Test]
        public void Broken_reference_reports_its_property_path()
        {
            var holder = ScriptableObject.CreateInstance<ReferenceHolder>();
            var missingTarget = ScriptableObject.CreateInstance<ReferenceHolder>();
            try
            {
                var serializedObject = new SerializedObject(holder);
                var property = serializedObject.FindProperty("target");
                property.objectReferenceValue = missingTarget;
                Object.DestroyImmediate(missingTarget);

                var warnings = new MissingObjectReferenceWarningRule().Analyze(serializedObject);

                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(warnings[0].Code, Is.EqualTo("missing-reference"));
                Assert.That(warnings[0].PropertyPath, Is.EqualTo("target"));
            }
            finally
            {
                Object.DestroyImmediate(holder);
            }
        }

        [Test]
        public void Broken_array_reference_reports_array_path()
        {
            var holder = ScriptableObject.CreateInstance<ReferenceHolder>();
            holder.targets = new Object[1];
            var missingTarget = ScriptableObject.CreateInstance<ReferenceHolder>();
            try
            {
                var serializedObject = new SerializedObject(holder);
                var property = serializedObject.FindProperty("targets.Array.data[0]");
                property.objectReferenceValue = missingTarget;
                Object.DestroyImmediate(missingTarget);

                var warnings = new MissingObjectReferenceWarningRule().Analyze(serializedObject);

                Assert.That(warnings.Count, Is.EqualTo(1));
                Assert.That(warnings[0].PropertyPath, Is.EqualTo("targets.Array.data[0]"));
            }
            finally
            {
                Object.DestroyImmediate(holder);
            }
        }

        [Test]
        public void Destroyed_target_returns_no_warnings()
        {
            var holder = ScriptableObject.CreateInstance<ReferenceHolder>();
            Object.DestroyImmediate(holder);

            Assert.That(new ObjectWarningAnalyzer().Analyze(holder), Is.Empty);
        }

        [Test]
        public void Inspect_snapshot_contains_analyzer_warnings()
        {
            var target = new GameObject("Broken");
            var analyzer = new ObjectWarningAnalyzer(
                new MissingScriptWarningRule(_ => 1),
                new MissingObjectReferenceWarningRule());
            try
            {
                var snapshot = new InspectService(analyzer).Inspect(
                    SelectionContextFactory.Create(target));

                Assert.That(snapshot.Status, Is.EqualTo("Warning"));
                Assert.That(snapshot.Warnings.Count, Is.EqualTo(1));
                Assert.That(snapshot.Warnings[0].Code, Is.EqualTo("missing-script"));
            }
            finally
            {
                Object.DestroyImmediate(target);
            }
        }

        private sealed class ReferenceHolder : ScriptableObject
        {
            public Object target;
            public Object[] targets;
        }
    }
}
