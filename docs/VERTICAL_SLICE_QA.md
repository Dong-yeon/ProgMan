# ProgMan v11 1지역 버티컬 슬라이스 QA

## 목표
- 새 게임 시작부터 1지역 보스 `먹구름 두꺼비` 클리어와 2지역 `불씨 동굴` 해금까지 확인한다.
- v11에서는 저장 스키마를 바꾸지 않고, 1지역 성장 속도와 안내 UX를 안정화한다.
- 추천 진화는 클리어 필수 조건이 아니라 전투를 더 수월하게 만드는 보너스로 유지한다.

## 밸런스 기준
- Stage 3 클리어 전후, 늦어도 Stage 4 보스 진입 전에는 Lv.10 진화 선택이 가능해야 한다.
- Stage 1은 안정 클리어, Stage 2는 낮은 위험, Stage 3은 첫 긴장 구간으로 작동해야 한다.
- Stage 4 보스는 추천 진화 기준 안정적이어야 하며, 비추천 진화도 추가 성장 후 클리어 가능해야 한다.
- active clear 보상 효율은 offline reward와 defeat memory보다 높아야 한다.

## 수동 QA 체크리스트
- Fresh save에서 Lv.1 `base_frog`로 시작한다.
- Stage 1이 `빗물 숲길`과 `rain_frog` 추천으로 표시된다.
- Stage 1 클리어 후 Gold/EXP가 증가하고 `pet_snail`이 해금된다.
- Stage 3 클리어 전후로 Lv.10에 도달하고 진화 가능 알림이 표시된다.
- 진화 선택 후 현재 진화, 추천 진화, 추천 보너스 적용 여부가 `StagePanel`에 맞게 표시된다.
- Stage 3의 clear condition은 실제 흐름에 맞게 연속 웨이브 생존으로 읽힌다.
- 패배 시 retry wave가 현재 stage 시작 wave로 돌아가고, 같은 stage/evolution 패배 기억은 1회만 지급된다.
- Stage 4 진입 시 보스전 알림과 보스 HUD가 표시된다.
- Stage 4 클리어 후 보스 보상, 연꽃심 기억, 2지역 해금 로그가 확인된다.
- 새로고침 후 wave, frog, lotus memory, companions, gold, 2지역 해금 상태가 복원된다.
- 오프라인 보상은 최고 클리어 stage 기준으로 계산되고, locked region stage를 기준으로 쓰지 않는다.

## 회귀 확인
- 비추천 진화로도 성장 후 1지역 클리어가 가능하다.
- sprite sheet가 없어도 fallback sprite가 표시된다.
- battle log는 stage, reward, lotus, AI, companion, level-up 메시지를 읽을 수 있다.
- 모바일 폭에서 알림, HUD, battle field, side panels가 서로 겹치지 않는다.
