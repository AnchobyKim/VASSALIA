# 영입·강화 및 동적 상점 확률 Feature Spec

## 문서 제어

- Feature ID: `FEAT-SHOP-001`
- 상태: 설계 확정 / 구현 예정
- 권위: 2026-08-09 사용자 기획서, `Vassalia_GDD_KR.md`
- 기존 연계: `REQ-DEMO-006`, `REQ-DEMO-013`, `REQ-DEMO-025`, `REQ-DEMO-031`
- 설계 리뷰: `REVIEW-SHOP-001`
- 검증 수준: Document Review

이 문서는 기존의 단일 기물 카드 보상을 `영입`과 `강화`로 분리하고, 활성 기물 종류 수에 따라 4·5코스트의 실제 상점 확률을 계산하는 기능의 구현 기준이다. 이 문서와 충돌하는 기존 전투 기물 보상 규칙은 이 기능이 구현되는 시점부터 대체된다.

## 1. 확정된 플레이어 경험

- 영입은 비활성 기물 한 종을 활성화하고, 기본 총 복사본 안에서 1장을 즉시 지급하며, 다음 전투 상점 1회에 별도 예약 슬롯으로 그 기물을 확정 제시한다.
- 강화는 활성 기물 한 종의 총/남은 복사본만 늘리고 즉시 기물을 지급하지 않는다.
- 4·5코스트의 전체 등장률은 활성 종류 수에 따라 최소~최대 확률 사이에서 선형 보간한다.
- 같은 코스트 내부에서는 남은 복사본 비율로 개별 기물을 뽑는다.
- 정제는 활성 종류 감소로 코스트 전체 등장률을 낮출 수 있지만, 남은 기물 사이 경쟁을 줄인다.
- 4코스트 기본 총량 8, 5코스트 기본 총량 5로 인해 고코스트 3성은 강화 투자 없이는 불가능하다.

## 2. 요구사항

| Requirement ID | 요구사항 | 상태 |
| --- | --- | --- |
| `REQ-SHOP-001` | 모든 기물은 런 중 활성/비활성 상태와 총/남은/플레이어 보유 복사본 수를 갖는다. 비활성 기물은 일반 상점 후보가 아니다. | Planned |
| `REQ-SHOP-002` | 일반 전투의 기물 성장 보상은 활성 기물만 후보로 삼는 강화 보상이어야 하며, 선택 시 코스트별 `+6/+5/+4/+2/+2`를 총/남은 복사본에 더하고 즉시 지급하지 않는다. | Planned |
| `REQ-SHOP-003` | 영입 보상은 독립적으로 호출 가능하고 비활성 기물 3종을 제시한다. 선택 시 코스트별 총량 `20/20/15/8/5`로 활성화하고 그 안에서 1장을 즉시 지급한다. | Planned |
| `REQ-SHOP-004` | 영입한 기물은 다음 전투 상점 1회에 일반 5슬롯과 별개인 예약 슬롯에 확정 제시한다. 정상 가격을 지불하며, 미구매 시 복사본을 풀로 반환하고 예약을 종료한다. | Planned |
| `REQ-SHOP-005` | 4·5코스트 실제 확률은 활성 종류 수와 남은 복사본 유무를 반영해 최소~기존 최대 확률 사이를 선형 보간하고 `fullActivationCount=5`에서 상한에 도달한다. 기존 최대 확률이 0인 레벨은 항상 0이다. | Planned |
| `REQ-SHOP-006` | 4·5코스트 확률을 먼저 확정한 뒤 남은 확률을 해당 레벨에서 허용된 1·2·3코스트의 기존 상대 비율로 재분배하며 합계는 100%여야 한다. | Planned |
| `REQ-SHOP-007` | 코스트 선택 후 개별 기물은 해당 코스트의 모든 활성·추첨 가능 기물의 남은 복사본 합계에 대한 자기 남은 복사본 비율로 추첨한다. 구매/판매/합성/3성 제외의 기존 복사본 회계는 보존한다. | Planned |
| `REQ-SHOP-008` | 상점은 현재 실제 코스트 확률을 표시하고, 도메인은 코스트/기물 확률, 활성 종류, 총/남은 복사본, 3성 가능 여부, 영입/정제 후 확률 조회를 제공한다. | Planned |

`REQ-DEMO-006`은 풀·경제의 기존 기반 요구로 유지하며 `REQ-SHOP-001`~`008`이 동적 확률과 성장 보상을 확장한다. `REQ-DEMO-025`와 `REQ-DEMO-031`의 기존 단일 기물 카드 보상 의미는 `REQ-SHOP-002`와 `REQ-SHOP-003`으로 대체되며, 카드 선택/확인과 덱 이동 애니메이션 같은 공통 UX 계약은 재사용한다.

## 3. 데이터 계약

