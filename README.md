# Lilly Ancient Stockpile Diagnostics

RimWorld 1.7용 임시 진단 모드입니다.

## 설치 및 빌드
1. 이 폴더를 RimWorld의 `Mods` 폴더 아래에 둡니다.
2. 모드 루트에서 `Build.bat`을 실행합니다.
3. 빌드된 `Assemblies/Lilly.AncientStockpileDiagnostics.dll`이 생성되면 게임에서 Harmony 다음에 활성화합니다.

경로 및 빌드 설정은 `RimWorldLilly/RimWorldModBase`의 `README.MD` 지침을 따릅니다.

## 진단 방법
1. 문제를 재현할 수 있는 세이브를 불러옵니다.
2. 진단 모드를 활성화한 상태로 포털에 진입해 포켓맵 생성을 재현합니다.
3. `Player.log`에서 `[Lilly Ancient Stockpile Diagnostics]`를 검색합니다.
4. 검색된 진단 로그 전체를 공유합니다.

## 기록되는 항목
- `RoomGenUtility.CanPlace` 예외 발생 시 전달된 ThingDef의 defName, label, 출처 모드 이름/PackageId
- ThingDef의 thingClass, category, passability
- PlaceWorkers의 개수와 각 클래스 이름
- 셀, 회전, 맵 ID/타일/크기
- `SpawnWallAttatchments` 상위 호출의 ThingDef 및 방 영역
- 원본 예외와 스택 트레이스

## 주의
이 모드는 문제를 수정하지 않는 진단 전용 모드입니다. 원래 예외를 그대로 반환하며 게임의 배치 판정 결과를 바꾸지 않습니다. 로그 수집 후 비활성화하거나 제거해도 됩니다.
