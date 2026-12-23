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

#if UNITY_6000_7_OR_NEWER
        /// <summary>참조 대상은 사라지고 식별자만 남은 상태인지</summary>
        /// <param name="argValue">직렬화된 참조 대상</param>
        /// <param name="argEntityId">필드에 저장된 엔티티 식별자</param>
        /// <returns>빈 필드를 제외한 유실 참조 여부</returns>
        internal static bool IsBroken(UnityEngine.Object argValue, EntityId argEntityId)
        {
            return !argValue && argEntityId != EntityId.None;
        }
#endif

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

#if UNITY_6000_7_OR_NEWER
                if (!IsBroken(property.objectReferenceValue, property.objectReferenceEntityIdValue))
#else
                if (!IsBroken(property.objectReferenceValue, property.objectReferenceInstanceIDValue))
#endif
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