| 데이터 | 분류 | 기본값 | 검증 |
| --- | --- | --- | --- |
| 레벨별 최대 코스트 확률 | Authored balance | 기존 1~10 테이블 | 각 행 비음수, 기존 합계 100 |
| 레벨별 4코 최소 확률 | Authored balance | `0/0/0/0/1/2/4/7/8/10%` | 같은 레벨 최대 이하 |
| 레벨별 5코 최소 확률 | Authored balance | `0/0/0/0/0/0/0.5/1/3/5%` | 같은 레벨 최대 이하; 소수 지원 |
| 최대 도달 활성 종류 수 | Authored balance | 4코 5종, 5코 5종 | 2 이상 |
| 신규 영입 총 복사본 | Authored balance | 1~5코 `20/20/15/8/5` | 1 이상, 즉시 지급분 포함 |
| 강화 추가 복사본 | Authored balance | 1~5코 `6/5/4/2/2` | 양의 정수 |
| 기물 풀 엔트리 | Runtime state | active, total, remaining, owned | `total = remaining + owned + shop-reserved` 회계 보존 |
| 영입 예약 | Runtime state | unit ID, next-shop-only, offered/consumed | 동시 예약 정책은 1차 범위에서 1개 |

프로토타입 수치는 사용자 기획에 의해 Confirmed Prototype Default다. 최종 밸런스는 아니며 코드 상수 대신 현재 프로젝트의 직렬화 가능한 밸런스 데이터 구조로 분리한다.

## 4. 확률 규칙

추첨 가능한 활성 종류 수는 `Active && !PermanentlyRemoved && !ThreeStarDisabled && RemainingCopies > 0`인 서로 다른 기물 수다. 활성 종류가 있어도 해당 코스트의 남은 복사본 합이 0이면 그 코스트는 0%로 처리한다.

```text
if levelMax[cost] == 0 or drawableActiveCount == 0:
    actual[cost] = 0
else if cost in {4, 5}:
    t = Clamp01((drawableActiveCount - 1) / (fullActivationCount[cost] - 1))
    actual[cost] = Lerp(levelMin[cost], levelMax[cost], t)

remainder = 100 - actual[4] - actual[5]
actual[1..3] = remainder * normalized(levelMax[1..3] where levelMax > 0)
unitSlotProbability = actual[unit.cost] * unit.remaining / drawableRemainingAtCost
```

확률 계산은 소수점(최소 0.5%)을 보존해야 한다. 표시 반올림과 추첨 정밀도는 분리하고, 최종 누적 분포가 정확히 100%가 되도록 마지막 허용 코스트에 잔차를 배정한다.

## 5. 작업

| Task ID | Requirement | Unity Agent 산출물 | 검증 |
| --- | --- | --- | --- |
| `TASK-SHOP-001` | `REQ-SHOP-001`, `003`, `007` | `UnitPoolState`의 초기/활성화/강화/즉시 지급 원자적 회계와 조회 API | Edit Mode 회계 테스트 |
| `TASK-SHOP-002` | `REQ-SHOP-005`, `006`, `007` | 데이터 기반 동적 확률 계산기와 가중 추첨 통합 | Test A~E, I~J |
| `TASK-SHOP-003` | `REQ-SHOP-002` | 기존 전투 기물 보상을 강화 보상으로 전환; 활성 후보 전용 | 강화 선택/비활성 배제 테스트 |
| `TASK-SHOP-004` | `REQ-SHOP-003` | 별도 영입 보상 세션과 호출 진입점; 3종 비활성 후보 | Test F 및 후보 중복/고갈 테스트 |
| `TASK-SHOP-005` | `REQ-SHOP-004` | 다음 상점 1회 예약 슬롯, 구매/미구매 반환, 정상 가격 | Test H 및 상점 잠금/리롤 회귀 |
| `TASK-SHOP-006` | `REQ-SHOP-008` | 실제 확률 표시와 영입/강화 정보 모델·조회 API | UI 모델 정적/Play Mode 검증 |
| `TASK-SHOP-007` | `REQ-SHOP-005`, `006` | 최대/최소/fullActivation/복사본/강화량 직렬화 데이터와 validator | 잘못된 데이터 거부 테스트 |
| `TASK-SHOP-008` | 전체 | 구매·판매·합성·3성 제외·리롤·보상·방랑자 추가·정제 회귀 테스트 | 기존 기능 회귀 + A~J |

## 6. BDD 수용 기준

