using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class InspectService
    {
        private readonly ObjectWarningAnalyzer warningAnalyzer;

        internal InspectService()
            : this(new ObjectWarningAnalyzer())
        {
        }

        internal InspectService(ObjectWarningAnalyzer warningAnalyzer)
        {
            this.warningAnalyzer = warningAnalyzer;
        }

        internal InspectSnapshot Inspect(SelectionContext context)
        {
            if (!context.Target || context.Kind == SelectionKind.None)
            {
                return InspectSnapshot.Empty;
            }

            switch (context.Kind)
            {
                case SelectionKind.SceneGameObject:
                    return InspectGameObject((GameObject)context.Target, "GameObject");
                case SelectionKind.Component:
                    var component = (Component)context.Target;
                    return component && component.gameObject
                        ? InspectGameObject(component.gameObject, component.GetType().Name)
                        : InspectSnapshot.Empty;
                case SelectionKind.PersistentAsset:
                    return InspectAsset(context.Target);
                default:
                    return new InspectSnapshot(
                        context.DisplayName,
                        context.Target.GetType().Name,
                        "Unsupported",
                        Array.Empty<InspectMetadata>(),
                        Array.Empty<ComponentSummary>(),
                        Array.Empty<InspectWarning>());
            }
        }

        private InspectSnapshot InspectGameObject(GameObject target, string typeName)
        {
            var componentObjects = target.GetComponents<Component>();
            var components = new List<ComponentSummary>(componentObjects.Length);

            foreach (var component in componentObjects)
            {
                if (!component)
                {
                    continue;
                }

                var componentType = component.GetType().Name;
                components.Add(new ComponentSummary(componentType, componentType, component));
            }

            var layerName = LayerMask.LayerToName(target.layer);
            if (string.IsNullOrEmpty(layerName))
            {
                layerName = target.layer.ToString();
            }

            var sceneName = target.scene.IsValid() && !string.IsNullOrEmpty(target.scene.name)
                ? target.scene.name
                : "Unsaved Scene";

            var metadata = new[]
            {
                new InspectMetadata("Active", target.activeSelf ? "Yes" : "No"),
                new InspectMetadata("Tag", target.tag),
                new InspectMetadata("Layer", layerName),
                new InspectMetadata("Scene", sceneName),
                new InspectMetadata("Components", componentObjects.Length.ToString())
            };

            var warnings = warningAnalyzer.Analyze(target);
            return new InspectSnapshot(
                target.name,
                typeName,
                warnings.Count == 0 ? "Healthy" : "Warning",
                metadata,
                components,
                warnings);
        }

        private InspectSnapshot InspectAsset(UnityEngine.Object target)
        {
            var path = AssetDatabase.GetAssetPath(target);
            var metadata = new[]
            {
                new InspectMetadata("Path", path),
                new InspectMetadata("Type", target.GetType().Name)
            };

            var warnings = warningAnalyzer.Analyze(target);
            return new InspectSnapshot(
                target.name,
                target.GetType().Name,
                warnings.Count == 0 ? "Healthy" : "Warning",
                metadata,
                Array.Empty<ComponentSummary>(),
                warnings);
        }
    }
}
