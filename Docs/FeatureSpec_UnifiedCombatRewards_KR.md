# FEAT-REWARD-001 — 일반/엘리트/보스 통합 전투 보상

## 목표

기존 `DemoRunState`, `UnitPoolState`, 동적 상점 확률, 기물 카드 UI, 유물 카탈로그를 재사용해 전투 종료 보상을 하나의 단계형 상태로 관리한다. 별도 RewardManager는 만들지 않는다.

## 상태 계약

`CombatRewardStage`가 진행을 단일하게 통제한다.

`StrategyChoice → RecruitmentChoice | ReinforcementChoice | LootChoice → (BossRelicChoice → SynergyChoice?) → ReadyToComplete`

- `ReadyToComplete` 이전에는 노드 완료가 불가능하다.
- 보스는 1단계 전략 보상을 완료해야 보스 유물 3종이 생성된다.
- 왕실 문장 선택 시 시너지 확정 전에는 완료할 수 없다.
- `BattleParticipantsSnapshot`은 전투 종료 시 출전 Unit ID와 모든 Lineage/Job을 복사해 이후 배치 변경과 분리한다.

## REQ

- REQ-REWARD-001: 일반은 영입/강화/전리품 중 하나를 선택한다.
- REQ-REWARD-002: 엘리트는 정예 영입/정예 강화/정예 전리품 중 하나를 선택하고 별도 +2 Gold를 받는다.
- REQ-REWARD-003: 보스는 대영입/대강화/보스 전리품 완료 후 서로 다른 미보유 보스 유물 3종 중 하나를 반드시 선택한다.
- REQ-REWARD-004: 일반 유효 레벨은 Lv+1, 엘리트/보스는 Lv+2이며 최대 10이다.
- REQ-REWARD-005: 후보가 없는 코스트는 가중치 0으로 만들고 남은 원래 상점 확률의 상대 비율로 매 추첨마다 재정규화한다.
- REQ-REWARD-006: 영입은 스냅샷 태그를 하나 이상 공유하는 비활성 기물만 사용하며 공유 태그 수에 따른 추가 가중치는 없다.
- REQ-REWARD-007: 영입은 기본 총 복사본 안에서 1장을 즉시 지급하고 일반/엘리트 1회, 보스 2회 예약한다.
- REQ-REWARD-008: 강화는 활성·비3성 기물만 사용하고 동일 코스트 안에서 `1/sqrt(totalCopies)`를 적용한다. 선택 시 total/remaining만 증가한다.
- REQ-REWARD-009: 전리품 결과는 선택 전 숨기며 Normal 60/35/5, Elite 45/35/20, Boss 50/40/10을 사용한다.
- REQ-REWARD-010: 수치 표는 `RewardBalanceData`에서 조정 가능하다.
- REQ-REWARD-011: 보스 유물은 Boss rarity/category로 일반 유물 풀과 분리하며 12종 효과를 데이터 ID와 기존 계산 훅으로 적용한다.
- REQ-REWARD-012: 미해결 보상, 예약 잔여 방문, 직전 강화 ID, 보유 보스 유물, 왕실 문장 태그는 직렬화 가능한 상태 형태를 유지한다.

## 보스 유물 데이터

| ID | 이름 | 계열 | 핵심 효과 |
|---|---|---|---|
| kings_conscription | 왕의 징집령 | 영입/강화 | 영입 +1, 강화 -1 |
| pioneers_compass | 개척자의 나침반 | 영입/강화 | 비연결 비활성 후보 정확히 1 |
| royal_contract | 왕실 계약서 | 영입/강화 | 예약 -1G, 최소 1 |
| blacksmiths_crown | 대장장이의 왕관 | 영입/강화 | 강화량 증가, 후보 -1 |
| obsession_hammer | 집착의 망치 | 영입/강화 | 직전 강화 후보 가중치 2배 |
| future_blueprint | 미래의 설계도 | 영입/강화 | 일반 강화 Lv+2, 저코스트 지급 -1 |
| golden_display | 황금 진열대 | 상점/경제 | 상점 6칸, 리롤 +1G |
| lock_of_fate | 운명의 자물쇠 | 상점/경제 | 상점 첫 리롤 무료, 잠금 금지 |
| merchants_crown | 상인의 왕관 | 상점/경제 | 첫 구매 -1G, 판매 -1G |
| royal_crest | 왕실 문장 | 시너지/전투 | 선택 시너지 가상 +1 |
| empty_throne | 빈 왕좌 | 시너지/전투 | 배치 +1, 아군 최대 체력 -10% |
| greed_vault | 탐욕의 금고 | 상점/경제 | 즉시 +15G, 기물 가격 +1G |

## BDD 수용 기준

- AC-REWARD-N1..N9: 일반 유효 레벨, 스냅샷 태그, 활성 제외, 코스트 재정규화, 부족 보정, 풀 증감, 전리품 합계 100을 검증한다.
- AC-REWARD-E1..E5: Lv+2, 영입 최대 4, 강화량 9/8/6/3/2, 공통 +2G 중복 지급을 검증한다.
- AC-REWARD-B1..B8: 2단계 차단, 영입 예약 2회, 강화량, 전리품 합계, 보스 유물 중복/보유/일반 풀 제외를 검증한다.
- AC-REWARD-R1..R12: 각 보스 유물의 계산 훅을 결정론적으로 검증한다.

## 구현 파일

- `Assets/_Project/Scripts/Run/RewardBalanceConfig.cs`
- `Assets/_Project/Scripts/Run/DemoRunState.CombatRewards.cs`
- `Assets/_Project/Scripts/Run/DemoRunState.cs`
- `Assets/_Project/Scripts/Run/DemoNodeContent.cs`
- `Assets/_Project/Scripts/Presentation/DemoHud.cs`
- `Assets/_Project/Scripts/Combat/SynergySnapshot.cs`
- `Assets/_Project/Scripts/Combat/CombatSimulation.cs`
