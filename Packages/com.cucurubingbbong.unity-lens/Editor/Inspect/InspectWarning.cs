namespace Cucurubingbbong.UnityLens.Editor
{
    internal enum InspectWarningSeverity
    {
        Warning,
        Error
    }

    internal readonly struct InspectWarning
    {
        internal InspectWarning(
            string code,
            string message,
            string propertyPath,
            InspectWarningSeverity severity)
        {
            Code = code;
            Message = message;
            PropertyPath = propertyPath ?? string.Empty;
            Severity = severity;
        }

        internal string Code { get; }

        internal string Message { get; }

        internal string PropertyPath { get; }

        internal InspectWarningSeverity Severity { get; }
    }
}
