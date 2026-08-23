namespace Cucurubingbbong.UnityLens.Editor
{
    internal readonly struct InspectMetadata
    {
        internal InspectMetadata(string label, string value)
        {
            Label = label;
            Value = value;
        }

        internal string Label { get; }

        internal string Value { get; }
    }
}
