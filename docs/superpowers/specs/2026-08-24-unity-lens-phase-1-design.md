# Unity Lens Phase 1 Design

## Goal

Unity Lens is an editor-only Unity package that helps developers understand the currently selected GameObject, Component, or asset without replacing Unity's existing Hierarchy, Project, or Inspector workflows. Phase 1 delivers the package foundation, the UI Toolkit dashboard, Smart Inspect, and context-menu entry points.

## Product principles

- Keep Unity's existing selection and Inspector workflows intact.
- Do not add runtime dependencies, network features, analytics, or AI features.
- Show summarized information instead of rebuilding the Inspector.
- Run expensive work only after an explicit user action or a relevant editor event.
- Report only problems that can be identified deterministically.
- Keep UI code separate from object inspection and warning analysis.
- Make the package removable without leaving scene or asset changes behind.

## Repository and compatibility

The repository is a Unity 6.0 verification project containing an embedded package at `Packages/com.cucurubingbbong.unity-lens`. This keeps the project directly runnable for portfolio review while allowing installation from Git with the package path query. The first complete release is version `1.0.0`.

The verification editor is Unity `6000.0.62f1`, which is installed locally. The package targets Unity `2022.3` or newer and must avoid APIs unavailable in that version. Compatibility is validated in Unity 6.0 first and in the locally installed Unity `2022.3.62f2` before claiming 2022.3 support.

The package contains editor-only assemblies. A runtime assembly is not created during Phase 1.

## Phase 1 scope

Phase 1 includes:

- Package metadata, editor assembly definitions, and editor test assembly.
- `Window > Unity Lens` dashboard built with UI Toolkit, UXML, and USS.
- Selection tracking for GameObjects, Components, and persistent assets.
- Smart Inspect summaries for supported selections.
- GameObject component lists with navigation back to Unity's Inspector.
- Deterministic warnings for missing scripts and broken serialized object references.
- `GameObject > Unity Lens > Inspect` Hierarchy integration.
- `Assets > Unity Lens > Inspect` Project Window integration.
- `Unity Lens > Copy Property Path` in serialized-property context menus.
- Empty, unsupported, and stale-selection states.
- Editor tests for selection classification, summary creation, warning analysis, filtering, and navigation requests.
- User-facing installation, usage, and architecture documentation.

Phase 1 excludes reference search, dependency search, change tracking, snapshots, runtime watch, compare, and bookmarks. The dashboard may show these destinations as unavailable navigation items, but it must not imitate working features or persist their data.

## Architecture

### Composition root

`UnityLensWindow` creates the UI and composes concrete editor services. It does not inspect Unity objects itself. It subscribes to a presenter and disposes subscriptions when the window is disabled or rebuilt after a domain reload.

### Selection

`UnitySelectionSource` adapts `Selection.selectionChanged` and exposes the selected `UnityEngine.Object`. `SelectionContextFactory` converts that object into a `SelectionContext` with one of these kinds:

- None
- Scene GameObject
- Component
- Persistent Asset
- Unsupported

The context stores the live Unity object only for the current inspection request. Persistent storage uses an asset GUID or `GlobalObjectId` string rather than an instance ID.

### Inspection

`InspectService` receives a `SelectionContext` and creates an `InspectSnapshot`. The snapshot contains plain display data:

- Display name and object type
- Scene, asset path, tag, layer, and active state when applicable
- Component summaries
- Script and reference counts where they can be obtained without a project-wide scan
- Deterministic warnings
- Navigation targets represented separately from display text

`GameObjectInspector` and `AssetInspector` handle their respective Unity object shapes. They may use `SerializedObject` and `SerializedProperty`, but no UI element traverses serialized data directly.

### Warning analysis

`ObjectWarningAnalyzer` coordinates small warning rules. Phase 1 contains only:

- `MissingScriptWarningRule`, based on Unity's missing-script API.
- `MissingObjectReferenceWarningRule`, where a serialized object-reference property has no object value but retains a non-zero reference instance ID.

Rules return warning records and do not log exceptions. Unsupported, disposed, unloaded, or inaccessible objects produce an unavailable snapshot or skip the affected rule.

### Presentation

`InspectPresenter` listens for selection changes and explicit inspect requests. It asks `InspectService` for a snapshot, then sends the result to `InspectView`. Repeated requests for the same unchanged object may reuse the last snapshot, but Phase 1 does not introduce a global cache.

`UnityLensNavigator` owns the active dashboard destination. Context-menu commands open the window, select Inspect, and submit the selected object. Navigation state is not distributed across views.

### Integrations

- `HierarchyMenuCommands` defines GameObject menu items and validation.
- `AssetMenuCommands` defines Project Window menu items and validation.
- `PropertyMenuIntegration` subscribes once to `EditorApplication.contextualPropertyMenu`, copies the property before capturing it, and adds only `Unity Lens/Copy Property Path` in Phase 1.

Integration classes only validate context and send requests to the navigator. They contain no inspection logic.

## Data flow

```text
Unity Selection or context-menu command
                 |
                 v
         SelectionContextFactory
                 |
                 v
            InspectService
          /        |        \
GameObject    Asset data    Warning rules
 inspector                   |
          \        |        /
                 v
          InspectSnapshot
                 |
                 v
          InspectPresenter
                 |
                 v
        UI Toolkit InspectView
```

