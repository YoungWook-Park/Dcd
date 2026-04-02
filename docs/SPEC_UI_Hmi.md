# SPEC: WPF HMI (셸·레시피·티칭·매뉴얼·디바이스)

| 항목 | 내용 |
|------|------|
| 관련 | [PRD_Lamination_Simulator.md](PRD_Lamination_Simulator.md) |
| 구현 규약·폴더·네이밍 | [CONVENTIONS_Hmi_Sequences.md](CONVENTIONS_Hmi_Sequences.md) |

---

## 1. 창·테마

- `WindowStyle="None"`, `ResizeMode="CanResize"`, 커스텀 제목줄(드래그 이동).
- 상단/메인 메뉴 끝: **최소화**, **종료** — `Content` 옆 **작은 아이콘**.
- **다크 테마** 리소스 딕셔너리(배경·포그라운드·Border·Button·DataGrid).

---

## 2. 하단 내비게이션

탭 또는 버튼 바: **디바이스** | **레시피** | **티칭** | **매뉴얼**  
중앙 `ContentControl` + `DataTemplate`로 뷰 전환 (MVVM).

---

## 3. 레시피

- 경로: `D:\VCD_Recipe`, JSON 파일.
- 좌: 리스트; 우: `TabControl` 세부 항목.
- 컨텍스트 메뉴: **이 레시피 적용**, **복사**, **삭제**.
- 저장/불러오기 버튼.
- 파일 없음 → **No Recipe** 상태.

---

## 4. 티칭

- 상하 2분할: 좌 — 모터 표(이름, 포지션명, 티칭값, vel/acc/dec, 이동 버튼), 하단 **Jog**(속도+좌우 누름 유지), **IncMove**(속도+거리+Move), **Stop**(빨간 강조 스타일).
- 좌측 상단/툴바: **레시피 저장/불러오기**.
- 우: 선택 축 상태(ServoOn, Home, Moving, Fault, ±Limit 등), 명명 규칙 `UpperChamber_Z`, `Motor_U` 등.

---

## 5. 매뉴얼

- 시퀀스 단위 동작 버튼(Pick/Place 등) — DO/워드와 매핑.
- **PLC I/O 패널**: DO 토글/펄스, DI 표시; **진공도·레귤레이터·ESC** 모니터링.
- **스테이지 진공 On/Off**: 피드백 일치 시 버튼 **녹색**, 연결 실패/타임아웃 **빨강**.

---

## 6. 디바이스

- PLC: IP/Port, Timeout, **시뮬 모드** 체크.
- 모션: 동일 + SPiiPlus 연결 옵션.

---

## 7. 공통 UI

- `IDialogService`: 메시지/확인/에러 — 기본 `MessageBox` 대신 스타일 통일.

---

## 8. 변경 이력

| 일자 | 내용 |
|------|------|
| 2026-03-31 | 초안 |
