using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cucurubingbbong.UnityLens.Editor
{
    internal sealed class InspectView : IInspectView
    {
        private readonly VisualElement emptyState;
        private readonly ScrollView detail;
        private readonly Label objectName;
        private readonly Label objectType;
        private readonly Label status;
        private readonly Label summary;
        private readonly VisualElement metadata;
        private readonly VisualElement warningSection;
        private readonly VisualElement componentSection;
        private readonly ListView warnings;
        private readonly ListView components;
        private List<InspectWarning> warningItems = new List<InspectWarning>();
        private List<ComponentSummary> componentItems = new List<ComponentSummary>();

        internal InspectView(VisualElement root)
        {
            emptyState = root.Q("unity-lens-empty-state");
            detail = root.Q<ScrollView>("unity-lens-detail");
            objectName = root.Q<Label>("unity-lens-object-name");
            objectType = root.Q<Label>("unity-lens-object-type");
            status = root.Q<Label>("unity-lens-status");
            summary = root.Q<Label>("unity-lens-summary");
            metadata = root.Q("unity-lens-metadata");
            warningSection = root.Q("unity-lens-warning-section");
            componentSection = root.Q("unity-lens-component-section");
            warnings = root.Q<ListView>("unity-lens-warnings");
            components = root.Q<ListView>("unity-lens-components");

            ConfigureWarningList();
            ConfigureComponentList();
        }

        public void Render(InspectSnapshot snapshot)
        {
            var hasTarget = snapshot != null && !string.IsNullOrEmpty(snapshot.Name);
            emptyState.style.display = hasTarget ? DisplayStyle.None : DisplayStyle.Flex;
            detail.style.display = hasTarget ? DisplayStyle.Flex : DisplayStyle.None;

            if (!hasTarget)
            {
                return;
            }

            objectName.text = snapshot.Name;
            objectType.text = snapshot.TypeName;
            status.text = snapshot.Status;
            status.EnableInClassList("unity-lens-status--healthy", snapshot.Warnings.Count == 0);
            status.EnableInClassList("unity-lens-status--warning", snapshot.Warnings.Count > 0);
            summary.text = $"{snapshot.Components.Count} components  ·  {snapshot.Warnings.Count} warnings";

            RenderMetadata(snapshot.Metadata);

            warningItems = new List<InspectWarning>(snapshot.Warnings);
            warnings.itemsSource = warningItems;
            warnings.style.height = Mathf.Max(42, warningItems.Count * 38 + 2);
            warnings.RefreshItems();
            warningSection.style.display = warningItems.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;

            componentItems = new List<ComponentSummary>(snapshot.Components);
            components.itemsSource = componentItems;
            components.style.height = Mathf.Max(34, componentItems.Count * 30 + 2);
            components.RefreshItems();
            componentSection.style.display = componentItems.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void ConfigureWarningList()
        {
            warnings.selectionType = SelectionType.None;
            warnings.virtualizationMethod = CollectionVirtualizationMethod.FixedHeight;
            warnings.fixedItemHeight = 38;
            warnings.makeItem = () =>
            {
                var row = new VisualElement();
                row.AddToClassList("unity-lens-warning-row");
                var marker = new Label("!");
                marker.AddToClassList("unity-lens-warning-row__marker");
                row.Add(marker);
                var label = new Label { name = "warning-text" };
                label.AddToClassList("unity-lens-warning-row__text");
                row.Add(label);
                return row;
            };
            warnings.bindItem = (element, index) =>
            {
                var warning = warningItems[index];
                var suffix = string.IsNullOrEmpty(warning.PropertyPath)
                    ? string.Empty
                    : $"  ·  {warning.PropertyPath}";
                element.Q<Label>("warning-text").text = warning.Message + suffix;
            };
        }

        private void ConfigureComponentList()
        {
            components.selectionType = SelectionType.Single;
            components.virtualizationMethod = CollectionVirtualizationMethod.FixedHeight;
            components.fixedItemHeight = 30;
            components.makeItem = () =>
            {
                var row = new VisualElement();
                row.AddToClassList("unity-lens-component-row");
                var icon = new Label("●");
                icon.AddToClassList("unity-lens-component-row__icon");
                row.Add(icon);
                var name = new Label { name = "component-name" };
                name.AddToClassList("unity-lens-component-row__name");
                row.Add(name);
                var hint = new Label("Open in Inspector");
                hint.AddToClassList("unity-lens-component-row__hint");
                row.Add(hint);
                return row;
            };
            components.bindItem = (element, index) =>
            {
                element.Q<Label>("component-name").text = componentItems[index].TypeName;
            };
            components.itemsChosen += OnComponentsChosen;
        }

        private void RenderMetadata(IReadOnlyList<InspectMetadata> items)
        {
            metadata.Clear();
            foreach (var item in items)
            {
                var row = new VisualElement();
                row.AddToClassList("unity-lens-metadata-row");

                var label = new Label(item.Label);
                label.AddToClassList("unity-lens-metadata-label");
                row.Add(label);

                var value = new Label(item.Value);
                value.tooltip = item.Value;
                value.AddToClassList("unity-lens-metadata-value");
                row.Add(value);

                metadata.Add(row);
            }
        }

        private static void OnComponentsChosen(IEnumerable chosenItems)
        {
            foreach (var item in chosenItems)
            {
                if (item is ComponentSummary component && component.Target)
                {
                    Selection.activeObject = component.Target;
                    EditorGUIUtility.PingObject(component.Target);
                    return;
                }
            }
        }
    }
}
