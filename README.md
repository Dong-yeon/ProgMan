# ProgMan

ProgMan은 개구리 캐릭터가 자동 전투를 통해 성장하고, Lv.10 이후 여러 진화 형태를 선택하며, 지역과 스테이지를 돌파해 나가는 2D 방치형 성장 RPG 프로토타입입니다. 현재 구현은 Vite + React + TypeScript 기반의 브라우저 MVP이며, 전투 루프와 성장/진화/저장/오프라인 보상/동료/튜토리얼 흐름을 한 화면에서 검증할 수 있도록 구성되어 있습니다.

## 현재 상태

- 브라우저에서 실행되는 React 기반 전투 MVP입니다.
- 기본 개구리에서 `rain_frog`, `fire_frog`, `wood_frog` 진화 선택을 지원합니다.
- `rain_forest`, `ember_cave`, `vine_swamp` 지역과 12개 스테이지 데이터가 준비되어 있습니다.
- 자동 전투, 보스 스테이지, 패배/재도전, 연꽃 심장 기억, 동료 보너스, 오프라인 보상, localStorage 저장을 포함합니다.
- 런타임 개구리 스프라이트는 `src/assets/sprites/frogs/*.svg`를 사용하며, `src/assets/sprites/samples/frogs/`의 PNG는 리뷰용 샘플 자산입니다.

## 기술 스택

- React 19
- TypeScript 5.8
- Vite 7
- pnpm workspace

## 실행 방법

### 요구 사항

- Node.js
- pnpm

pnpm이 없다면 Corepack 사용 환경에서 다음 명령으로 준비할 수 있습니다.

```bash
corepack enable
```

### 설치

```bash
pnpm install
```

### 개발 서버

```bash
pnpm dev
```

Vite가 표시하는 로컬 주소를 브라우저에서 열면 됩니다. 보통 `http://localhost:5173`에서 실행됩니다.

### 타입 검사

```bash
pnpm typecheck
```

### 프로덕션 빌드

```bash
pnpm build
```

### 빌드 결과 미리보기

```bash
pnpm preview
```

## 주요 기능

- 자동 전투 루프: 개구리와 몬스터가 `BattleActor` 상태를 기반으로 이동, 공격, 피해, 회복, 사망/다운 상태를 처리합니다.
- 성장 시스템: 경험치, 레벨, 기본 능력치, 진화별 능력치 배율을 반영합니다.
- 진화 시스템: Lv.10 이후 비, 불, 나무 계열 진화를 선택하고, 진화별 스킬과 전투 성향을 적용합니다.
- 스테이지/지역 진행: 지역별 추천 진화와 스테이지 보너스를 통해 전투 능력치를 보정합니다.
- 보스/패배 흐름: 보스 스테이지, 패배 오버레이, 연꽃 심장 기반 재도전을 지원합니다.
- 연꽃 심장: 진화 기억과 퇴화 흐름을 통해 반복 성장의 기반을 제공합니다.
- 동료 시스템: 조건을 만족하면 동료가 해금되고, 장착 시 공격력/체력/획득량 등 보너스를 제공합니다.
- 저장/복원: game mode, 개구리 상태, wave, 재화, 동료, 튜토리얼, 오프라인 보상 상태를 localStorage에 저장합니다.
- 오프라인 보상: 마지막 저장 시각을 기준으로 제한 시간 내 경험치 보상을 계산합니다.
- 아트 리뷰 패널: 런타임 자산과 별도로 리뷰용 스프라이트 샘플을 확인할 수 있습니다.

## 프로젝트 구조

