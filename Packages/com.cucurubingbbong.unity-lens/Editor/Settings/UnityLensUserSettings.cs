using UnityEditor;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class UnityLensUserSettings
    {
        internal const string LastDestinationKey =
            "Cucurubingbbong.UnityLens.LastDestination";

        internal string LastDestination
        {
            get
            {
                var value = EditorPrefs.GetString(LastDestinationKey, "Inspect");
                return string.IsNullOrEmpty(value) ? "Inspect" : value;
            }
            set
            {
                EditorPrefs.SetString(
                    LastDestinationKey,
                    string.IsNullOrEmpty(value) ? "Inspect" : value);
            }
        }
    }
}
