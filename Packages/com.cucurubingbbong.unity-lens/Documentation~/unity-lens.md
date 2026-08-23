# Unity Lens 사용 문서

Unity Lens는 현재 선택한 객체를 읽기 전용 스냅샷으로 정리해 보여주는 EditorWindow입니다. 선택 변경 이벤트가 발생할 때만 내용을 다시 만들며 매 프레임 Scene 전체를 검색하지 않습니다.

## 창 열기

`Window > Unity Lens`를 선택합니다. 창이 열린 상태에서 Hierarchy나 Project 창의 선택을 바꾸면 Inspect 화면이 자동으로 갱신됩니다.

선택 가능한 객체는 다음과 같습니다.

- GameObject
- Component
- Project의 Asset

Component를 선택하면 해당 Component와 소유 GameObject 정보를 함께 표시합니다.

## Inspect 화면

상단에는 객체 이름과 종류, Asset 경로가 표시됩니다. GameObject 또는 Component를 선택한 경우 다음 정보도 볼 수 있습니다.

- Active 상태
- Tag와 Layer
- 소속 Scene
- 연결된 Component 목록

컴포넌트의 접기 버튼을 누르면 타입 이름과 활성 상태, 해당 컴포넌트에서 발견된 경고를 확인할 수 있습니다.

## 경고

V1에서는 아래 두 가지 문제를 감지합니다.

### Missing Script

GameObject의 Component 슬롯에 연결된 스크립트를 찾을 수 없는 경우 표시합니다.

### Broken Object Reference

직렬화된 Object Reference에 인스턴스 ID가 남아 있지만 실제 객체를 찾을 수 없는 경우 표시합니다. 한 번도 할당하지 않은 빈 필드는 경고로 처리하지 않습니다.

Unity Lens는 상태를 보여주기만 하며 감지된 값을 자동으로 변경하거나 제거하지 않습니다.

## 컨텍스트 메뉴

- Hierarchy: 오브젝트 우클릭 후 `Unity Lens > Inspect`
- Project: Asset 우클릭 후 `Unity Lens > Inspect`
- Inspector: 프로퍼티 우클릭 후 `Unity Lens > Copy Property Path`

`Copy Property Path`는 `SerializedProperty.propertyPath` 값을 시스템 클립보드에 복사합니다.

## V1에서 비활성화된 메뉴

References, Changes, Watch, Compare, Bookmarks와 Settings 버튼은 후속 버전을 위한 탐색 구조입니다. V1에서는 오해를 막기 위해 클릭할 수 없도록 표시합니다.

## 제거

Package Manager에서 Unity Lens를 선택하고 `Remove`를 누릅니다. 패키지는 Scene이나 Asset의 직렬화 데이터를 변경하지 않으므로 별도 마이그레이션은 필요하지 않습니다.
