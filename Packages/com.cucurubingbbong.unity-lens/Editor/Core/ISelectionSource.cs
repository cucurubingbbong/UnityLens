using System;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal interface ISelectionSource
    {
        UnityEngine.Object Current { get; }

        event Action Changed;
    }
}
