# DataSheet

2026-12-28 사망 관련 미사용 데이터 삭제: 사망하면 마지막 저장으로 돌아가는 규칙이 확정돼 `tables/Story.xlsx`의 빈 탭 DeathRule·DeathRuleLoss와 `tables/Currency.xlsx`의 DeathLossRate 열을 삭제하고 배포했습니다. 번호 71001~71999·87001~87999는 다시 쓰지 않습니다. 65개 탭 검사와 회귀 검사 369개를 통과했으며 도구 소스와 EXE는 바꾸지 않았습니다. 이어서 서낭당 `stats/shrine/shrine_level.json`의 `deathSoulLossRate`도 삭제하고 `ShrineJsonRule`의 필수 검사를 뺀 뒤 `DeployData.exe`를 다시 만들었습니다. 이전 EXE는 이 값이 없으면 배포를 멈추므로 원본과 EXE를 함께 받아야 합니다.

2026-12-24 연출 시간표 클라이언트 읽기: 로딩 계획이 `presentation` 시간표를 `PresentationSequence` 표로 등록합니다(파일 이름 순, 0개여도 빈 표). 배포 때 `ClientLoadCheck`가 컴파일된 클라이언트의 `PresentationSequenceReader`로 배포 후보 시간표를 모두 읽어 보고, 읽지 못하면 배포를 멈춥니다(연출 설계 검사 9). 회귀 검사는 `AutoLoadingChecks`에 읽기 묶음을 더했습니다.

2026-12-24 배포 도구 연출 검사: `presentation/{SequenceID}.json`을 `PresentationJsonRule`이 검사합니다(PresentationCue와의 짝, 단순·복합 값 구분, 사건 종류별 SourceID, 트랙 필드·값·참조, OVERLAY 3000ms·LOCKED 15000ms, OVERLAY 카메라·CanSkip 제한, PRESENTATION_SEEN 대상). `PresentationAssetValidator`가 번호 표의 프리팹·마스크와 연출이 쓰는 소리 파일·`.meta`를 확인합니다. 회귀 검사 358개 통과 뒤 `DeployData.exe`를 다시 만들었고, [임시] 시간표 50001~50008을 `presentation` 폴더에 두었습니다. 클라이언트 읽기 검사와 로딩 계획 등록은 클라이언트 읽기 코드와 함께 진행합니다.

2026-12-24 연출 시트 구조와 [임시] 행 배포: `tables/Story.xlsx` PresentationCue 열을 연출용 12개(ConditionSetID·SequenceID·VfxID·SoundID·ShakeStrength·ShakeMs·Priority·Weight·PlayMode 추가, 옛 VfxKey 삭제)로 바꾸고, 사건 종류 허용값을 연출 설계 4.4의 11개로 넓혔습니다. 번호 표 탭 PresentationVfx·PresentationColor·PresentationMask와 README 탭을 추가했습니다. [임시] 행은 PresentationCue 83001~83011, PresentationColor 56001~56004입니다. `tables/Rule.xlsx`에는 Condition Type PRESENTATION_SEEN, [임시] ConditionSet 61001·Condition 62001, README 탭을 넣었습니다. 복합 연출 시간표(50001~50008)는 도구에 presentation 검사가 없어 파일로 두지 않고 기획자 안내 10.3에 원본으로 둡니다(`presentation` 폴더를 만들면 `--check`가 멈춤). 클라이언트 `PresentationCue.cs`를 함께 바꿨고 `--deploy` 67개 탭 완료, 클라이언트 `Verify-Project.ps1 -CompileUnity` 통과. [기획자 사용 안내](../Human_Ghost-/Docs/기획자용%20안내문서/연출%20데이터%20작성과%20사용%20안내.md) · [개발자 설계](../Human_Ghost-/Docs/개발자용%20설계문서/연출%20데이터%20자동%20추출과%20배포%20설계.md)

2026-12-17 R4.2 시트 반영·배포: 새 표 15개(Rule.xlsx Resource·ResourceStep·ModifierSet·StatModifier·RuleSet·StatRule·CombatRule, Story.xlsx BossRemnant·DeathRule·DeathRuleLoss·ShrineGrowth·ShrineService·PresentationCue, Item.xlsx ItemSlot·ItemDeco)와 기존 열·확정값(Skill Kind·Category, Item DecoSlotCount, Npc·Dialogue 조건, CorruptionStep 경계·Reversible, ExecuteReward HealStaminaRate·CoinDrop 0, 막손 ATK 13·Crit 1000)을 반영했습니다. R3 표를 가리키는 참조 열은 0만 허용하고 참조 검사는 후속입니다. 정수 종류 열은 EnumDefinition에 연결했습니다(ItemCategory·ContentUnlockCondition, 보스 고유 아이템 ItemType BossItem·Category 4). `--deploy` 64개 탭 통과, 배포 뒤 클라이언트 `Verify-Project.ps1 -CompileUnity` 통과. [기획자 작성 안내](../Human_Ghost-/Docs/기획자용%20안내문서/R4%20데이터%20시트%20작성과%20사용%20안내.md) · [개발자 작업 설계](../Human_Ghost-/Docs/개발자용%20설계문서/R4%20데이터%20시트%20구조와%20클라이언트%20연결%20설계.md)