A component-row activation sends a navigation request back through `UnityLensNavigator`. The navigator selects or pings the actual Unity object using public editor APIs; it does not open or replace a custom Inspector.

## UI design

The dashboard uses a restrained two-column editor-tool layout:

- A narrow sidebar, approximately 136 pixels at normal width.
- A content header containing the selected object name, type, and settings action.
- A scrollable Inspect page with a compact summary, status row, warning list, and component list.
- Unity-provided controls and editor icons wherever practical.
- USS classes for spacing, hierarchy, status, responsive behavior, and reusable rows.
- No emoji icons, gradients, decorative graphs, or web-dashboard card grids.

At narrow widths, sidebar labels collapse before the content becomes unusable. Long object names and metadata use ellipsis. The content region scrolls vertically, while the header and navigation remain stable.

The empty state says what to select and does not render an empty list. Stale or deleted targets return to the empty state without throwing. Warning and error colors are accents, not panel backgrounds.

## State and persistence

Phase 1 stores only user preferences such as the last active destination. These values use `EditorPrefs` with package-prefixed keys. The dashboard does not create project data, modify scenes, or write to assets.

Later project data such as bookmarks and snapshots will use a project-scoped store designed in their own phase. Change history will not be mixed with Phase 1 user preferences.

## Performance

- Selection changes trigger one inspection pass; there is no per-frame polling.
- Phase 1 never performs a full `AssetDatabase` scan.
- Serialized traversal is limited to the selected object and its components.
- UI lists use `ListView` so visible rows are recycled.
- `RefreshItems` is preferred over rebuilding the entire list when the data shape is unchanged.
- Reflection, if needed for display metadata, is cached by type and kept outside the view.

Reference scanning in Phase 2 will use a cancellable incremental job on `EditorApplication.update`, `UnityEditor.Progress`, dependency candidates, and an invalidation index driven by asset changes. That cache is deliberately not implemented in Phase 1.

## Error handling and editor lifecycle

All subscriptions are paired with unsubscription and tolerate repeated initialization after domain reload. Inspection checks Unity's overloaded null semantics before serialized access. Scene unloads, asset deletion, Prefab Stage closure, and selection changes during a render result in a new or empty snapshot.

Unexpected per-object inspection failures are isolated to that inspection result. Unity Lens must not swallow exceptions that indicate a package programming error during tests, but its normal editor integration must not repeatedly throw into the Console.

Phase 1 does not modify inspected Unity objects, so it does not call `Undo.RecordObject`. Future features that mutate objects, including safe change reverts, must integrate with Unity Undo as a separate design.

## Testing

Development follows test-first cycles. Editor tests cover real behavior rather than UI implementation details.

- Selection kind classification for null, GameObject, Component, and persistent asset.
- Summary fields for GameObjects and assets.
- Component ordering and navigation targets.
- Missing-script detection.
- Broken-reference detection without reporting valid null fields.
- Stale and destroyed selection handling.
- Menu validation for supported and unsupported contexts.
- Presenter state for empty, populated, and unavailable snapshots.
- Search and filtering logic when lists are introduced.

UXML/USS smoke tests verify required named elements and stylesheet loading. A manual visual verification pass covers dark theme, light theme, normal width, narrow width, long names, empty state, warning state, and component navigation. Passing contract tests alone is not sufficient for UI acceptance.

## Proposed package layout

```text
Packages/com.cucurubingbbong.unity-lens/
├── package.json
├── README.md
├── CHANGELOG.md
├── LICENSE.md
├── Editor/
│   ├── Core/
│   ├── Inspect/
│   ├── Integration/
│   ├── Settings/
│   ├── UI/
│   └── Cucurubingbbong.UnityLens.Editor.asmdef
├── Tests/Editor/
│   └── Cucurubingbbong.UnityLens.Editor.Tests.asmdef
├── Samples~/
└── Documentation~/
```

The root Unity project contains only verification assets and project settings needed to open, test, and demonstrate the package.

## Delivery and repository conventions

The GitHub repository is named `UnityLens`, is public, and uses `main` as its default branch. Its description is `Unity 객체의 상태와 참조 관계를 빠르게 확인하는 Editor 확장 도구`.

Commits are small, change-focused, and use the owner's established concise Korean style, for example `기본 세팅`, `인스펙트 구조`, `에디터 메뉴 추가`, and `UI 정리`. Commit messages describe the actual changes and do not fabricate authorship or history.

The README explains installation through a Git URL with the package path, supported Unity versions after verification, features available in the current phase, screenshots, architecture choices, known limitations, and the roadmap.

## Implementation order

1. Create the Unity verification project and embedded package metadata.
2. Establish editor and test assemblies with a passing baseline.
3. Implement selection classification through test-first cycles.
4. Implement snapshots and deterministic warning rules through test-first cycles.
5. Build the UI Toolkit shell and Inspect presenter.
6. Add Hierarchy, Project Window, and property-context integrations.
7. Verify lifecycle and stale-object behavior.
8. Run editor tests and visual verification in Unity 6.0.
9. Validate the package in Unity 2022.3 before advertising compatibility.
10. Complete user documentation, screenshots, and repository metadata.
