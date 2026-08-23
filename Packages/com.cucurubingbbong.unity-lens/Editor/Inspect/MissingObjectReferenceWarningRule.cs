using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class MissingObjectReferenceWarningRule
    {
        internal static bool IsBroken(UnityEngine.Object value, int instanceId)
        {
            return !value && instanceId != 0;
        }

        internal IReadOnlyList<InspectWarning> Analyze(UnityEngine.Object target)
        {
            if (!target)
            {
                return Array.Empty<InspectWarning>();
            }

            return Analyze(new SerializedObject(target));
        }

        internal IReadOnlyList<InspectWarning> Analyze(SerializedObject serializedObject)
        {
            if (serializedObject == null || !serializedObject.targetObject)
            {
                return Array.Empty<InspectWarning>();
            }

            var warnings = new List<InspectWarning>();
            var property = serializedObject.GetIterator();

            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference
                    || property.propertyPath == "m_Script")
                {
                    continue;
                }

                if (!IsBroken(property.objectReferenceValue, property.objectReferenceInstanceIDValue))
                {
                    continue;
                }

                warnings.Add(new InspectWarning(
                    "missing-reference",
                    $"Missing reference: {property.displayName}",
                    property.propertyPath,
                    InspectWarningSeverity.Warning));
            }

            return warnings;
        }
    }
}