2026-12-10 R4 데이터 구조 시트 추가(구조만): `tables/Rule.xlsx`(ConditionSet·Condition·EffectSet·Effect·EventRule)와 `tables/Story.xlsx`(BloodMemory·Ability·AreaRule·SoulEquip·DialogueChoice) 10개 탭을 새로 만들었습니다. 열 형식·허용값·참조·고유 검사만 정의했고 데이터 행은 없습니다. 기존 파일·탭은 변경하지 않았습니다. `--check-source`·`--check`는 49개 탭에서 통과했고, 같은 날 빈 표로 첫 `--deploy`를 마쳐 클라이언트에 정의 클래스 10개·CSV 10개가 생겼습니다(기존 표 내용 변경 없음). 기존 탭 열 추가(Item.SoulCapacity·Skill.Category·Npc.AppearConditionSetID·GateConfig 열림 조건 등)와 클라이언트 실행 연결은 후속입니다. [기획자 작성 안내](../Human_Ghost-/Docs/기획자용%20안내문서/R4%20데이터%20시트%20작성과%20사용%20안내.md) · [개발자 작업 설계](../Human_Ghost-/Docs/개발자용%20설계문서/R4%20데이터%20시트%20구조와%20클라이언트%20연결%20설계.md)

2026-11-20 배경음악 Sound ID 전환: Enum SoundCategory에 Bgm(6)을 추가하고 Sound 3082~3085(배경음악)를 넣었습니다. Stage.BGM_Normal·BGM_Battle과 BossState.Music은 문자열 키 대신 Category 6 Sound ID를 참조합니다(빈 Battle = 평상 유지, 빈 Music = 보스방 Stage 곡 유지). 보스방 8004 기본 곡 3083, 2페이즈 4002 곡 3084입니다. 검사 규칙만 바꿨으며 EXE는 다시 만들지 않았습니다. [기획자 BGM 설정 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20배경음악(BGM)%20설정%20안내.md)

2026-11-18 Sound 원본·도구 개정: Category는 EnumDefinition의 SoundCategory, RefIndex는 분류별 대상 ID로 관리합니다. 클라이언트 연결 전에는 `DeployData.exe --check-source`로 원본·생성 코드만 검사합니다. `--check`·`--deploy`의 기존 정의 호환 검사는 유지하며 현재 스키마 불일치에서는 중단합니다. enum은 매 배포 갱신, 일반 C# 정의는 보존합니다. [기획자 작성·검사 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20사운드%20테이블%20작성과%20배포%20안내.md#12-소리-대상-분류와-refindex--2026-11-18)

2026-11-16 어그로 개정: MonsterAggro를 8방향 거리로 공급하고 사용자 승인으로 SameLevelHeight(초기 10, tile_x100)를 추가했습니다. 기존 SightHeight는 삭제됐고 Monster.SightRange는 운영 인식에 사용하지 않습니다. 다른 탭은 변경하지 않았습니다. [기획자 사용 안내](../Human_Ghost-/Docs/기획자용%20안내문서/몬스터%20인식과%20추적%20데이터%20사용%20안내.md) · [방향·정수·배포 설계](../Human_Ghost-/Docs/개발자용%20설계문서/몬스터%208방향%20인식과%20추적%20설계.md)

2026-11-16 명부 조사 대화: `Npc.xlsx` Dialogue 탭 TriggerType에 `LEDGER_INVESTIGATE`(TriggerTargetID = 명부가 있는 Stage ID)를 추가하고 24005를 Stage 8005로 연결했습니다. 검사 도구가 Stage 참조·Stage별 단일 행·`ROOM_LEDGER` 해금 Skill(조건 1) 하나를 배포 전에 확인합니다. DeployData.exe를 재생성했습니다. [기획자 작성·확인 안내](../Human_Ghost-/Docs/기획자용%20안내문서/명부%20조사%20대화%20작성과%20확인%20안내.md) · [개발자 설계](../Human_Ghost-/Docs/개발자용%20설계문서/명부%20대화와%20조사%20완료%20연결%20설계.md)

