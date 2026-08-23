using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal readonly struct ComponentSummary
    {
        internal ComponentSummary(string name, string typeName, Object target)
        {
            Name = name;
            TypeName = typeName;
            Target = target;
        }

        internal string Name { get; }

        internal string TypeName { get; }

        internal Object Target { get; }
    }
}
