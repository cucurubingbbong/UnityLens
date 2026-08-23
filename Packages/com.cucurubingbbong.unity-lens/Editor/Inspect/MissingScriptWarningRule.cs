using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class MissingScriptWarningRule
    {
        private readonly Func<GameObject, int> countMissingScripts;

        internal MissingScriptWarningRule(Func<GameObject, int> countMissingScripts = null)
        {
            this.countMissingScripts = countMissingScripts
                ?? GameObjectUtility.GetMonoBehavioursWithMissingScriptCount;
        }

        internal IReadOnlyList<InspectWarning> Analyze(UnityEngine.Object target)
        {
            var gameObject = target as GameObject;
            if (!gameObject && target is Component component)
            {
                gameObject = component.gameObject;
            }

            if (!gameObject)
            {
                return Array.Empty<InspectWarning>();
            }

            var count = countMissingScripts(gameObject);
            if (count <= 0)
            {
                return Array.Empty<InspectWarning>();
            }

            return new[]
            {
                new InspectWarning(
                    "missing-script",
                    count == 1
                        ? "1 missing script was found."
                        : $"{count} missing scripts were found.",
                    string.Empty,
                    InspectWarningSeverity.Error)
            };
        }
    }
}
