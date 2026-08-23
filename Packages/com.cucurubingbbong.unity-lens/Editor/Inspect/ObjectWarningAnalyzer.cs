using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class ObjectWarningAnalyzer
    {
        private readonly MissingScriptWarningRule missingScriptRule;
        private readonly MissingObjectReferenceWarningRule missingReferenceRule;

        internal ObjectWarningAnalyzer()
            : this(new MissingScriptWarningRule(), new MissingObjectReferenceWarningRule())
        {
        }

        internal ObjectWarningAnalyzer(
            MissingScriptWarningRule missingScriptRule,
            MissingObjectReferenceWarningRule missingReferenceRule)
        {
            this.missingScriptRule = missingScriptRule;
            this.missingReferenceRule = missingReferenceRule;
        }

        internal IReadOnlyList<InspectWarning> Analyze(UnityEngine.Object target)
        {
            if (!target)
            {
                return Array.Empty<InspectWarning>();
            }

            var warnings = new List<InspectWarning>();
            warnings.AddRange(missingScriptRule.Analyze(target));

            if (target is GameObject gameObject)
            {
                warnings.AddRange(missingReferenceRule.Analyze(gameObject));
                foreach (var component in gameObject.GetComponents<Component>())
                {
                    if (component)
                    {
                        warnings.AddRange(missingReferenceRule.Analyze(component));
                    }
                }
            }
            else
            {
                warnings.AddRange(missingReferenceRule.Analyze(target));
            }

            return warnings;
        }
    }
}
