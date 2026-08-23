using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class HierarchyMenuCommands
    {
        private const string InspectPath = "GameObject/Unity Lens/Inspect";

        [MenuItem(InspectPath, false, 49)]
        private static void Inspect(MenuCommand command)
        {
            UnityLensNavigator.OpenInspect(command.context as Object ?? Selection.activeObject);
        }

        [MenuItem(InspectPath, true)]
        private static bool ValidateInspect(MenuCommand command)
        {
            return MenuContextValidator.CanInspect(
                command.context as Object ?? Selection.activeObject);
        }
    }
}
