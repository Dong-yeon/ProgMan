# ProgMan Stage Spec

## 스테이지 설계 방향

각 스테이지는 고유 콘셉트와 추천 진화를 가진다. 추천 진화는 클리어 필수 조건이 아니라, 해당 스테이지를 더 유리하게 진행할 수 있는 보너스다.

## Stage 데이터

현재 MVP의 `StageDefinition`은 다음 필드를 가진다.

- `id`
- `stageNumber`
- `name`
- `recommendedEvolutionId`
- `theme`
- `bonusType`
- `bonusValue`

`bonusType`은 MVP에서 `hp`, `attack`, `defense` 중 하나로 시작한다. `bonusValue`는 곱셈 배율로 사용한다. 예를 들어 `attack`과 `1.15`는 공격력 15% 보너스다.

## 추천 진화 순환

MVP는 기존 Wave 흐름을 유지하기 위해 3개 Wave를 1개 Stage로 본다.

- Stage 1: 비개굴이 추천, HP 보너스
- Stage 2: 불개굴이 추천, 공격 보너스
- Stage 3: 나무개굴이 추천, 방어 보너스

Stage 3 이후에는 같은 추천 구조를 순환할 수 있도록 `getStageForWave`에서 Stage 데이터를 조회한다.

## 보너스 적용 규칙

현재 개굴이의 `evolutionId`가 현재 스테이지의 `recommendedEvolutionId`와 같으면 보너스가 적용된다.

- 일치하지 않아도 스테이지 진행은 막히지 않는다.
- 복잡한 속성 상성표는 만들지 않는다.
- 보너스는 전투 Actor 능력치를 만들거나 동기화할 때 반영된다.

## 화면 표시

전투 화면의 사이드 패널에 현재 Stage, 테마, 추천 개굴이, 보너스 내용을 표시한다. 추천 진화와 현재 진화가 일치하면 패널 상태가 `보너스 적용`으로 바뀐다.
