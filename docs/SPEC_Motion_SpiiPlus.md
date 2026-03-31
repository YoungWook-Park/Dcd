# SPEC: SPiiPlus 연동·버퍼·JobQueue

| 항목 | 내용 |
|------|------|
| 관련 | 장비 디바이스 화면 Timeout 전달 |

---

## 1. 변수 계약 (요약)

| 방향 | 그룹 | 용도 |
|------|------|------|
| PC → ACS | `PC_ACS_DISTANCE/VELOCITY/ACC/DEC/JERK(i)` | 프로파일 |
| PC → ACS | `RD_Ena_CMD`, `RD_Disable_CMD`, `RD_Halt_CMD`, `RD_Fcle_CMD`, `RD_Abs_CMD`, `RD_Inc_CMD`, `RD_pJog_CMD`, `RD_nJog_CMD`, `RD_Home_CMD` | 펄스 트리거 |
| ACS → PC | `ACS_PC_CURRENT_POS_AXISn`, `ACS_PC_IS_HOME_AXISn`, … `P_LIMIT`/`N_LIMIT` | 모니터링 |
| 공유 | `ON_MONITORING_FLAG` | 버퍼9 루프 제어 |

---

## 2. 버퍼 9 (모니터링)

- 본체: `while(ON_MONITORING_FLAG)` … `FPOS`/`MFLAGS`/`MST`/`FAULT` 매핑.
- **Activate**: `ON_MONITORING_FLAG = 1`, 버퍼 실행(또는 이미 상주 시 플래그만).
- **Deactivate**: `ON_MONITORING_FLAG = 0` → 루프 종료 → (필요 시) STOP → 연결 해제.

---

## 3. PC 측 JobQueue

- **단일 백그라운드 워커**에서 SPiiPlus API 호출(스레드 안전).
- 작업: Connect, Disconnect, WriteVariable(펄스), WaitForCondition(폴링+Timeout).
- **Timeout**: 디바이스 설정(ms)을 Connect·각 Job의 `CancellationTokenSource.CancelAfter(timeout)`에 전달.

---

## 4. Stub

- ACS DLL 미설치 환경에서는 `IMotionGateway` No-op 또는 인메모리 축 상태로 UI·시퀀스만 검증.

---

## 5. 변경 이력

| 일자 | 내용 |
|------|------|
| 2026-03-31 | 초안 |
