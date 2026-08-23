# Unity Lens Phase 1 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a distributable editor-only Unity package with a UI Toolkit dashboard, Smart Inspect, deterministic warnings, and Unity context-menu integrations.

**Architecture:** A Unity 6 verification project embeds `com.cucurubingbbong.unity-lens`. Selection, inspection, warning analysis, presentation, and Unity integrations remain separate; UI code renders plain snapshots and never scans Unity objects directly.

**Tech Stack:** Unity 6000.0.62f1, compatibility target Unity 2022.3.62f2, C#, UI Toolkit, UXML, USS, Unity Test Framework, GitHub.

**Spec:** `docs/superpowers/specs/2026-08-24-unity-lens-phase-1-design.md`

## Global Constraints

- The package is editor-only and adds no runtime assembly or runtime dependency.
- Do not add AI, networking, analytics, a replacement Inspector, or per-frame project scanning.
- Use namespace `Cucurubingbbong.UnityLens.Editor` and package name `com.cucurubingbbong.unity-lens`.
- Use public Unity APIs available in Unity 2022.3 when claiming 2022.3 compatibility.
- UI uses UI Toolkit with UXML and USS; C# must not contain large blocks of inline styling.
- Only missing scripts and provably broken serialized object references are warning conditions in Phase 1.
- User preferences use package-prefixed `EditorPrefs` keys; Phase 1 writes no scene, asset, or project data.
- Every production behavior follows a red-green-refactor cycle.
- Commit messages use concise Korean phrases matching the repository owner's existing history.
- Visual acceptance covers dark theme, light theme, narrow width, long names, empty state, warning state, and component navigation.

---

## File map

```text
.gitignore                                              Unity-generated exclusions
ProjectSettings/ProjectVersion.txt                     Verification editor version
Packages/manifest.json                                 Verification project dependencies
Packages/com.cucurubingbbong.unity-lens/package.json   UPM metadata
Packages/com.cucurubingbbong.unity-lens/Editor/Core/  Selection and navigation state
Packages/com.cucurubingbbong.unity-lens/Editor/Inspect/ Snapshot and warning creation
Packages/com.cucurubingbbong.unity-lens/Editor/UI/    Window, presenter, UXML, and USS
Packages/com.cucurubingbbong.unity-lens/Editor/Integration/ Unity menu adapters
Packages/com.cucurubingbbong.unity-lens/Editor/Settings/ User-only settings
Packages/com.cucurubingbbong.unity-lens/Tests/Editor/ Editor tests
Packages/com.cucurubingbbong.unity-lens/Documentation~/ User documentation and images
Assets/UnityLens.Demo/                                 Verification-only sample assets
README.md                                               Portfolio landing page
```

### Task 1: Verification project and package foundation

**Files:**
- Create: `.gitignore`
- Create: `ProjectSettings/ProjectVersion.txt`
- Create: `Packages/manifest.json`
- Create: `Packages/com.cucurubingbbong.unity-lens/package.json`
- Create: `Packages/com.cucurubingbbong.unity-lens/CHANGELOG.md`
- Create: `Packages/com.cucurubingbbong.unity-lens/LICENSE.md`
- Create: `Packages/com.cucurubingbbong.unity-lens/Editor/Cucurubingbbong.UnityLens.Editor.asmdef`
- Create: `Packages/com.cucurubingbbong.unity-lens/Editor/AssemblyInfo.cs`
- Create: `Packages/com.cucurubingbbong.unity-lens/Tests/Editor/Cucurubingbbong.UnityLens.Editor.Tests.asmdef`
- Create: `Packages/com.cucurubingbbong.unity-lens/Tests/Editor/PackageAssemblyTests.cs`
- Create: `Packages/com.cucurubingbbong.unity-lens/Editor/Core/UnityLensPackage.cs`

**Interfaces:**
- Produces: `internal static class UnityLensPackage` with `const string Version = "1.0.0"`.
- Produces: editor assembly `Cucurubingbbong.UnityLens.Editor` and test assembly `Cucurubingbbong.UnityLens.Editor.Tests`.

