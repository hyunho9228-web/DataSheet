# DataSheet README 변경 이력 (구버전)

> 2026-12-29에 [README](../../README.md)에서 옮긴 날짜별 기록입니다. 탭 수·검사 수·미연결 설명은 각 날짜의 값이며 현재 상태는 README의 [현재 공급 구조](../../README.md#현재-공급-구조)를 봅니다.

## 목차

1. [변경 이력](#변경-이력)
2. [2026-11-03 점검 기록](#2026-11-03-점검-기록)

## 변경 이력

최신 날짜부터 적습니다. 각 항목의 탭 수·검사 수·미연결 설명은 그 날짜의 기록이며, 현재 상태는 [현재 공급 구조](../../README.md#현재-공급-구조)를 따릅니다.

```mermaid
flowchart LR
    A[11/13 자동 발견 배포] --> B[11/14~20 출구·어그로·소리·BGM]
    B --> C[12/10 R4 표 10개]
    C --> D[12/17 R4.2 표 15개]
    D --> E[12/24 연출 시트·시간표]
    E --> F[12/28 사망 데이터 삭제]
```

2026-12-28 사망 관련 미사용 데이터 삭제: 사망하면 마지막 저장으로 돌아가는 규칙이 확정돼 `tables/Story.xlsx`의 빈 탭 DeathRule·DeathRuleLoss와 `tables/Currency.xlsx`의 DeathLossRate 열을 삭제하고 배포했습니다. 번호 71001~71999·87001~87999는 다시 쓰지 않습니다. 65개 탭 검사와 회귀 검사 369개를 통과했으며 도구 소스와 EXE는 바꾸지 않았습니다. 이어서 서낭당 `stats/shrine/shrine_level.json`의 `deathSoulLossRate`도 삭제하고 `ShrineJsonRule`의 필수 검사를 뺀 뒤 `DeployData.exe`를 다시 만들었습니다. 이전 EXE는 이 값이 없으면 배포를 멈추므로 원본과 EXE를 함께 받아야 합니다.

2026-12-24 연출 시간표 클라이언트 읽기: 로딩 계획이 `presentation` 시간표를 `PresentationSequence` 표로 등록합니다(파일 이름 순, 0개여도 빈 표). 배포 때 `ClientLoadCheck`가 컴파일된 클라이언트의 `PresentationSequenceReader`로 배포 후보 시간표를 모두 읽어 보고, 읽지 못하면 배포를 멈춥니다(연출 설계 검사 9). 회귀 검사는 `AutoLoadingChecks`에 읽기 묶음을 더했습니다.

2026-12-24 배포 도구 연출 검사: `presentation/{SequenceID}.json`을 `PresentationJsonRule`이 검사합니다(PresentationCue와의 짝, 단순·복합 값 구분, 사건 종류별 SourceID, 트랙 필드·값·참조, OVERLAY 3000ms·LOCKED 15000ms, OVERLAY 카메라·CanSkip 제한, PRESENTATION_SEEN 대상). `PresentationAssetValidator`가 번호 표의 프리팹·마스크와 연출이 쓰는 소리 파일·`.meta`를 확인합니다. 회귀 검사 358개 통과 뒤 `DeployData.exe`를 다시 만들었고, [임시] 시간표 50001~50008을 `presentation` 폴더에 두었습니다. 클라이언트 읽기 검사와 로딩 계획 등록은 클라이언트 읽기 코드와 함께 진행합니다.

2026-12-24 연출 시트 구조와 [임시] 행 배포: `tables/Story.xlsx` PresentationCue 열을 연출용 12개(ConditionSetID·SequenceID·VfxID·SoundID·ShakeStrength·ShakeMs·Priority·Weight·PlayMode 추가, 옛 VfxKey 삭제)로 바꾸고, 사건 종류 허용값을 연출 설계 4.4의 11개로 넓혔습니다. 번호 표 탭 PresentationVfx·PresentationColor·PresentationMask와 README 탭을 추가했습니다. [임시] 행은 PresentationCue 83001~83011, PresentationColor 56001~56004입니다. `tables/Rule.xlsx`에는 Condition Type PRESENTATION_SEEN, [임시] ConditionSet 61001·Condition 62001, README 탭을 넣었습니다. 복합 연출 시간표(50001~50008)는 이 시점에는 도구에 검사가 없어 파일로 두지 않았고, 같은 날 이어진 작업에서 `presentation` 폴더에 넣어 배포했습니다. 클라이언트 `PresentationCue.cs`를 함께 바꿨고 `--deploy` 67개 탭 완료, 클라이언트 `Verify-Project.ps1 -CompileUnity` 통과. [기획자 사용 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EC%97%B0%EC%B6%9C%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md) · [개발자 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%EC%97%B0%EC%B6%9C%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%90%EB%8F%99%20%EC%B6%94%EC%B6%9C%EA%B3%BC%20%EB%B0%B0%ED%8F%AC%20%EC%84%A4%EA%B3%84.md)

2026-12-17 R4.2 시트 반영·배포: 새 표 15개(Rule.xlsx Resource·ResourceStep·ModifierSet·StatModifier·RuleSet·StatRule·CombatRule, Story.xlsx BossRemnant·DeathRule·DeathRuleLoss·ShrineGrowth·ShrineService·PresentationCue, Item.xlsx ItemSlot·ItemDeco)와 기존 열·확정값(Skill Kind·Category, Item DecoSlotCount, Npc·Dialogue 조건, CorruptionStep 경계·Reversible, ExecuteReward HealStaminaRate·CoinDrop 0, 막손 ATK 13·Crit 1000)을 반영했습니다. R3 표를 가리키는 참조 열은 0만 허용하고 참조 검사는 후속입니다. 정수 종류 열은 EnumDefinition에 연결했습니다(ItemCategory·ContentUnlockCondition, 보스 고유 아이템 ItemType BossItem·Category 4). `--deploy` 64개 탭 통과, 배포 뒤 클라이언트 `Verify-Project.ps1 -CompileUnity` 통과. [기획자 작성 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/R4%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%8B%9C%ED%8A%B8%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md) · [개발자 작업 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/R4%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%8B%9C%ED%8A%B8%20%EA%B5%AC%EC%A1%B0%EC%99%80%20%ED%81%B4%EB%9D%BC%EC%9D%B4%EC%96%B8%ED%8A%B8%20%EC%97%B0%EA%B2%B0%20%EC%84%A4%EA%B3%84.md)

2026-12-10 R4 데이터 구조 시트 추가(구조만): `tables/Rule.xlsx`(ConditionSet·Condition·EffectSet·Effect·EventRule)와 `tables/Story.xlsx`(BloodMemory·Ability·AreaRule·SoulEquip·DialogueChoice) 10개 탭을 새로 만들었습니다. 열 형식·허용값·참조·고유 검사만 정의했고 데이터 행은 없습니다. 기존 파일·탭은 변경하지 않았습니다. `--check-source`·`--check`는 49개 탭에서 통과했고, 같은 날 빈 표로 첫 `--deploy`를 마쳐 클라이언트에 정의 클래스 10개·CSV 10개가 생겼습니다(기존 표 내용 변경 없음). 기존 탭 열 추가(Item.SoulCapacity·Skill.Category·Npc.AppearConditionSetID·GateConfig 열림 조건 등)와 클라이언트 실행 연결은 후속입니다. [기획자 작성 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/R4%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%8B%9C%ED%8A%B8%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md) · [개발자 작업 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/R4%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%8B%9C%ED%8A%B8%20%EA%B5%AC%EC%A1%B0%EC%99%80%20%ED%81%B4%EB%9D%BC%EC%9D%B4%EC%96%B8%ED%8A%B8%20%EC%97%B0%EA%B2%B0%20%EC%84%A4%EA%B3%84.md)

2026-11-20 배경음악 Sound ID 전환: Enum SoundCategory에 Bgm(6)을 추가하고 Sound 3082~3085(배경음악)를 넣었습니다. Stage.BGM_Normal·BGM_Battle과 BossState.Music은 문자열 키 대신 Category 6 Sound ID를 참조합니다(빈 Battle = 평상 유지, 빈 Music = 보스방 Stage 곡 유지). 보스방 8004 기본 곡 3083, 2페이즈 4002 곡 3084입니다. 검사 규칙만 바꿨으며 EXE는 다시 만들지 않았습니다. [기획자 BGM 설정 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EB%B0%B0%EA%B2%BD%EC%9D%8C%EC%95%85%28BGM%29%20%EC%84%A4%EC%A0%95%20%EC%95%88%EB%82%B4.md)

2026-11-18 Sound 원본·도구 개정: Category는 EnumDefinition의 SoundCategory, RefIndex는 분류별 대상 ID로 관리합니다. 클라이언트 연결 전에는 `DeployData.exe --check-source`로 원본·생성 코드만 검사합니다. `--check`·`--deploy`의 기존 정의 호환 검사는 유지하며 현재 스키마 불일치에서는 중단합니다. enum은 매 배포 갱신, 일반 C# 정의는 보존합니다. [기획자 작성·검사 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%82%AC%EC%9A%B4%EB%93%9C%20%ED%85%8C%EC%9D%B4%EB%B8%94%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EB%B0%B0%ED%8F%AC%20%EC%95%88%EB%82%B4.md#12-소리-대상-분류와-refindex--2026-11-18)

2026-11-16 어그로 개정: MonsterAggro를 8방향 거리로 공급하고 사용자 승인으로 SameLevelHeight(초기 10, tile_x100)를 추가했습니다. 기존 SightHeight는 삭제됐고 Monster.SightRange는 운영 인식에 사용하지 않습니다. 다른 탭은 변경하지 않았습니다. [기획자 사용 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EB%AA%AC%EC%8A%A4%ED%84%B0%20%EC%9D%B8%EC%8B%9D%EA%B3%BC%20%EC%B6%94%EC%A0%81%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md) · [방향·정수·배포 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%EB%AA%AC%EC%8A%A4%ED%84%B0%208%EB%B0%A9%ED%96%A5%20%EC%9D%B8%EC%8B%9D%EA%B3%BC%20%EC%B6%94%EC%A0%81%20%EC%84%A4%EA%B3%84.md)

2026-11-16 명부 조사 대화: `Npc.xlsx` Dialogue 탭 TriggerType에 `LEDGER_INVESTIGATE`(TriggerTargetID = 명부가 있는 Stage ID)를 추가하고 24005를 Stage 8005로 연결했습니다. 검사 도구가 Stage 참조·Stage별 단일 행·`ROOM_LEDGER` 해금 Skill(조건 1) 하나를 배포 전에 확인합니다. DeployData.exe를 재생성했습니다. [기획자 작성·확인 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EB%AA%85%EB%B6%80%20%EC%A1%B0%EC%82%AC%20%EB%8C%80%ED%99%94%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%ED%99%95%EC%9D%B8%20%EC%95%88%EB%82%B4.md) · [개발자 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%EB%AA%85%EB%B6%80%20%EB%8C%80%ED%99%94%EC%99%80%20%EC%A1%B0%EC%82%AC%20%EC%99%84%EB%A3%8C%20%EC%97%B0%EA%B2%B0%20%EC%84%A4%EA%B3%84.md)

2026-11-13 UI_Lang 데이터 입력: `UI_Lang` 탭에 연결 행 120개(51001~52117)를 넣었습니다. 번호는 51001부터 화면마다 100 단위로 끊습니다(타이틀·일시정지·옵션·조작 안내·조작 선택·공용·HUD·서낭당·저장·상호작용·안내와 엔딩·오류). Language에 30353~30360(서낭당 메뉴 문구 5개, 결박 관문 안내, 언어 이름 2개)을 추가했습니다. 클라이언트 UI 소비 연결은 아직 없습니다.

2026-11-13 UI 문구 관리: `tables/Language.xlsx`에 빈 `UI_Lang` 탭을 추가했습니다. ID·Key·TextID를 추출하고 Name·Note는 제외하며 TextID의 Language 참조와 Key 중복을 검사합니다. [기획자 시트 작성 안내](../UI_Lang%20%EC%8B%9C%ED%8A%B8%20%EC%9E%91%EC%84%B1%20%EC%95%88%EB%82%B4.md)를 따릅니다. 현재 35개 탭의 검사 전용 실행만 통과했으며 클라이언트 배포·UI 소비 연결은 하지 않았습니다. 아래 기존 공급 수치는 당시 배포 기준입니다.

2026-11-13 필드 효과 후속: `FieldObject.xlsx`의 두 탭과 `Enum.xlsx`의 EnumDefinition을 포함해 34개 탭(배포 CSV 29개·정의 JSON 5종)을 처리합니다. Monster 탭의 EffectImmunities에서 효과 분류별 면역을 공통 관리합니다. 생성 enum은 매 배포 갱신하며 기존 일반 C# 정의는 계속 보존합니다. 기존 StateKey도 매번 갱신합니다. [기획자 작성·배포 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%ED%95%84%EB%93%9C%20%ED%9A%A8%EA%B3%BC%EC%99%80%20%EC%97%B4%EA%B1%B0%ED%98%95%20%EC%8B%9C%ED%8A%B8%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md) · [개발자 생성·실행·수명 계약](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%ED%95%84%EB%93%9C%20%ED%9A%A8%EA%B3%BC%20%EC%83%81%ED%83%9C%EC%99%80%20%EC%97%B4%EA%B1%B0%ED%98%95%20%EB%B0%B0%ED%8F%AC%20%EC%84%A4%EA%B3%84.md). 아래 이전 배포 수치는 당시 기록입니다.

2026-11-13: JSON 원본·검사 클래스를 자동 발견하는 공통 파이프라인과 UnityCodeOutput 배포 경계를 적용했습니다. 도구는 .NET 10·최신 안정 C#, 생성 결과는 별도 C# 9 검사 후 배포합니다. 검사 규칙 없는 JSON은 파일을 안내하고 중단합니다. [개발자 구조](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%90%EB%8F%99%20%EB%B0%9C%EA%B2%AC%EA%B3%BC%20Unity%20%EB%B0%B0%ED%8F%AC%20%EA%B2%BD%EA%B3%84%20%EC%84%A4%EA%B3%84.md) · [기획자 신규 파일 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EC%83%88%20%EC%8B%9C%ED%8A%B8%EC%99%80%20JSON%20%EC%9E%90%EB%8F%99%20%EB%B0%B0%ED%8F%AC%20%EC%82%AC%EC%9A%A9%20%EC%95%88%EB%82%B4.md)

NPC 배치 원안에 대한 [플랫폼 내부 배치 수정 제안](NPC%20%ED%94%8C%EB%9E%AB%ED%8F%BC%20%EB%82%B4%EB%B6%80%20%EB%B0%B0%EC%B9%98%20%EA%B5%AC%EC%A1%B0%20%EC%88%98%EC%A0%95%20%EC%A0%9C%EC%95%88.md)은 고정 NPC 직접 배치와 `Placements` 내부 `Objects` 생성을 구분합니다. 2026-11-13에는 중첩 Objects 검사와 dialogue JSON 자동 배포 기반·DeployData.exe를 준비했습니다. 이후 공급된 시트·대사 4개는 검사·배포했으며 클라이언트 NPC 실행은 후속입니다. [기획자 준비 순서](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/NPC%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EB%B0%B0%ED%8F%AC%20%EC%A4%80%EB%B9%84%20%EC%95%88%EB%82%B4.md) · [개발자 연결 경계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/NPC%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EB%B0%B0%ED%8F%AC%20%EC%A4%80%EB%B9%84%20%EC%84%A4%EA%B3%84.md)

스테이지 Buff 선택·함정 플랫폼·NPC/상호작용 JSON 확장안은 [제안](../%EC%8A%A4%ED%85%8C%EC%9D%B4%EC%A7%80%20%ED%9A%A8%EA%B3%BC%EC%99%80%20%ED%95%A8%EC%A0%95%C2%B7%EC%83%81%ED%98%B8%EC%9E%91%EC%9A%A9%20%EB%B0%B0%EC%B9%98%20%EC%A0%9C%EC%95%88.md)과 실제 구현을 구분합니다. FieldObject·FieldObjectPlacement는 별도 표로 배포·소비를 연결했고, Stage.Buff·스폰 JSON 함정 목록·새 NPC 실행은 아직 별도입니다.

2026-11-14: Stage.xlsx에 StageExit 탭을 추가했습니다. 출구 한 행에 출발·목적 Stage와 도착 앵커를 명시하며 편도·다중 출구를 지원합니다. 기존 Stage·GateConfig 탭은 유지합니다. [기획자 작성 안내](../../../Human_Ghost-/Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20%EC%95%88%EB%82%B4%EB%AC%B8%EC%84%9C/%EA%B8%B0%ED%9A%8D%EC%9E%90%EC%9A%A9%20K9%20%EB%A7%B5%20%EA%B3%B5%EA%B8%89%EA%B3%BC%20%EC%97%B0%EA%B2%B0%20%ED%99%95%EC%9D%B8%20%EC%95%88%EB%82%B4.md) · [클라이언트 설계](../../../Human_Ghost-/Docs/%EA%B0%9C%EB%B0%9C%EC%9E%90%EC%9A%A9%20%EC%84%A4%EA%B3%84%EB%AC%B8%EC%84%9C/%EB%A7%B5%20%EC%B6%9C%EA%B5%AC%EC%99%80%20%EB%8F%84%EC%B0%A9%20%EC%95%B5%EC%BB%A4%20%EC%97%B0%EA%B2%B0%20%EC%84%A4%EA%B3%84.md). 방식별 조건 검사 코드를 포함한 DeployData.exe를 재생성했습니다.

## 2026-11-03 점검 기록

아래는 2026-11-03 당시 점검 기록이며 현재 수치가 아닙니다. 당시에는 EXE --check의17탭·정의21·계획1과 클라이언트 데이터875·코어462, Unity 참조 컴파일 경고0·오류0을 확인했습니다. 과거14탭·정의18·CS0649 실패 기록을 현재 결과로 사용하지 않습니다. 실제 Unity Play·완주·출시 실행파일은 이번 점검에서 재검증하지 않았습니다.

기존 정의 보존 정책은 유지합니다. 현재 호환성 검사는 컴파일 중심이므로 시트 구조와 실제 정의 생성자의 차이를 명시적으로 비교하는 보완이 필요합니다. 빈 시트의 참조 규칙 검사와 함께 다음 개선 대상으로 기록합니다. 기존 정의 자동 덮어쓰기나 별도 규칙 탭 추가는 이 보완의 전제가 아닙니다.

기존 앵커 Play 메뉴 검사는 사용자 직접 실행 통과 기록을 유지하며 현재 병합 상태에서 재실행한 결과는 아닙니다. 새 Host 수명·운영 씬·최종 화면·플레이어 빌드는 별도 확인 대상이고 씬 연결 보류도 유지합니다. 상세 설계 점검은 형제 클라이언트의 Docs/개발자용 설계문서/설계 기준 점검과 개선 방향.md를 따릅니다.