| Acceptance ID | Requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| `AC-SHOP-001-A` | `REQ-SHOP-005` | 레벨 10이고 추첨 가능한 활성 5코가 1종이다. | 실제 코스트 확률을 계산한다. | 5코 확률은 5%이며 25%가 아니다. | Not tested |
| `AC-SHOP-002-B` | `REQ-SHOP-005` | 레벨 10, 5코 최소 5%, 최대 25%, 기준 5종, 활성 2종이다. | 실제 확률을 계산한다. | 5코 확률은 10%다. | Not tested |
| `AC-SHOP-003-C` | `REQ-SHOP-005` | 레벨 10이고 추첨 가능한 활성 5코가 5종 이상이다. | 실제 확률을 계산한다. | 5코 확률은 25%이며 초과하지 않는다. | Not tested |
| `AC-SHOP-004-D` | `REQ-SHOP-006` | 레벨 10, 실제 4코 20%, 5코 10%다. | 남은 확률을 기존 1:2:4 비율로 재분배한다. | 결과는 10/20/40/20/10%이고 합계는 100%다. | Not tested |
| `AC-SHOP-005-E` | `REQ-SHOP-007` | 실제 5코 확률 10%, Demon Lord 6장, Slime Queen 4장이 남았다. | 한 슬롯의 기물 확률을 계산한다. | Demon Lord 6%, Slime Queen 4%다. | Not tested |
| `AC-SHOP-006-F` | `REQ-SHOP-003` | 비활성 5코를 영입하고 기본 총량은 5다. | 영입을 확정한다. | total=5, owned=1, remaining=4이며 총량을 6으로 만들지 않는다. | Not tested |
| `AC-SHOP-007-G` | `REQ-SHOP-002` | 5코 총량이 5다. | +2 강화를 두 번 선택한다. | 총량은 7, 9가 되고 9에서 3성 제작 가능이지만 3성이 자동 지급되지는 않는다. | Not tested |
| `AC-SHOP-008-H` | `REQ-SHOP-004` | 신규 기물을 영입했다. | 다음 전투 상점을 연다. | 일반 확률 5칸과 별도로 예약 1칸이 표시되며 일반 5칸 확률은 변하지 않는다. | Not tested |
| `AC-SHOP-009-I` | `REQ-SHOP-005` | 특정 코스트의 추첨 가능한 활성 기물이 0종이다. | 실제 확률을 계산한다. | 해당 코스트는 0%다. | Not tested |
| `AC-SHOP-010-J` | `REQ-SHOP-005`, `006` | 활성 기물은 있지만 해당 코스트 남은 복사본 합이 0이다. | 실제 확률을 계산한다. | 해당 코스트는 0%이고 남은 확률은 허용된 1~3코에 재분배된다. | Not tested |
| `AC-SHOP-011-REINFORCE` | `REQ-SHOP-002` | 활성/비활성 기물이 함께 존재한다. | 일반 전투 강화 후보를 생성하고 하나를 선택한다. | 후보는 활성 기물만 포함하고 total/remaining만 증가하며 owned는 변하지 않는다. | Not tested |
| `AC-SHOP-012-RESERVATION` | `REQ-SHOP-004` | 영입 예약 슬롯의 기물을 구매하지 않았다. | 상점을 종료하거나 예약 수명을 소모한다. | 제시 중 차감된 1장은 정상 풀로 반환되고 예약은 종료된다. | Not tested |
| `AC-SHOP-013-LEVEL-GATE` | `REQ-SHOP-005`, `006` | 레벨 3이고 4·5코 활성 기물이 있다. | 실제 확률을 계산한다. | 기존 최대가 0인 4·5코는 0%이고 1~3코만 등장한다. | Not tested |
| `AC-SHOP-014-REGRESSION` | `REQ-SHOP-007` | 상점에서 기물을 구매·판매·합성하고 3성을 완성/판매한다. | 각 행동 이후 풀 회계를 검사한다. | 구매 -1, 판매 반환, 합성 중복 차감 없음, 3성 상점 제외/판매 후 복귀의 기존 의미가 유지된다. | Not tested |

## 7. 범위 제외와 열린 질문

- 후보 추천 AI, 천장, 대규모 풀 관리 UI, 시작 활성 풀 개편, 모든 시너지 기반 가중치는 이번 기능 범위가 아니다.
- 영입 보상 발생 주기는 밸런스 데이터/진행 호출부가 소유한다. 정확한 주기는 후속 밸런싱 대상이며 구현을 막지 않는다.
- 동시 영입 예약이 2개 이상 쌓이는 진행 규칙은 현재 범위에서 발생시키지 않는다. 호출부가 새 영입을 열기 전에 기존 예약을 소모해야 한다.

## 8. Unity Agent Handoff

- 기존 `ShopOddsTable`, `UnitPoolState`, `DemoRunState`, `DemoHud.ShopOddsRow`를 확장하고 병렬 시스템을 만들지 않는다.
- 현재 코드는 4·5코 기본량 10, 정적 정수 확률, 전체 로스터 전투 보상, 선택 보상 즉시 지급을 사용하므로 네 지점 모두 요구와 불일치한다.
- 먼저 확률/회계 도메인과 Edit Mode 테스트를 구현하고, 보상 세션과 예약 UI를 연결한다.
- Input Agent에는 `AC-SHOP-008-H`, `012-RESERVATION`, `014-REGRESSION`의 실제 클릭·리롤·상점 종료 흐름을 인계한다.

