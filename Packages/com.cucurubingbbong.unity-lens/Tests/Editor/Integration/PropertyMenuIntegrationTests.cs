using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class PropertyMenuIntegrationTests
    {
        [Test]
        public void Copy_property_path_writes_exact_serialized_path()
        {
            var holder = ScriptableObject.CreateInstance<PropertyHolder>();
            var previousBuffer = EditorGUIUtility.systemCopyBuffer;
            try
            {
                var property = new SerializedObject(holder).FindProperty("nested.target");

                PropertyMenuIntegration.CopyPropertyPath(property);

                Assert.That(EditorGUIUtility.systemCopyBuffer, Is.EqualTo("nested.target"));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousBuffer;
                Object.DestroyImmediate(holder);
            }
        }

        [Test]
        public void Copy_null_property_keeps_clipboard_unchanged()
        {
            var previousBuffer = EditorGUIUtility.systemCopyBuffer;
            EditorGUIUtility.systemCopyBuffer = "keep-me";
            try
            {
                PropertyMenuIntegration.CopyPropertyPath(null);

                Assert.That(EditorGUIUtility.systemCopyBuffer, Is.EqualTo("keep-me"));
            }
            finally
            {
                EditorGUIUtility.systemCopyBuffer = previousBuffer;
            }
        }

        private sealed class PropertyHolder : ScriptableObject
        {
            public NestedData nested = new NestedData();
        }

        [System.Serializable]
        private sealed class NestedData
        {
            public Object target;
        }
    }
}
