# ProgMan v3 Stage Spec

## 방향

각 스테이지는 고유 콘셉트와 추천 진화를 가진다. 추천 진화는 클리어 필수 조건이 아니며, 현재 개굴이의 `evolutionId`가 스테이지의 `recommendedEvolutionId`와 일치할 때만 전투 보너스를 제공한다.

복잡한 속성 상성표, 입장 제한, 강제 진화는 만들지 않는다.

## Stage 데이터

`StageDefinition`은 다음 필드를 가진다.

- `id`
- `stageNumber`
- `name`
- `description`
- `theme`
- `type`
- `recommendedEvolutionId`
- `bonusType`
- `bonusValue`
- `monsterCount`
- `monsterHpMultiplier`
- `monsterAttackMultiplier`
- `rewardGold`
- `rewardExp`

`theme`은 `rain_forest`, `burning_cave`, `vine_swamp` 중 하나다. `type`은 `normal`, `swarm`, `boss`, `survival` 중 하나다.

`monsterCount`는 동시에 등장하는 몬스터 수가 아니라, 해당 스테이지 안에서 순차적으로 처리하는 몬스터/wave 수다. 현재 wave는 스테이지들의 `monsterCount` 누적값으로 어느 스테이지에 속하는지 계산한다.

`rewardGold`와 `rewardExp`는 v3에서는 스테이지 메타데이터다. 이번 버전에서는 새 골드 저장소, 상점, 장비, 오프라인 보상 확장으로 연결하지 않는다.

## 초기 9스테이지

초기 스테이지는 1~9까지 구성하며 추천 진화는 비/불/나무 순서로 순환한다.

- Stage 1: 비개굴이 추천, `rain_forest`, `skill_area_up`
- Stage 2: 불개굴이 추천, `burning_cave`, `attack_up`
- Stage 3: 나무개굴이 추천, `vine_swamp`, `damage_reduce`
- Stage 4: 비개굴이 추천
- Stage 5: 불개굴이 추천
- Stage 6: 나무개굴이 추천
- Stage 7: 비개굴이 추천
- Stage 8: 불개굴이 추천
- Stage 9: 나무개굴이 추천

9스테이지 이후에는 같은 9스테이지 데이터를 다시 순환해 방치형 진행을 계속한다.

## 보너스 적용

현재 개굴이의 `evolutionId`가 현재 스테이지의 `recommendedEvolutionId`와 같으면 보너스가 적용된다.

- `attack_up`: 개굴이 공격력을 배율로 증가시킨다.
- `skill_area_up`: 현재 단일 타겟 전투 엔진에서는 스킬 피해 배율로 적용한다.
- `damage_reduce`: 개굴이가 받는 피해 감소율을 올린다. 나무개굴이의 guard 스킬 피해 감소와 함께 적용되며 최대치로 제한한다.
- `exp_up`, `gold_up`: 타입과 표시 문구는 지원하지만 초기 1~9스테이지에서는 사용하지 않는다.

보너스 계산은 React 컴포넌트가 아니라 `stageLogic`, `frogEvolutionLogic`, `battleEngine` 계층에서 처리한다.

## 화면 표시

스테이지 패널은 다음 정보를 표시한다.

- 현재 스테이지 이름
- 스테이지 콘셉트와 타입
- 추천 진화
- 현재 진화
- 보너스 적용 여부
- 적용 중인 보너스 내용

추천 진화가 아니어도 전투, 패배, 부활, 다음 wave 진행은 그대로 가능해야 한다.