- [ ] **Step 1: Create the minimal Unity project and package manifests**

Set `ProjectVersion.txt` to `6000.0.62f1`. Set the package manifest fields to:

```json
{
  "name": "com.cucurubingbbong.unity-lens",
  "version": "1.0.0",
  "displayName": "Unity Lens",
  "description": "Inspect Unity object state and editor context without leaving the existing workflow.",
  "unity": "2022.3",
  "keywords": ["editor", "inspection", "references", "debugging"],
  "author": { "name": "cucurubingbbong" }
}
```

Reference `com.unity.test-framework` from `Packages/manifest.json`. Configure the production asmdef for the Editor platform and the test asmdef with `optionalUnityReferences: ["TestAssemblies"]` plus a reference to the production assembly.

- [ ] **Step 2: Write the failing package assembly test**

```csharp
using NUnit.Framework;

namespace Cucurubingbbong.UnityLens.Editor.Tests
{
    public sealed class PackageAssemblyTests
    {
        [Test]
        public void Version_matches_package_manifest()
        {
            Assert.That(UnityLensPackage.Version, Is.EqualTo("1.0.0"));
        }
    }
}
```

- [ ] **Step 3: Run the editor test and confirm the expected red state**

Run Unity in batch mode with `-runTests -testPlatform EditMode`, writing XML to `Artifacts/EditModeResults.xml` and logs to `Artifacts/EditMode.log`.

Expected: compilation fails because `UnityLensPackage` does not exist.

- [ ] **Step 4: Add the minimal package marker**

```csharp
namespace Cucurubingbbong.UnityLens.Editor
{
    internal static class UnityLensPackage
    {
        internal const string Version = "1.0.0";
    }
}
```

Add `[assembly: InternalsVisibleTo("Cucurubingbbong.UnityLens.Editor.Tests")]` in `Editor/AssemblyInfo.cs` so tests can access internal package types without expanding the public API.

- [ ] **Step 5: Run tests and commit**

Expected: one test passes, Unity reports no compilation errors, and Unity generates required `.meta` files.

```powershell
git add .gitignore ProjectSettings Packages
git commit -m "기본 세팅"
git push
```

### Task 2: Selection context

**Files:**
- Create: `Editor/Core/SelectionKind.cs`
- Create: `Editor/Core/SelectionContext.cs`
- Create: `Editor/Core/SelectionContextFactory.cs`
- Create: `Tests/Editor/Core/SelectionContextFactoryTests.cs`

**Interfaces:**
- Produces: `enum SelectionKind { None, SceneGameObject, Component, PersistentAsset, Unsupported }`.
- Produces: `readonly struct SelectionContext` with `Object Target`, `SelectionKind Kind`, `string DisplayName`.
- Produces: `SelectionContext SelectionContextFactory.Create(Object target)`.

- [ ] **Step 1: Write selection classification tests**

```csharp
[Test]
public void Null_selection_is_none()
{
    Assert.That(SelectionContextFactory.Create(null).Kind, Is.EqualTo(SelectionKind.None));
}

[Test]
public void GameObject_selection_is_scene_game_object()
{
    var target = new GameObject("Player");
    try
    {
        var context = SelectionContextFactory.Create(target);
        Assert.That(context.Kind, Is.EqualTo(SelectionKind.SceneGameObject));
        Assert.That(context.DisplayName, Is.EqualTo("Player"));
    }
    finally
    {
        Object.DestroyImmediate(target);
    }
}

[Test]
public void Component_selection_is_component()
{
    var target = new GameObject("Player");
    try
    {
        Assert.That(SelectionContextFactory.Create(target.transform).Kind, Is.EqualTo(SelectionKind.Component));
    }
    finally
    {
        Object.DestroyImmediate(target);
    }
}
```

Create a temporary `ScriptableObject` asset in `Assets/UnityLens.Tests.Temp`, assert `PersistentAsset`, and delete the asset in teardown.

