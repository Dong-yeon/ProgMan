# ProgMan v8 Offline Reward Spec

## 방향

오프라인 방치 보상은 앱을 닫아둔 시간에 대한 보조 성장 보상이다. 실제 전투, AI 판단, 패배, 스테이지 클리어, 연꽃심 기억 획득은 오프라인 중에 시뮬레이션하지 않는다.

보상은 로드 시 자동 지급하지 않는다. 저장 데이터로부터 pending 보상을 계산하고, 사용자가 `보상 수령`을 눌렀을 때만 골드와 경험치를 적용한다.

## 저장

SaveData version은 `3`이다.

`offlineReward.lastOfflineRewardAtMs`가 오프라인 보상 계산 기준 시간이다. v2 저장은 `savedAtMs`를 기준으로 이 값을 채워 v3로 마이그레이션한다.

## 시간 정책

- 최소 보상 시간: 60초
- 최대 누적 보상 시간: 4시간
- 60초 미만이면 보상 UI를 표시하지 않는다.
- 보상 수령 후에만 `lastOfflineRewardAtMs`를 갱신한다.

## 보상 기준

보상 기준 스테이지는 `progress.clearedStageIds` 중 가장 높은 `stageNumber`의 스테이지다. 클리어한 스테이지가 없으면 1스테이지를 기준으로 계산한다.

`currentStageId`는 현재 도전 중인 미클리어 스테이지일 수 있으므로 오프라인 보상 기준으로 사용하지 않는다.

## 공식

```ts
offlineMinutes = floor(cappedElapsedMs / 60000)

goldPerMinute = max(1, round(stage.rewardGold * 0.35))
expPerMinute = max(4, round(stage.rewardExp * 0.45))

rewardGold = goldPerMinute * offlineMinutes
rewardExp = expPerMinute * offlineMinutes
```

추천 진화 보너스는 v8 오프라인 보상에 적용하지 않는다.
