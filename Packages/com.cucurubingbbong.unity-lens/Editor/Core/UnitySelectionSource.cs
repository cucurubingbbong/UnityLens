using System;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class UnitySelectionSource : ISelectionSource, IDisposable
    {
        internal UnitySelectionSource()
        {
            Selection.selectionChanged += OnSelectionChanged;
        }

        public UnityEngine.Object Current => Selection.activeObject;

        public event Action Changed;

        public void Dispose()
        {
            Selection.selectionChanged -= OnSelectionChanged;
        }

        private void OnSelectionChanged()
        {
            Changed?.Invoke();
        }
    }
}