```csharp
private sealed class TestAsset : ScriptableObject { }

[Test]
public void Persistent_asset_selection_is_asset()
{
    const string folder = "Assets/UnityLens.Tests.Temp";
    const string path = folder + "/Selection.asset";
    AssetDatabase.CreateFolder("Assets", "UnityLens.Tests.Temp");
    var target = ScriptableObject.CreateInstance<TestAsset>();
    AssetDatabase.CreateAsset(target, path);
    try
    {
        Assert.That(SelectionContextFactory.Create(target).Kind, Is.EqualTo(SelectionKind.PersistentAsset));
    }
    finally
    {
        AssetDatabase.DeleteAsset(folder);
    }
}
```

- [ ] **Step 2: Run the focused tests**

Expected: compilation fails because the selection types do not exist.

- [ ] **Step 3: Implement the smallest selection model**

Use `EditorUtility.IsPersistent(target)` before generic type fallbacks. Treat non-persistent `GameObject` and `Component` separately. Destroyed Unity objects are classified as `None` through Unity's overloaded null check.

- [ ] **Step 4: Run focused and full editor tests**

Expected: all selection tests and the package assembly test pass.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.cucurubingbbong.unity-lens/Editor/Core Packages/com.cucurubingbbong.unity-lens/Tests/Editor/Core
git commit -m "선택 정보 분리"
git push
```

### Task 3: Inspect snapshots and component summaries

**Files:**
- Create: `Editor/Inspect/InspectSnapshot.cs`
- Create: `Editor/Inspect/InspectMetadata.cs`
- Create: `Editor/Inspect/ComponentSummary.cs`
- Create: `Editor/Inspect/InspectService.cs`
- Create: `Tests/Editor/Inspect/InspectServiceTests.cs`

**Interfaces:**
- Produces: `sealed class InspectSnapshot` with `Name`, `TypeName`, `Status`, `Metadata`, and `Components` read-only collections plus `static InspectSnapshot Empty`.
- Produces: `readonly struct InspectMetadata` with `Label` and `Value`.
- Produces: `readonly struct ComponentSummary` with `Name`, `TypeName`, `Object Target`.
- Produces: `InspectSnapshot InspectService.Inspect(SelectionContext context)`.

- [ ] **Step 1: Write failing GameObject and asset snapshot tests**

```csharp
[Test]
public void GameObject_snapshot_contains_identity_and_components()
{
    var target = new GameObject("Player");
    target.AddComponent<BoxCollider>();
    try
    {
        var snapshot = new InspectService().Inspect(SelectionContextFactory.Create(target));
        Assert.That(snapshot.Name, Is.EqualTo("Player"));
        Assert.That(snapshot.TypeName, Is.EqualTo("GameObject"));
        Assert.That(snapshot.Components.Select(item => item.TypeName),
            Is.EqualTo(new[] { "Transform", "BoxCollider" }));
    }
    finally
    {
        Object.DestroyImmediate(target);
    }
}
```

Add tests for active state, tag, layer, Component selection resolving its owner, persistent asset type/path, and `SelectionKind.None` returning `InspectSnapshot.Empty`.

- [ ] **Step 2: Run focused tests**

Expected: compilation fails because snapshot types and `InspectService` are absent.

- [ ] **Step 3: Implement snapshot creation**

Use `GetComponents<Component>()` and preserve Unity component order. Skip null component entries in the component summary because missing scripts are reported separately. Use `AssetDatabase.GetAssetPath` for persistent assets. Keep metadata as ordered `InspectMetadata` rows rather than a dictionary so UI order remains intentional.

- [ ] **Step 4: Run tests and refactor names only after green**

Expected: all editor tests pass without warnings from leaked temporary objects or assets.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.cucurubingbbong.unity-lens/Editor/Inspect Packages/com.cucurubingbbong.unity-lens/Tests/Editor/Inspect
git commit -m "인스펙트 구조"
git push
```

### Task 4: Deterministic warning analysis

This task implements the Phase 1 Missing Script and Missing Object Reference definitions from the design.

