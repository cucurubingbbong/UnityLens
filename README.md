# Unity Lens

Unity 객체의 상태와 참조 문제를 에디터 안에서 빠르게 확인하기 위한 도구입니다.

선택한 GameObject, Component, Asset의 기본 정보와 컴포넌트 구성을 한 화면에 모아 보여주고, Missing Script나 끊어진 오브젝트 참조처럼 자주 놓치는 문제를 함께 표시합니다.

![Unity Lens Inspect 화면](Packages/com.cucurubingbbong.unity-lens/Documentation~/Images/unity-lens-inspect.png)

## 설치

Unity의 `Window > Package Manager`에서 `Add package from git URL...`을 선택한 다음 아래 주소를 입력합니다.

```text
https://github.com/cucurubingbbong/UnityLens.git?path=/Packages/com.cucurubingbbong.unity-lens#v1.0.0
```

Unity 2022.3 이상을 지원합니다.

## 사용법

`Window > Unity Lens`에서 창을 열고 Hierarchy나 Project 창에서 오브젝트를 선택합니다. 선택이 바뀌면 Inspect 화면도 바로 갱신됩니다.

- Hierarchy 우클릭: `Unity Lens > Inspect`
- Project 창 우클릭: `Unity Lens > Inspect`
- Inspector 프로퍼티 우클릭: `Unity Lens > Copy Property Path`

Inspect 화면에서는 오브젝트 종류, 경로, Scene, Tag, Layer, 컴포넌트 목록을 확인할 수 있습니다. 발견된 문제는 상단 경고 영역과 해당 컴포넌트에 함께 표시됩니다.

## V1 범위

- GameObject, Component, Asset 선택 정보 표시
- 컴포넌트 목록과 활성 상태 확인
- Missing Script 감지
- 끊어진 Serialized Object Reference 감지
- Hierarchy, Project, Inspector 컨텍스트 메뉴 연동
- UI Toolkit 기반 EditorWindow

References, Changes, Watch, Compare, Bookmarks는 다음 버전을 위한 자리만 마련해 두었으며 V1에서는 비활성화되어 있습니다.

## 개발

저장소의 `Assets/UnityLens.Demo/UnityLensDemoScene.unity`에서 예제 구성을 확인할 수 있습니다. Editor 테스트는 Unity Test Framework 기준 35개이며 Unity 2022.3.62f2와 Unity 6000.0.62f1에서 실행했습니다.

패키지 내부 구조와 세부 동작은 [사용 문서](Packages/com.cucurubingbbong.unity-lens/Documentation~/unity-lens.md)에 정리되어 있습니다.

## License

[MIT](Packages/com.cucurubingbbong.unity-lens/LICENSE.md)
