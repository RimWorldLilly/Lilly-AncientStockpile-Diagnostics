# AI 작업 지침

## 공통 기준
- 먼저 `RimWorldLilly/RimWorldModBase` 저장소의 `README.MD`를 읽고 경로, 빌드, API 참조 규칙을 따른다.
- 대상은 RimWorld 1.7이며 `Source/Mod.csproj`, 루트 `Build.bat`, `Assemblies/` 구조를 유지한다.
- `Assembly-CSharp.dll`은 게임 루트에 있다. `RimWorldWin64_Data/Managed` 경로를 사용하지 않는다.
- 개인 PC의 드라이브 문자나 절대경로를 하드코딩하지 않는다.
- 기능 추가/제거 시 `CHANGELOG.txt`를 갱신하고 마이너 버전을 올린다.

## 모드 목적
고대 보급품 포켓맵 생성 중 `RoomGenUtility.CanPlace()`의 NullReferenceException 원인을 찾기 위한 임시 진단 모드다.

## 진단 동작
- `RoomGenUtility.CanPlace(ThingDef, IntVec3, Map, Rot4)`의 Finalizer에서 예외가 발생한 경우에만 인수와 ThingDef 정보를 기록한다.
- `RoomGenUtility.SpawnWallAttatchments` 중 `LayoutRoom` 오버로드의 Finalizer에서 예외가 전파되면 상위 ThingDef, 맵, 방 영역을 기록한다.
- 예외를 삼키거나 `CanPlace`의 반환값을 변경하지 않는다.
- 로그는 RimWorld `Player.log`에서 `[Lilly Ancient Stockpile Diagnostics]`로 검색한다.

## 주의
- 이 모드는 원인 추적용이며 실제 문제를 수정하지 않는다.
- 진단 로그를 확보한 뒤 로그에 표시된 ThingDef의 출처 모드와 XML 패치를 역추적한다.
- 실제 게임 실행 및 빌드 검증이 수행되지 않았다면 성공했다고 보고하지 않는다.