**Files:**
- Create: `Editor/Inspect/InspectWarning.cs`
- Create: `Editor/Inspect/MissingScriptWarningRule.cs`
- Create: `Editor/Inspect/MissingObjectReferenceWarningRule.cs`
- Create: `Editor/Inspect/ObjectWarningAnalyzer.cs`
- Modify: `Editor/Inspect/InspectSnapshot.cs`
- Modify: `Editor/Inspect/InspectService.cs`
- Create: `Tests/Editor/Inspect/ObjectWarningAnalyzerTests.cs`

**Interfaces:**
- Produces: `enum InspectWarningSeverity { Warning, Error }`.
- Produces: `readonly struct InspectWarning` with `Code`, `Message`, `PropertyPath`, `Severity`.
- Produces: `IReadOnlyList<InspectWarning> ObjectWarningAnalyzer.Analyze(Object target)`.
- Produces: `bool MissingObjectReferenceWarningRule.IsBroken(Object value, int instanceId)`.
- Extends: `InspectSnapshot.Warnings` as `IReadOnlyList<InspectWarning>`.

- [ ] **Step 1: Write failing warning-rule tests**

```csharp
[TestCase(0, false)]
[TestCase(42, true)]
public void Null_reference_is_broken_only_when_instance_id_remains(int instanceId, bool expected)
{
    Assert.That(MissingObjectReferenceWarningRule.IsBroken(null, instanceId), Is.EqualTo(expected));
}

[Test]
public void Missing_script_count_becomes_one_warning()
{
    var rule = new MissingScriptWarningRule(_ => 2);
    var target = new GameObject("Broken");
    try
    {
        var warnings = rule.Analyze(target);
        Assert.That(warnings, Has.Count.EqualTo(1));
        Assert.That(warnings[0].Code, Is.EqualTo("missing-script"));
        Assert.That(warnings[0].Message, Does.Contain("2"));
    }
    finally
    {
        Object.DestroyImmediate(target);
    }
}
```

Add tests proving valid null fields are ignored, the root `m_Script` property is ignored, arrays are traversed, and destroyed targets return no warnings.

```csharp
[Test]
public void Zero_instance_id_is_a_valid_null_reference()
{
    Assert.That(MissingObjectReferenceWarningRule.IsBroken(null, 0), Is.False);
}

[Test]
public void Existing_object_is_not_a_broken_reference()
{
    var target = ScriptableObject.CreateInstance<ReferenceHolder>();
    try
    {
        Assert.That(MissingObjectReferenceWarningRule.IsBroken(target, target.GetInstanceID()), Is.False);
    }
    finally
    {
        Object.DestroyImmediate(target);
    }
}

[Test]
public void Destroyed_target_returns_no_warnings()
{
    var target = ScriptableObject.CreateInstance<ReferenceHolder>();
    Object.DestroyImmediate(target);
    Assert.That(new ObjectWarningAnalyzer().Analyze(target), Is.Empty);
}

private sealed class ReferenceHolder : ScriptableObject
{
    public Object target;
    public Object[] targets;
}
```

Use an asset-backed `ReferenceHolder` YAML fixture containing one deleted GUID reference to assert that the scanner reports `target` and `targets.Array.data[0]`, while ignoring `m_Script`. Delete the fixture folder in teardown so tests leave the project clean.

- [ ] **Step 2: Run focused tests**

Expected: compilation fails because warning types do not exist.

- [ ] **Step 3: Implement missing-script and broken-reference rules**

The default missing-script counter calls `GameObjectUtility.GetMonoBehavioursWithMissingScriptCount`. The reference rule walks visible and hidden serialized properties, considers only `SerializedPropertyType.ObjectReference`, and copies the property path into the warning record. It does not mutate or apply the `SerializedObject`.

- [ ] **Step 4: Attach warnings to snapshots and run all tests**