2026-11-13 UI_Lang 데이터 입력: `UI_Lang` 탭에 연결 행 120개(51001~52117)를 넣었습니다. 번호는 51001부터 화면마다 100 단위로 끊습니다(타이틀·일시정지·옵션·조작 안내·조작 선택·공용·HUD·서낭당·저장·상호작용·안내와 엔딩·오류). Language에 30353~30360(서낭당 메뉴 문구 5개, 결박 관문 안내, 언어 이름 2개)을 추가했습니다. 클라이언트 UI 소비 연결은 아직 없습니다.

2026-11-13 UI 문구 관리: `tables/Language.xlsx`에 빈 `UI_Lang` 탭을 추가했습니다. ID·Key·TextID를 추출하고 Name·Note는 제외하며 TextID의 Language 참조와 Key 중복을 검사합니다. [기획자 시트 작성 안내](Docs/UI_Lang%20시트%20작성%20안내.md)를 따릅니다. 현재 35개 탭의 검사 전용 실행만 통과했으며 클라이언트 배포·UI 소비 연결은 하지 않았습니다. 아래 기존 공급 수치는 당시 배포 기준입니다.

개발자 전체 구조는 [내부 아키텍처](../Human_Ghost-/Docs/개발자용%20설계문서/프로젝트%20전체%20아키텍처.md), 기획자 시작점은 [공통 사용 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20공통%20모듈%20연결과%20확인%20안내.md), 현재 진행·변경·작업자 이력은 [현황](../Human_Ghost-/Docs/개발자용%20설계문서/현재%20구현과%20검증%20현황.md)에서 관리합니다. 원본 작업 중 Git 작성자가 Claude인 커밋은 사용자 확정에 따라 Kim Hyun Ho 작업으로 귀속합니다. 아트 원본은 별도 파일 공급 기여를 함께 기록합니다.

2026-11-13 필드 효과 후속: `FieldObject.xlsx`의 두 탭과 `Enum.xlsx`의 EnumDefinition을 포함해 34개 탭(배포 CSV 29개·정의 JSON 5종)을 처리합니다. Monster 탭의 EffectImmunities에서 효과 분류별 면역을 공통 관리합니다. 생성 enum은 매 배포 갱신하며 기존 일반 C# 정의는 계속 보존합니다. 기존 StateKey도 매번 갱신합니다. [기획자 작성·배포 안내](../Human_Ghost-/Docs/기획자용%20안내문서/필드%20효과와%20열거형%20시트%20사용%20안내.md) · [개발자 생성·실행·수명 계약](../Human_Ghost-/Docs/개발자용%20설계문서/필드%20효과%20상태와%20열거형%20배포%20설계.md). 아래 이전 배포 수치는 당시 기록입니다.

2026-11-13: JSON 원본·검사 클래스를 자동 발견하는 공통 파이프라인과 UnityCodeOutput 배포 경계를 적용했습니다. 도구는 .NET 10·최신 안정 C#, 생성 결과는 별도 C# 9 검사 후 배포합니다. 검사 규칙 없는 JSON은 파일을 안내하고 중단합니다. [개발자 구조](../Human_Ghost-/Docs/개발자용%20설계문서/데이터%20자동%20발견과%20Unity%20배포%20경계%20설계.md) · [기획자 신규 파일 안내](../Human_Ghost-/Docs/기획자용%20안내문서/새%20시트와%20JSON%20자동%20배포%20사용%20안내.md)

NPC 배치 원안에 대한 [플랫폼 내부 배치 수정 제안](Docs/NPC%20플랫폼%20내부%20배치%20구조%20수정%20제안.md)은 고정 NPC 직접 배치와 `Placements` 내부 `Objects` 생성을 구분합니다. 2026-11-13에는 중첩 Objects 검사와 dialogue JSON 자동 배포 기반·DeployData.exe를 준비했습니다. 이후 공급된 시트·대사 4개는 검사·배포했으며 클라이언트 NPC 실행은 후속입니다. [기획자 준비 순서](../Human_Ghost-/Docs/기획자용%20안내문서/NPC%20데이터%20작성과%20배포%20준비%20안내.md) · [개발자 연결 경계](../Human_Ghost-/Docs/개발자용%20설계문서/NPC%20데이터%20배포%20준비%20설계.md)

스테이지 Buff 선택·함정 플랫폼·NPC/상호작용 JSON 확장안은 [제안](Docs/스테이지%20효과와%20함정·상호작용%20배치%20제안.md)과 실제 구현을 구분합니다. FieldObject·FieldObjectPlacement는 별도 표로 배포·소비를 연결했고, Stage.Buff·스폰 JSON 함정 목록·새 NPC 실행은 아직 별도입니다.

