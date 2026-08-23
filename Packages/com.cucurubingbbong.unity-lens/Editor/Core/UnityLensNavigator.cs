using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class UnityLensNavigator
    {
        internal static void OpenInspect(Object target)
        {
            if (!MenuContextValidator.CanInspect(target))
            {
                return;
            }

            Selection.activeObject = target;
            var window = UnityLensWindow.Open();
            window.RefreshSelection();
            window.Focus();
        }
    }
}