Construct one `ObjectWarningAnalyzer` per `InspectService`, and place warning records into the resulting snapshot. Expected: all editor tests pass.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.cucurubingbbong.unity-lens/Editor/Inspect Packages/com.cucurubingbbong.unity-lens/Tests/Editor/Inspect
git commit -m "경고 처리"
git push
```

### Task 5: Dashboard presenter and UI Toolkit view

**Files:**
- Create: `Editor/Core/ISelectionSource.cs`
- Create: `Editor/Core/UnitySelectionSource.cs`
- Create: `Editor/UI/IInspectView.cs`
- Create: `Editor/UI/InspectPresenter.cs`
- Create: `Editor/UI/UnityLensWindow.cs`
- Create: `Editor/UI/UnityLensWindow.uxml`
- Create: `Editor/UI/UnityLensWindow.uss`
- Create: `Editor/UI/InspectView.cs`
- Create: `Tests/Editor/UI/InspectPresenterTests.cs`
- Create: `Tests/Editor/UI/UnityLensViewAssetTests.cs`

**Interfaces:**
- Produces: `ISelectionSource.Current`, `event Action Changed`.
- Produces: `IInspectView.Render(InspectSnapshot snapshot)`.
- Produces: `InspectPresenter.Refresh()` and `InspectPresenter.Dispose()`.
- Produces: `[MenuItem("Window/Unity Lens")] UnityLensWindow.Open()`.

- [ ] **Step 1: Write failing presenter tests**

```csharp
[Test]
public void Refresh_renders_current_selection_snapshot()
{
    var gameObject = new GameObject("Player");
    try
    {
        var source = new FakeSelectionSource(gameObject);
        var view = new RecordingInspectView();
        using (var presenter = new InspectPresenter(source, new InspectService(), view))
        {
            presenter.Refresh();
            Assert.That(view.LastSnapshot.Name, Is.EqualTo("Player"));
        }
    }
    finally
    {
        Object.DestroyImmediate(gameObject);
    }
}
```

Add tests for changed selection, empty selection, and `Dispose` stopping future renders.

- [ ] **Step 2: Run presenter tests**

Expected: compilation fails because selection source, view, and presenter types are missing.

- [ ] **Step 3: Implement presenter and selection adapter**

`UnitySelectionSource` subscribes to `Selection.selectionChanged` in its constructor and unsubscribes in `Dispose`. `InspectPresenter` owns no static state and ignores callbacks after disposal.

```csharp
internal sealed class UnitySelectionSource : ISelectionSource, IDisposable
{
    internal UnitySelectionSource()
    {
        Selection.selectionChanged += OnSelectionChanged;
    }

    public Object Current => Selection.activeObject;
    public event Action Changed;

    private void OnSelectionChanged() => Changed?.Invoke();