2026-11-14: Stage.xlsx에 StageExit 탭을 추가했습니다. 출구 한 행에 출발·목적 Stage와 도착 앵커를 명시하며 편도·다중 출구를 지원합니다. 기존 Stage·GateConfig 탭은 유지합니다. [기획자 작성 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20K9%20맵%20공급과%20연결%20확인%20안내.md) · [클라이언트 설계](../Human_Ghost-/Docs/개발자용%20설계문서/맵%20출구와%20도착%20앵커%20연결%20설계.md). 방식별 조건 검사 코드를 포함한 DeployData.exe를 재생성했습니다.

## 목차

1. [현재 공급 구조 — 2026-11-13](#현재-공급-구조--2026-11-13)
2. [기획자 실행 방법](#기획자-실행-방법)
3. [전체 처리 흐름](#전체-처리-흐름)
4. [폴더와 배포 경로](#폴더와-배포-경로)
5. [기존 엑셀 규칙](#기존-엑셀-규칙)
6. [도구의 책임 분리](#도구의-책임-분리)
7. [데이터 정의와 상속](#데이터-정의와-상속)
8. [수치·문자 원칙](#수치문자-원칙)
9. [임시 파일과 실패 처리](#임시-파일과-실패-처리)
10. [개발자: 실행파일 갱신과 검사](#개발자-실행파일-갱신과-검사)
11. [보류·추가 확인](#보류추가-확인)
12. [현재 클라이언트와 원본 공급 경계](#현재-클라이언트와-원본-공급-경계)

## 현재 공급 구조 — 2026-11-13

```mermaid
flowchart LR
    A[기존 엑셀 탭·JSON 원본] --> B[DeployData.exe 검사]
    B --> C[CSV·JSON·최초 정의·자동 로딩 계획 배포]
    C --> D[형제 클라이언트: CSV 다음 JSON 읽기]
    D --> E[준비된 게임 기능에서 데이터 사용]
```

현재 34개 탭을 처리하며 배포 CSV 29개와 상태·아이템 정의 JSON 5종을 구분합니다. 별도 원본은 스폰 4개·서낭당 6개·갈림길 1개·대사 4개로 총 15개이며 공통 파이프라인이 검사·배포합니다. 클라이언트 경로는 Assets/Data/Csv·Assets/Data/Json·Assets/3.Script/Data이며 두 프로젝트는 같은 부모 폴더에 둡니다. 일반 정의 클래스는 보존하고 생성 enum은 매번 갱신합니다.

재화 ID는 혼 1·엽전 2입니다. 서낭당 비용식과 갈림길 계산식·일회 지급·저장 기반은 클라이언트에 연결됐습니다. GateConfig는 현재 빈 표입니다. 컷씬은 클라이언트에 Ending 22003과 두 구간이 공급됐고 Intro·Ledger는 없습니다. 미연결 관문 표식은 클라이언트에서 임시로 생성하지 않으며, 실제 갈림길 도착 영역·운영 맵의 컷씬 실행 담당·미디어 주소 연결은 후속입니다. ExecuteReward·CorruptionStep은 로딩만 준비됐으며 게임 소비는 아직 연결되지 않았습니다. [현재 구현](../Human_Ghost-/Docs/개발자용%20설계문서/현재%20구현과%20검증%20현황.md)·[기획자 공통 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20공통%20모듈%20연결과%20확인%20안내.md)를 봅니다.

`Docs/개발자_제안사항_1109.md`는 기획자가 개발자에게 전달한 원본입니다. 구현 현황이나 개발 결과를 그 문서에 덧쓰지 않고 클라이언트의 개발자 설계·기획자 안내에 기록합니다.
인귀 2D 액션게임의 데이터 원본과 검사·추출·배포 도구입니다. 기획자가 기존 엑셀 규칙에 맞춰 데이터를 작성하고 실행파일을 실행하면, 클라이언트의 읽기·객체 변환·저장소 등록에 필요한 파일까지 배포합니다.

디스코드 머지 알림 설정과 연결 테스트는 [알림 가이드](Docs/%EB%94%94%EC%8A%A4%EC%BD%94%EB%93%9C%20%EC%95%8C%EB%A6%BC%20%EC%84%A4%EC%A0%95%20%EC%95%88%EB%82%B4.md)를 참고합니다.

## 기획자 실행 방법

사운드 정의 표는 `tables/Sound.xlsx`의 Sound 탭입니다. 7행부터 ID·Address·Category·Volume·Loop·FadeInMs·FadeOutMs를 입력하며 Note는 추출하지 않습니다. 기존 도구가 CSV·최초 정의·자동 로딩 계획을 배포합니다. 현재 Sound 3001~3023과 클라이언트의 주소 준비·동기 재생·정지 기반이 연결돼 있습니다. 추가 상황 조건과 최종 청취는 후속입니다. [사운드 테이블 작성·배포 안내](../Human_Ghost-/Docs/기획자용%20안내문서/기획자용%20사운드%20테이블%20작성과%20배포%20안내.md)를 참고합니다.

`spawn/*.json`은 UTF-8·JSON 문법·MaxMonsterCount 상한 검사 후 클라이언트 `Assets/Data/Json/spawn`에 같은 파일명으로 자동 배포합니다. 새 파일은 추가하고 기존 배포 파일은 갱신합니다. 이 파일은 시트 정의 클래스·자동 로딩 계획 생성 대상이 아니며 실제 맵·몬스터 스폰 연결과는 별도입니다. 최대 수와 전체 수량을 배포 전에 검사합니다. 실제 앵커·리소스 연결과 최종 배치는 Unity에서 확인합니다. `--check`는 복사하지 않습니다.

컷씬 순서·시간·주소를 작성하는 표는 tables/Cutscene.xlsx의 Cutscene·CutsceneStep 탭입니다. [기획자용 컷씬 데이터 작성과 사용 안내](Docs/기획자용%20컷씬%20데이터%20작성과%20사용%20안내.md)를 참고합니다. 클라이언트에 Ending 22003·구간 22101/22102가 배포됐습니다. Intro·Ledger 행과 실제 미디어·맵 실행 담당 연결은 남았습니다. SkipHoldMs 열은 실제 원본에서 삭제됐으며 클라이언트 정의도 별도 수정했습니다. 현재 스킵은 Enter 한 번입니다.

체력바의 프리팹·앵커 선택·크기·표시 여부는 [체력 표시 설정 작성과 배포 안내](Docs/체력%20표시%20설정%20작성과%20배포%20안내.md)를 참고합니다. 원본은 tables/HealthDisplayConfig.xlsx입니다. 위치는 씬 또는 먼저 생성한 부모 프리팹 인스턴스의 빈 앵커로 정합니다. 데이터 검사와 프리팹 파일명 누락·중복 검사는 배포 전에 실행하고 Unity에서는 프리팹 내부 연결을 확인합니다.

일반 프리팹 배치는 앵커 이름 선택을 기본으로 설계합니다. 다만 2026-11-04 몬스터 배치 방향은 플랫폼 JSON에 몬스터 코드·수량을 함께 두고 플랫폼 기준으로 배치하는 방향입니다. 실제 공급은 FormatVersion2의 지형 앵커 기준 Points이며 실행 시 자동 분산은 하지 않습니다. 기존 앵커 기능은 유지하며 공통 이름 연결과 각 기능의 풀링·회수 정책은 구분합니다.

맵 구조물·배경·오브젝트·몬스터의 배치 데이터를 협의할 때는
[맵 구성과 몬스터 배치 데이터 제안서](Docs/맵%20구성과%20몬스터%20배치%20데이터%20제안서.md)를 참고합니다.
FormatVersion2 실제 필드·배포와 실행 참조·맵별 수량·후속 풀링을 구분한 문서입니다. 현재 배포 JSON은 산길 8002가 상한 9·실제 9마리, 협곡 8003이 상한 30·실제 30마리입니다. 스폰·서낭당·갈림길 JSON 11개는 2026-11-12 대조에서 원본과 배포가 일치했습니다.

1. DataSheet와 Human_Ghost-를 같은 부모 폴더에 둡니다. 최초 전환 시 양쪽 저장소를 함께 최신화합니다.
2. `tables` 아래 엑셀을 수정하고 저장합니다.
3. `DeployData.exe`를 더블클릭합니다.
4. 완료 문구를 확인하고 엔터 키로 종료합니다. 실패하면 화면에 표시된 파일·탭·셀·원인을 확인합니다.

Windows x64용 실행파일에 .NET 런타임과 C# 검사기를 포함하므로 기획자 PC에는 .NET SDK·런타임을 별도로 설치하지 않습니다. `DeployData.cmd`도 같은 실행파일을 호출합니다. EXE와 tables 폴더를 함께 유지합니다.

검사만 실행할 때는 다음 명령을 사용합니다. 클라이언트에 배포하지 않습니다.

```powershell
.\DeployData.exe --check
```

작성 예시와 규칙 설명은 [기획자 가이드](Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EB%B0%B0%ED%8F%AC%20%EA%B0%80%EC%9D%B4%EB%93%9C.md)를 참고합니다.

추후 콘텐츠 사용 여부와 플레이어 해금을 구분해 열을 추가하는 방법은 [콘텐츠 잠금 컬럼 작성안](Docs/%EC%BD%98%ED%85%90%EC%B8%A0%20%EC%9E%A0%EA%B8%88%EA%B3%BC%20%ED%95%B4%EA%B8%88%20%EC%BB%AC%EB%9F%BC%20%EC%9E%91%EC%84%B1%EC%95%88.md)을 참고합니다. 잠금 컬럼 공급과 클라이언트 공통 판단 코어는 준비했고 실제 실행 경계 적용은 남아 있습니다.

## 전체 처리 흐름

```mermaid
flowchart TD
    A[기존 엑셀 탭의 지정 규칙·값] --> B[파일·탭 자동 탐색]
    B --> C[타입·범위·중복·참조 검사]
    C --> D[CSV·JSON 추출·정의 클래스 생성]
    C --> P[자동 로딩 계획 생성]
    D --> E[추출 데이터 재읽기 비교]
    P --> F[생성 코드·실제 클라이언트 호환성 검사]
    E --> G[클라이언트 배포]
    F --> G
    G --> H[Unity 코드 반영·에셋 참조 갱신]
    H --> I[CSV 다음 JSON 순차 초기화]
    I --> J[새 테이블 식별자 조회 준비]
    C -->|실패| X[배포 중단]
    E -->|실패| X
    F -->|실패| X
    G -->|쓰기 실패| R[기존 배포 상태로 원복]
```

새 파일·탭을 추가해도 클라이언트 초기화 목록을 사람이 수정하지 않습니다. 형식·그룹·상속·묶음 규칙으로 자동 로딩 계획을 생성합니다. 다만 새 데이터를 사용하는 전투·화면 같은 게임 기능은 별도로 구현합니다. 새 타입은 Unity가 코드를 반영한 뒤 사용할 수 있으며 이미 빌드한 게임은 재빌드가 필요합니다.

## 폴더와 배포 경로

```text
공통 부모 폴더/
├── DataSheet/
│   ├── tables/                  ← 값과 기존 탭 규칙을 담은 원본 엑셀
│   ├── stats/item/              ← 아이템 스탯 예시
│   ├── Tools/                   ← 검사·추출·생성·배포 소스
│   ├── Docs/기획자 데이터 작성과 배포 가이드.md     ← 기획자 가이드
│   ├── DeployData.exe          ← 설치 없이 사용하는 실행 도구
│   └── DeployData.cmd          ← 실행파일 호출 배치
└── Human_Ghost-/
    └── Assets/
        ├── Data/Csv/
        ├── Data/Json/
        └── 3.Script/Data/
            └── Generated/GeneratedDataLoadPlan.cs
```

| 출력 | DataSheet 기준 상대 경로 | 갱신 정책 |
| --- | --- | --- |
| CSV | `../Human_Ghost-/Assets/Data/Csv` | 매번 갱신 |
| JSON | `../Human_Ghost-/Assets/Data/Json` | 매번 갱신 |
| 일반 정의 C# | `../Human_Ghost-/Assets/3.Script/Data` | 파일이 없을 때만 최초 추가 |
| 생성 enum | `../Human_Ghost-/Assets/3.Script/Data/Generated/Enums`와 기존 StateKey.cs | 매 배포 갱신 |
| 자동 로딩 계획 | `../Human_Ghost-/Assets/3.Script/Data/Generated/GeneratedDataLoadPlan.cs` | 매번 갱신 |

기존 일반 정의 클래스는 덮어쓰거나 자동 삭제하지 않습니다. 기존 컬럼·생성자 변경은 개발자가 해당 클래스에도 반영합니다. enum은 원본 시트에서 매번 갱신하므로 직접 수정하지 않습니다. 자동 로딩 계획도 수동 수정하지 않습니다. 삭제한 탭은 다음 계획에서 빠지고 이전 배포 데이터와 생성기 소유 enum은 정리합니다. 갱신 파일의 Unity 메타는 유지합니다.

클라이언트의 `.datasheet-generated.json`은 도구가 관리하는 배포 파일 목록입니다. 수동 파일 보호와 이전 배포 정리에 사용합니다. 이전 스크립트 경로의 목록은 새 `3.Script` 경로로 해석합니다.

## 기존 엑셀 규칙

```mermaid
flowchart LR
    R[기존 README 탭: 기획 설명 유지] --> S[기존 데이터 탭]
    S --> B1[B1: 설명·타입·검사·상속 지정]
    S --> B2[B2: CSV, 또는 JSON,으로 시작]
    S --> B5[B5: 추출 제외 컬럼]
    S --> H[6행: 컬럼명]
    H --> V[7행부터 값 / A열 첫 빈칸에서 종료]
```

새 규칙 탭이나 외부 스키마 JSON은 만들지 않습니다. B3·B4 등 기존 설명도 유지합니다. README·Reference·StatCurve·Balance·Formula 탭은 추출하지 않으며, B5에 지정한 Name·Note 등은 데이터와 클래스 모두에서 제외합니다. 수식은 값으로 저장한 원본을 사용합니다.

`tables` 아래 새 xlsx와 새 탭을 자동 탐색합니다. 탭 이름은 전체 파일에서 유일해야 하며 클래스명으로 사용할 수 있는 영문 식별자를 사용합니다. 컬럼별 타입은 B1에 명시하고 값으로 추측하지 않습니다. ID는 기본적으로 필수 양의 정수·중복 금지이며 그룹 키는 필수 정수입니다.

현재 입력은 정수·문자열·Y/N 플래그와 선택 값입니다. 지원 규칙의 정확한 표기와 예시는 [기획자 가이드](Docs/%EA%B8%B0%ED%9A%8D%EC%9E%90%20%EB%8D%B0%EC%9D%B4%ED%84%B0%20%EC%9E%91%EC%84%B1%EA%B3%BC%20%EB%B0%B0%ED%8F%AC%20%EA%B0%80%EC%9D%B4%EB%93%9C.md)를 따릅니다.

## 도구의 책임 분리

```mermaid
flowchart TD
    I[입력: 엑셀 값·셀 위치] --> S[규칙: 기존 B1 지정 해석]
    S --> V[검사: 타입·값·관계]
    V --> C[CSV 추출]
    V --> J[JSON 추출]
    V --> D[정의 클래스 생성]
    V --> P[자동 로딩 계획 생성]
    C --> O[재읽기 비교]
    J --> O
    D --> K[내장 컴파일러 검사]
    P --> K
    K --> L[실제 클라이언트 코드와 호환성 검사]
    O --> E[배포·실패 원복]
    L --> E
```

입력·검사·형식별 추출·코드 생성·배포를 분리합니다. 값 변환·이름·출력 경로는 공통 정책을 사용합니다. 클라이언트 호환성 검사에는 형제 저장소의 실제 스크립트를 사용하므로 두 저장소가 같은 부모 폴더에 있어야 합니다. 검사기는 클라이언트에 배포하지 않습니다.

## 데이터 정의와 상속

```mermaid
classDiagram
    CharacterStat <|-- UnitStat
    CharacterStat <|-- Player
    CharacterStat <|-- Monster
    CharacterStat <|-- Boss
    CharacterStat <|-- Elite
    Boss o-- BossState
    Elite o-- EliteState
    class CharacterStat {
        <<abstract>>
        공통 읽기 전용 스탯
    }
```

공통 스탯은 기반 클래스에 한 번만 선언합니다. Player·Monster는 공통 정의와 고유 컬럼을 연결하고, Boss·Elite는 공통 정의와 상태 목록을 조합합니다. 여러 BossState 페이즈 행은 한 보스의 상태 배열입니다.

| 현재 출력 | 내용 |
| --- | --- |
| CSV 13개 | Buff, Cutscene, CutsceneStep, HealthDisplayConfig, Language, Monster, Player, Popup, Skill, Stage, StageLayer, State, UnitStat |
| JSON 4개 | Item, PlayerState, BossState, EliteState |
| 정의 C# 21개 | 탭별 17개와 CharacterStat, Boss, Elite, StateKey |
| 자동 로딩 계획 1개 | 현재 시트의 초기화 연결 |

Item은 배열로, 상태 데이터는 지정한 그룹 키별 States 배열로 출력합니다. 빈 상태 시트는 빈 배열입니다. 클라이언트 정의는 읽기 전용이며 현재 체력·상태 타이머 같은 가변 실행 상태와 분리합니다.

## 수치·문자 원칙

기본 수치는 32비트 정수, 시간은 밀리초, 확률 분모는 10000입니다. 확률값과 배율을 구분하고 각 필드의 단위를 따릅니다. CritDamage·Skill.Damage는 정수 추가 피해입니다. 이동은 시트의 타일×100 단위를 사용하며 엔진 변환은 클라이언트 책임입니다.

플래그는 원본·CSV에서 Y/N, JSON과 C#에서는 참·거짓 값입니다. 텍스트와 생성 코드는 UTF-8을 사용합니다. CSV는 바이트 순서 표시 없이 줄바꿈 문자 LF로 저장합니다. 설명·주석·로그·직접 작성한 오류 안내는 한글로 작성합니다.

## 임시 파일과 실패 처리

추출·컴파일 결과는 윈도우 임시 폴더에서 만들고 종료 시 정리합니다. DataSheet에 outputs·생성 데이터 복사본·bin·obj를 남기지 않습니다. 실행 도구인 EXE는 공유에 필요한 파일이므로 저장소에 둡니다.

검사 실패 시 기존 배포를 변경하지 않습니다. 배포 쓰기에 실패하면 기존 파일로 원복합니다. 원복까지 실패했을 때만 필요한 복구 자료를 임시 폴더에 보존하고 위치를 안내합니다. 복구 자료는 문제 해결 전 임의로 삭제하지 않습니다.

## 개발자: 실행파일 갱신과 검사

```mermaid
flowchart LR
    A[도구 소스 수정] --> B[자체 실행형 EXE 생성]
    B --> C[현재 시트·자동 계획 검사]
    C --> D[기존 실행파일 교체]
    D --> E[소스와 EXE 함께 공유]
```

실행파일을 만드는 개발 PC에만 .NET 10 SDK와 최초 패키지 다운로드가 필요합니다.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/Publish-DataExport.ps1
```

회귀 검사 도구는 다음 명령으로 실행합니다. 새 파일/탭 자동 로딩과 식별자 조회도 검사합니다. 이번 전체 점검은 EXE --check를 실행한 범위이며 이 회귀 명령을 새로 실행한 결과로 표기하지 않습니다.

```powershell
dotnet run --project Tools/DataExporter.Checks
```

생성 코드와 클라이언트 연결은 내장 컴파일러로 검사하므로 배포 EXE가 외부 dotnet을 실행하지 않습니다. 도구 소스를 바꾸면 EXE도 다시 만들어 함께 공유합니다. 데이터 값만 수정할 때는 EXE 재생성이 필요하지 않습니다.

## 보류·추가 확인

버프 실제 효과, 스폰 JSON 원본·생성, 몬스터 풀링 원본은 이후 작업입니다. `stats/item`은 예시이며 공식 배포 대상이 아닙니다. 보류된 파일의 존재를 요구하지 않습니다.

빈 시트의 참조 규칙 자체를 검사하는 보완은 남아 있습니다. 현재 데이터 검사 통과와 모든 미래 규칙의 검증을 동일하게 보지 않습니다.

2026-11-03 점검에서는 EXE --check의17탭·정의21·계획1과 클라이언트 데이터875·코어462, Unity 참조 컴파일 경고0·오류0을 확인했습니다. 과거14탭·정의18·CS0649 실패 기록을 현재 결과로 사용하지 않습니다. 실제 Unity Play·완주·출시 실행파일은 이번 점검에서 재검증하지 않았습니다.

기존 정의 보존 정책은 유지합니다. 현재 호환성 검사는 컴파일 중심이므로 시트 구조와 실제 정의 생성자의 차이를 명시적으로 비교하는 보완이 필요합니다. 빈 시트의 참조 규칙 검사와 함께 다음 개선 대상으로 기록합니다. 기존 정의 자동 덮어쓰기나 별도 규칙 탭 추가는 이 보완의 전제가 아닙니다.

기존 앵커 Play 메뉴 검사는 사용자 직접 실행 통과 기록을 유지하며 현재 병합 상태에서 재실행한 결과는 아닙니다. 새 Host 수명·운영 씬·최종 화면·플레이어 빌드는 별도 확인 대상이고 씬 연결 보류도 유지합니다. 상세 설계 점검은 형제 클라이언트의 Docs/개발자용 설계문서/설계 기준 점검과 개선 방향.md를 따릅니다.

기획자 제어형 콘텐츠 잠금과 플레이어 해금은 컬럼·정의·배포와 ContentAccess 판단 코어까지 준비했습니다. 실제 맵 입장·스킬·아이템·몬스터 생성 적용은 미연결입니다. 기획자 잠금이 전체 콘텐츠에 대한 상위 제어이고, 플레이어 해금은 그중 필요한 콘텐츠에만 적용한다는 방향을 유지합니다.

최근 점검 기준일: 2026-11-03. 수동 저장 정책은 사용자 확정이 우선이며 저장 기록은 런타임 사용자 파일이므로 콘텐츠 배포 도구가 생성하지 않습니다.

## 현재 클라이언트와 원본 공급 경계

2026-11-09: 스폰 원본은 spawn/8001·8002·8003·8005.json입니다. 검사·배포 후 StageContentSet이 같은 배포 파일을 참조합니다. 현재 산길은 9마리, 협곡은 매복 4마리를 포함해 30마리입니다. 맵별 최대 수는 JSON의 MaxMonsterCount에서, 실제 수량·종류·위치는 Monsters·MonsterCount·Points에서 조정합니다. 도구에 30을 고정하지 않습니다. [작성·배포 방법](Docs/맵%20구성과%20몬스터%20배치%20데이터%20제안서.md)을 따릅니다.

HealthDisplayConfig의 앵커 원본 셀은 PlayerHealthAnchor로 변경했고 기존 클라이언트 프리팹·검사 예제 이름과 일치시켜 배포했습니다. 기존 서식·다른 셀은 보존했습니다. 배포 실행파일도 다시 생성했습니다. 검사 75개와 배포 전 19탭·정의23·자동계획1·스폰4가 통과했으며 실제 Unity 플레이는 별도입니다.
