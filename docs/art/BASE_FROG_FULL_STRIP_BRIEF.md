# ProgMan v17.3 Base Frog Full Strip Brief

## 목적

이 문서는 `base_frog` 64x64 full animation strip sample 제작 기준을 정의한다.
v17.3 결과물은 리뷰용 sample asset이며, 기존 runtime asset인 `src/assets/sprites/frogs/base_frog.svg`를 교체하지 않는다.

## 산출물

```text
src/assets/sprites/samples/frogs/base_frog/base_frog_full_strip_sample_v1_64x64.png
```

## 기본 규격

- 대상: `base_frog`
- 용도: sample / review only
- 이미지 형식: transparent PNG
- frame size: `64x64`
- columns: `14`
- rows: `2`
- total frames: `24`
- physical slots: `28`
- unused slots: `24-27`, intentionally transparent
- sheet size: `896x128`
- display review scale: `64px` 원본, `96px` 게임 표시 후보
- anchor: bottom-center
- runtime 연결: v17.3 범위 밖

## Frame Order

| State | Frames | Count | Loop |
| --- | ---: | ---: | --- |
| idle | 0-3 | 4 | true |
| hop | 4-7 | 4 | true or short repeat |
| attack | 8-11 | 4 | false |
| skill | 12-17 | 6 | false |
| hit | 18-19 | 2 | false |
| downed | 20-23 | 4 | false |

The sheet keeps `14 columns / 2 rows` for runtime compatibility planning. This creates 28 physical slots; only frames `0-23` are populated in v17.3, and slots `24-27` stay transparent.

## Pose Brief

### idle

- 기존 `base_frog_idle_sample_v1.png`의 비율, 색상, 눈 크기, 초보 영웅 실루엣을 유지한다.
- 작은 호흡감 정도만 허용한다.
- 발 기준선은 안정적으로 유지한다.

### hop

- 기존 `base_frog_hop_sample_v1.png`의 공중 동작을 기준으로 한다.
- crouch, lift, peak, landing 흐름이 읽혀야 한다.
- 게임 표시 크기 `96px`에서 idle과 명확히 구분되어야 한다.

### attack

- 기존 `base_frog_attack_sample_v1.png`의 짧은 근접 공격 방향을 유지한다.
- skill처럼 강한 이펙트나 과한 힘 표현은 넣지 않는다.
- impact 후보 frame은 `10`이다.

### skill

- 기본 개굴이의 작은 폴짝 내려찍기 또는 충격 준비 동작이다.
- attack보다 동작 폭은 크지만 진화체처럼 강해 보이면 안 된다.
- sprite 안에 큰 마법 이펙트, 광원, 폭발은 넣지 않는다.
- skill peak 후보 frame은 `14` 또는 `16`이다.

### hit

- 맞고 짧게 움찔하는 2프레임 반응이다.
- 몸이 살짝 뒤로 밀리거나 눈/표정이 흔들리는 정도가 적절하다.
- 개그처럼 보일 만큼 과장하지 않는다.

### downed

- 완전한 전투 종료가 아니라 패배/부활 루프에 어울리는 귀여운 쓰러짐이다.
- 너무 무겁거나 잔인한 표현은 금지한다.
- revive는 ActorState가 아니므로 이 strip의 필수 상태에 포함하지 않는다.

## 색상 / 실루엣 / 기준선 규칙

- 기존 v17.2 sample 3종과 같은 캐릭터로 보여야 한다.
- 5-7색 중심 팔레트를 우선한다.
- 작은 장식보다 큰 눈, 둥근 머리, 2족보행 발 실루엣을 우선한다.
- 모든 frame은 `64x64` 캔버스 안에 들어가야 한다.
- bottom-center anchor 기준으로 배치한다.
- 좌우 반전 시 어색한 비대칭 장식은 피한다.
- 특정 기존 IP 캐릭터처럼 보이면 reject 대상이다.

## 제작 원칙

- 기존 `idle/hop/attack` sample을 seed로 삼는다.
- 독립 frame 생성으로 스타일이 흔들리지 않게 한다.
- full strip은 sample 경로에만 둔다.
- runtime 교체는 리뷰와 v17.4 검증 뒤 별도 작업으로 진행한다.