    public void Dispose()
    {
        Selection.selectionChanged -= OnSelectionChanged;
    }
}
```

- [ ] **Step 4: Write failing UXML smoke tests**

```csharp
[Test]
public void Window_layout_contains_required_regions()
{
    var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
        "Packages/com.cucurubingbbong.unity-lens/Editor/UI/UnityLensWindow.uxml");
    Assert.That(tree, Is.Not.Null);
    var root = tree.CloneTree();
    Assert.That(root.Q("unity-lens-sidebar"), Is.Not.Null);
    Assert.That(root.Q("unity-lens-content"), Is.Not.Null);
    Assert.That(root.Q("unity-lens-empty-state"), Is.Not.Null);
    Assert.That(root.Q<ListView>("unity-lens-components"), Is.Not.Null);
}
```

Expected: test fails because the UXML asset is absent.

- [ ] **Step 5: Create the UI assets and view**

The UXML contains toolbar, compact sidebar, content header, metadata region, warning `ListView`, component `ListView`, and empty state. USS defines 6/8 pixel small gaps, 12/16 pixel section padding, restrained warning accents, ellipsis, and a narrow-width class. `InspectView` binds snapshots and uses `RefreshItems`; row callbacks select and ping the real component.

- [ ] **Step 6: Run tests, open the window, and commit**

Run editor tests, then open `Window > Unity Lens` in Unity 6000.0.62f1 and verify the empty and populated states render without Console errors.

```powershell
git add Packages/com.cucurubingbbong.unity-lens/Editor/Core Packages/com.cucurubingbbong.unity-lens/Editor/UI Packages/com.cucurubingbbong.unity-lens/Tests/Editor/UI
git commit -m "대시보드 추가"
git push
```

### Task 6: Unity menu integration and user settings

**Files:**
- Create: `Editor/Core/UnityLensNavigator.cs`
- Create: `Editor/Integration/MenuContextValidator.cs`
- Create: `Editor/Integration/HierarchyMenuCommands.cs`
- Create: `Editor/Integration/AssetMenuCommands.cs`
- Create: `Editor/Integration/PropertyMenuIntegration.cs`
- Create: `Editor/Settings/UnityLensUserSettings.cs`
- Modify: `Editor/UI/UnityLensWindow.cs`
- Create: `Tests/Editor/Integration/MenuContextValidatorTests.cs`
- Create: `Tests/Editor/Integration/PropertyMenuIntegrationTests.cs`
- Create: `Tests/Editor/Settings/UnityLensUserSettingsTests.cs`

**Interfaces:**
- Produces: `UnityLensNavigator.OpenInspect(Object target)`.
- Produces: `MenuContextValidator.CanInspect(Object target)`.
- Produces: `PropertyMenuIntegration.Register()` and `Unregister()` guarded against duplicate subscription.
- Produces: `UnityLensUserSettings.LastDestination` backed by `EditorPrefs` key `Cucurubingbbong.UnityLens.LastDestination`.

- [ ] **Step 1: Write failing validation and settings tests**

```csharp
[Test]
public void Inspect_menu_accepts_game_objects_components_and_assets()
{
    var gameObject = new GameObject("Player");
    var asset = ScriptableObject.CreateInstance<TestAsset>();
    try
    {
        Assert.That(MenuContextValidator.CanInspect(gameObject), Is.True);
        Assert.That(MenuContextValidator.CanInspect(gameObject.transform), Is.True);
        Assert.That(MenuContextValidator.CanInspect(asset), Is.True);
        Assert.That(MenuContextValidator.CanInspect(null), Is.False);
    }
    finally
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(asset);
    }
}
```

For settings, save `"Inspect"`, construct a second settings object, assert it reloads `"Inspect"`, and delete the exact package key during teardown.

```csharp
[Test]
public void Last_destination_round_trips_through_editor_prefs()
{
    const string key = "Cucurubingbbong.UnityLens.LastDestination";
    EditorPrefs.DeleteKey(key);
    try
    {
        new UnityLensUserSettings().LastDestination = "Inspect";
        Assert.That(new UnityLensUserSettings().LastDestination, Is.EqualTo("Inspect"));
    }
    finally
    {
        EditorPrefs.DeleteKey(key);
    }
}
```

- [ ] **Step 2: Run focused tests**

Expected: compilation fails because validators and settings do not exist.

- [ ] **Step 3: Implement menu commands and settings**

Use these public menu paths:

```text
GameObject/Unity Lens/Inspect
Assets/Unity Lens/Inspect
Window/Unity Lens
```

Validation functions return false for null or unsupported objects. `PropertyMenuIntegration` adds `Unity Lens/Copy Property Path`, copies the `SerializedProperty` before closure capture, and writes only `property.propertyPath` to `EditorGUIUtility.systemCopyBuffer`.

Register the property callback from an `[InitializeOnLoad]` static constructor. `Register` always removes the same callback before adding it, which makes repeated initialization idempotent; `Unregister` removes it during test teardown.

- [ ] **Step 4: Run automated and interactive checks**

Confirm each menu is visible in its intended Unity surface, unsupported contexts are disabled, property paths copy exactly, context commands open the dashboard on Inspect, and domain reload does not duplicate menu entries or callbacks.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.cucurubingbbong.unity-lens/Editor/Core Packages/com.cucurubingbbong.unity-lens/Editor/Integration Packages/com.cucurubingbbong.unity-lens/Editor/Settings Packages/com.cucurubingbbong.unity-lens/Editor/UI Packages/com.cucurubingbbong.unity-lens/Tests/Editor
git commit -m "에디터 메뉴 추가"
git push
```

### Task 7: Compatibility, visual verification, and repository presentation

