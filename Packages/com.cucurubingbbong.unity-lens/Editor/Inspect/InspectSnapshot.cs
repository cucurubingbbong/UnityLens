using System;
using System.Collections.Generic;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class InspectSnapshot
    {
        internal static readonly InspectSnapshot Empty = new InspectSnapshot(
            string.Empty,
            string.Empty,
            "No Selection",
            Array.Empty<InspectMetadata>(),
            Array.Empty<ComponentSummary>());

        internal InspectSnapshot(
            string name,
            string typeName,
            string status,
            IReadOnlyList<InspectMetadata> metadata,
            IReadOnlyList<ComponentSummary> components)
        {
            Name = name;
            TypeName = typeName;
            Status = status;
            Metadata = metadata;
            Components = components;
        }

        internal string Name { get; }

        internal string TypeName { get; }

        internal string Status { get; }

        internal IReadOnlyList<InspectMetadata> Metadata { get; }

        internal IReadOnlyList<ComponentSummary> Components { get; }
    }
}
