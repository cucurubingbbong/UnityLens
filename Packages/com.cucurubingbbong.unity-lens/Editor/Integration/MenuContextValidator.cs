using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class MenuContextValidator
    {
        internal static bool CanInspect(Object target)
        {
            var context = SelectionContextFactory.Create(target);
            return context.Kind != SelectionKind.None
                   && context.Kind != SelectionKind.Unsupported;
        }
    }
}
