using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class SelectionContextFactory
    {
        internal static SelectionContext Create(Object target)
        {
            if (!target)
            {
                return new SelectionContext(null, SelectionKind.None, string.Empty);
            }

            if (EditorUtility.IsPersistent(target))
            {
                return new SelectionContext(target, SelectionKind.PersistentAsset, target.name);
            }

            if (target is GameObject)
            {
                return new SelectionContext(target, SelectionKind.SceneGameObject, target.name);
            }

            if (target is Component component)
            {
                return new SelectionContext(target, SelectionKind.Component, component.GetType().Name);
            }

            return new SelectionContext(target, SelectionKind.Unsupported, target.name);
        }
    }
}