```text
src/
  App.tsx                         # 앱 진입점
  main.tsx                        # React 마운트
  styles.css                      # 전체 화면 스타일
  components/
    battle/                       # 전투 화면, HUD, 필드, 로그, 패배 오버레이
    frog/                         # 개구리 상태, 진화, 연꽃 심장 패널
    companions/                   # 동료 카드와 장착 UI
    tutorial/                     # 코치 메시지와 도움말 UI
    art/                          # 아트 리뷰 패널
    effects/                      # 전투 시각 효과
    save/                         # 저장 디버그 패널
    sprite/                       # 스프라이트 애니메이션/폴백
  game/
    ai/                           # 타겟 선택과 스킬 의사결정
    companions/                   # 동료 정의, 해금, 장착, 보너스 계산
    data/                         # 지역, 스테이지, 보스, 몬스터, 스킬, 진화 데이터
    feedback/                     # 전투 피드백 이벤트와 카메라 흔들림
    logic/                        # 전투, 성장, 진화, 재화, 지역/스테이지 로직
    offline/                      # 오프라인 보상 계산/관리
    rendering/                    # 스프라이트 정의와 프레임 계산
    save/                         # 저장 타입, 기본값, 마이그레이션, 검증, 매니저
    state/                        # 전투/개구리 상태 생성과 동기화
    tutorial/                     # 튜토리얼 정의, 선택, 진행 관리
    types/                        # 도메인 타입
  assets/
    sprites/                      # 런타임 SVG와 리뷰용 PNG 샘플

docs/                             # 기획, QA, 포팅, 아트 방향 문서
```

## 핵심 파일

- `src/components/battle/ProgManBattlePage.tsx`: 현재 게임 화면의 상태 조립, 전투 tick, 저장, 튜토리얼, 패널 렌더링을 담당합니다.
- `src/game/logic/battleEngine.ts`: 자동 전투 진행과 전투 이벤트 생성을 담당합니다.
- `src/game/data/frogEvolutions.ts`: 개구리 진화 정의와 스킬 구성을 관리합니다.
- `src/game/data/stages.ts`: 12개 스테이지, 보스, 보상, 추천 진화 보너스를 정의합니다.
- `src/game/save/saveManager.ts`: localStorage 기반 저장/불러오기 흐름을 담당합니다.
- `src/game/offline/offlineRewardCalculator.ts`: 오프라인 보상 계산을 담당합니다.
- `src/game/rendering/spriteDefinitions.ts`: 런타임 스프라이트 계약을 정의합니다.

## 문서

- `docs/MVP_SCOPE.md`: MVP 범위
- `docs/PROGMAN_MVP.md`: 초기 MVP 정의
- `docs/PROGMAN_V2_MVP.md`: v2 MVP 정의
- `docs/STAGE_SPEC.md`: 스테이지 시스템
- `docs/REGION_BOSS_SPEC.md`: 지역과 보스 진행
- `docs/FROG_EVOLUTION_SPEC.md`: 진화 시스템
- `docs/LOTUS_HEART_SPEC.md`: 연꽃 심장 시스템
- `docs/OFFLINE_REWARD_SPEC.md`: 오프라인 보상
- `docs/TUTORIAL_UX_SPEC.md`: 튜토리얼 UX
- `docs/COMBAT_FEEDBACK_SPEC.md`: 전투 피드백
- `docs/art/`: 아트 방향과 샘플 리뷰 체크리스트

## 개발 메모

- 런타임 자산 교체와 리뷰용 샘플 제작은 분리해서 다룹니다.
- 전투 수치나 진행 규칙을 바꿀 때는 `battleEngine`, `growthFormula`, `stageLogic`, `recommendationLogic`, `frogEvolutionLogic`의 계약을 함께 확인하세요.
- 저장 구조 변경 시 `SAVE_DATA_VERSION`, 마이그레이션, 저장 검증 로직을 같이 갱신해야 합니다.
- UI 변경 후에는 `pnpm typecheck`, `pnpm build`와 함께 실제 브라우저 동작을 확인하는 것을 권장합니다.

## 검증 체크리스트

변경 후 최소한 아래 명령을 실행합니다.

```bash
pnpm typecheck
pnpm build
```

화면 동작이 관련된 변경이라면 개발 서버에서 다음 항목도 확인합니다.

- 전투가 자동으로 진행되는지
- 레벨업과 진화 UI가 정상적으로 표시되는지
- 보스/패배/재도전 흐름이 깨지지 않는지
- 저장 후 새로고침 시 상태가 복원되는지
- 런타임 스프라이트와 리뷰용 샘플 자산이 혼동되지 않는지
