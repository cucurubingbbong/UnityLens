using UnityEditor;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class AssetMenuCommands
    {
        private const string InspectPath = "Assets/Unity Lens/Inspect";

        [MenuItem(InspectPath, false, 2000)]
        private static void Inspect()
        {
            UnityLensNavigator.OpenInspect(Selection.activeObject);
        }

        [MenuItem(InspectPath, true)]
        private static bool ValidateInspect()
        {
            return MenuContextValidator.CanInspect(Selection.activeObject);
        }
    }
}