**Files:**
- Create: `README.md`
- Create: `Packages/com.cucurubingbbong.unity-lens/README.md`
- Create: `Packages/com.cucurubingbbong.unity-lens/Documentation~/unity-lens.md`
- Create: `Packages/com.cucurubingbbong.unity-lens/Documentation~/Images/unity-lens-inspect.png`
- Create: `Assets/UnityLens.Demo/UnityLensDemoAsset.cs`
- Create: `Assets/UnityLens.Demo/UnityLensDemoScene.unity`
- Modify: `Packages/com.cucurubingbbong.unity-lens/CHANGELOG.md`
- Modify: GitHub repository description and topics

**Interfaces:**
- Produces: installable Git URL `https://github.com/cucurubingbbong/UnityLens.git?path=/Packages/com.cucurubingbbong.unity-lens`.
- Produces: README sections `소개`, `기능`, `설치`, `사용법`, `구조`, `성능`, `제약`, `로드맵`.

- [ ] **Step 1: Create representative demo data**

Create a small scene containing `Player`, `Ground`, and `GameManager`. Give `Player` Transform, Rigidbody, CapsuleCollider, and a compact demo component with primitive and object-reference fields. The demo exists only in `Assets/UnityLens.Demo` and is not part of the package.

- [ ] **Step 2: Run the full Unity 6 verification**

Run EditMode tests and parse `Artifacts/EditModeResults.xml`. Expected: zero failed tests, zero skipped tests caused by compilation, and no package exceptions in `Artifacts/EditMode.log`.

- [ ] **Step 3: Validate Unity 2022.3 in a disposable host project**

Create `Artifacts/Unity2022Validation` with Unity 2022.3.62f2, point its manifest at the local package, copy package tests into the host test configuration, and run EditMode tests. Do not change the main verification project's `ProjectVersion.txt`.

Expected: package compiles and the same editor tests pass. If an API is unavailable, replace it with a public 2022.3-compatible API and rerun both editor versions before keeping `"unity": "2022.3"`.

- [ ] **Step 4: Perform the visual acceptance matrix**

Open the demo scene and capture the actual Unity Lens window after verifying:

```text
Dark theme: empty, normal selection, warning selection
Light theme: empty, normal selection, warning selection
Window width: 420 px, 720 px, 1100 px
Names: normal and 80-character object name
Navigation: component row selects the component in Unity
Menus: Hierarchy, Project Window, serialized property
```

Save the clearest real editor capture as `Documentation~/Images/unity-lens-inspect.png`. Reject captures with clipped text, black panels, wrong theme colors, overlapping rows, or hidden content.

- [ ] **Step 5: Write repository documentation**

The root README starts with the actual screenshot and a one-sentence Korean description. It states implemented features without presenting roadmap items as complete, gives the exact Git URL installation steps, explains why the package uses selection snapshots and deterministic warning rules, and lists verified Unity versions from Step 3.

The package README remains concise and installation-focused. `Documentation~/unity-lens.md` explains dashboard navigation, context menus, warning definitions, lifecycle behavior, and removal. Update the changelog under version `1.0.0` with only delivered behavior.

- [ ] **Step 6: Verify links, package install, and repository metadata**

Check every README link against repository paths. Install the package once into a clean disposable Unity project from the Git URL. Confirm GitHub description remains `Unity 객체의 상태와 참조 관계를 빠르게 확인하는 Editor 확장 도구` and topics are `unity`, `unity-editor`, `editor-tool`, `ui-toolkit`, and `unity-package`.

- [ ] **Step 7: Commit and push presentation work**

```powershell
git add README.md Assets Packages/com.cucurubingbbong.unity-lens/README.md Packages/com.cucurubingbbong.unity-lens/Documentation~ Packages/com.cucurubingbbong.unity-lens/CHANGELOG.md
git commit -m "문서 정리"
git push
```

- [ ] **Step 8: Final repository verification**

Run `git status --short --branch`, `git log --oneline --decorate -10`, and `git ls-remote --heads origin main`. The worktree must be clean and local `main`, `origin/main`, and the tested commit must match.
