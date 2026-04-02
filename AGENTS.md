# 작업 협약 (AGENTS)

사람과 AI 도우미가 이 저장소에서 일할 때 공통으로 따르는 **최소 협약**이다. 매 대화마다 같은 지시를 길게 반복하기보다, 이 문서와 필요 시 [`.cursor/rules/`](.cursor/rules/)의 역할별 규칙을 참조한다.

**ACS 모션·버퍼 계약**은 [`docs/SPEC_Motion_SpiiPlus.md`](docs/SPEC_Motion_SpiiPlus.md)를 따른다. 상위(UI·시퀀스)는 **`IMotionCommands`**; 통신 원시는 **`IMotionGateway`**. PC→ACS **전역 배열**은 드라이버 **미러(섀도) + 전체 벡터 Write**·Connect/Activate 시 **1회 Read**로 시드(SPEC §9).

**규칙은 한 번에 완성하지 않는다.** 작업을 진행하며 이 문서와 `agent-*.mdc`를 **하나씩** 보완한다.

---

## 표준 워크플로 (worktree 미사용)

Git **worktree**는 현재 이 협약 범위에 넣지 않는다 (필요 시 나중에 문서에 추가).

권장 순서:

1. **탐색** — 관련 파일·위치·패턴 좁히기 ([`agent-explore.mdc`](.cursor/rules/agent-explore.mdc))
2. **짧은 변경안** — 불릿 3~7, 코드 최소 ([`agent-implement.mdc`](.cursor/rules/agent-implement.mdc)의 `변경안(짧게)`)
3. **수정** — 승인된 범위에서 구현 ([`agent-implement.mdc`](.cursor/rules/agent-implement.mdc))
4. **테스트·빌드·린트** — 예: `dotnet build` / `dotnet test` ([`agent-verify.mdc`](.cursor/rules/agent-verify.mdc))
5. **결과 요약·다음 액션** — 성공·실패 모두 ([`agent-verify.mdc`](.cursor/rules/agent-verify.mdc))
6. **(선택) diff 중심 보고** — PR 스타일 요약 ([`agent-review.mdc`](.cursor/rules/agent-review.mdc)의 선택 블록)

계획만 먼저 고정할 때는 [`agent-plan.mdc`](.cursor/rules/agent-plan.mdc)를 쓴다. 작업 단계(Plan의 4번)를 위 1~5와 맞출 수 있다.

---

## diff 중심 보고 템플릿 (선택)

품질 이슈 나열([`agent-review.mdc`](.cursor/rules/agent-review.mdc) 본문)과 **구분**하여, “무엇이 바뀌었는지” 위주로 쓸 때 아래 제목을 그대로 사용한다.

### 변경 파일 목록

- 경로 불릿

### 핵심 diff 요약

- 파일별로 **무엇·왜** 한두 문장 (긴 코드 인용은 최소화)

### 리스크·사이드 이펙트

- 부수 영향·가능한 문제·완화 한 줄씩

### 롤백 방법

- 예: 되돌릴 커밋, 되돌릴 브랜치, `git` 한 줄 명령 (실제 상태에 맞게 기술)

---

## Cursor 역할 규칙 (`@`로 붙여 사용)

| 규칙 파일 | 용도 |
|-----------|------|
| [`.cursor/rules/agent-plan.mdc`](.cursor/rules/agent-plan.mdc) | 계획서만 (코드·터미널 없음) |
| [`.cursor/rules/agent-explore.mdc`](.cursor/rules/agent-explore.mdc) | 읽기 전용 탐색 |
| [`.cursor/rules/agent-implement.mdc`](.cursor/rules/agent-implement.mdc) | 범위 내 구현 |
| [`.cursor/rules/agent-verify.mdc`](.cursor/rules/agent-verify.mdc) | 빌드·테스트·린트 해석 |
| [`.cursor/rules/agent-review.mdc`](.cursor/rules/agent-review.mdc) | 리뷰·(선택) diff 보고 |

필요할 때만 해당 규칙을 대화에 포함한다. 전역 자동 적용은 사용하지 않는다 (`alwaysApply: false`).

---

## 외부 PR 코멘트 분류

[`.cursor/rules/code-review-comment-classifier.mdc`](.cursor/rules/code-review-comment-classifier.mdc) — 리뷰 문구를 심각도로 나눌 때만 사용.
