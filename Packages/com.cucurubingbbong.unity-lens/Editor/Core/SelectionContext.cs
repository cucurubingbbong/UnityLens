using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal readonly struct SelectionContext
    {
        internal SelectionContext(Object target, SelectionKind kind, string displayName)
        {
            Target = target;
            Kind = kind;
            DisplayName = displayName ?? string.Empty;
        }

        internal Object Target { get; }

        internal SelectionKind Kind { get; }

        internal string DisplayName { get; }
    }
}
