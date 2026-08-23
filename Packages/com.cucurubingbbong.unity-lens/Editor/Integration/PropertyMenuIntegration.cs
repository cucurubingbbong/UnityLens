using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    [InitializeOnLoad]
    internal static class PropertyMenuIntegration
    {
        private const string CopyPathLabel = "Unity Lens/Copy Property Path";

        static PropertyMenuIntegration()
        {
            Register();
        }

        internal static void Register()
        {
            EditorApplication.contextualPropertyMenu -= OnPropertyContextMenu;
            EditorApplication.contextualPropertyMenu += OnPropertyContextMenu;
        }

        internal static void Unregister()
        {
            EditorApplication.contextualPropertyMenu -= OnPropertyContextMenu;
        }

        internal static void CopyPropertyPath(SerializedProperty property)
        {
            if (property == null)
            {
                return;
            }

            EditorGUIUtility.systemCopyBuffer = property.propertyPath;
        }

        private static void OnPropertyContextMenu(GenericMenu menu, SerializedProperty property)
        {
            if (menu == null || property == null)
            {
                return;
            }

            var propertyCopy = property.Copy();
            menu.AddItem(
                new GUIContent(CopyPathLabel),
                false,
                () => CopyPropertyPath(propertyCopy));
        }
    }
}
