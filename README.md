# 00_TimeScheduler (Vcd)

적층·공정 장비용 **PC 제어·HMI·모션(SPiiPlus)·PLC 맵**을 담는 .NET 솔루션입니다. 요구·아키텍처·로드맵은 [`docs/`](docs/)와 [`AGENTS.md`](AGENTS.md)를 기준으로 합니다.

---

## 요구 사항

- **.NET SDK 10** (솔루션 타깃: `net10.0` / WPF는 `net10.0-windows`)
- **Windows** — `Vcd.Hmi.Wpf` 실행 및 WPF 빌드
- 실제 ACS 통신: MMI **SPiiPlus .NET** 설치 후 [`external/SpiiPlus/README.txt`](external/SpiiPlus/README.txt)대로 `ACS.SPiiPlusNET6.dll`을 `external/SpiiPlus/`에 복사(저장소에는 DLL을 포함하지 않음)

---

## 빌드·테스트

저장소 루트에서:

```bash
dotnet build src/Vcd.slnx -c Release
dotnet test src/Vcd.slnx -c Release
```

개발 시 Debug로 동일하게 실행하면 됩니다.

---

## 솔루션 구성 (`src/`)

| 프로젝트 | 역할 |
|----------|------|
| `Vcd.Contracts` | 공용 계약·설정·정의 |
| `Vcd.Plc.Map` | PLC 맵 레이아웃·스냅샷·시뮬레이터 |
| `Vcd.Equipment.Core` | 장비 스냅샷, 인터락, 시퀀스 관련 코어 |
| `Vcd.Equipment.History` | 이력(부가 모듈) |
| `Vcd.Equipment.Logging` | CSV 로깅(RFC 4180)·보관 정리 |
| `Vcd.Motion.SpiiPlus` | `IMotionCommands` / `IMotionGateway`, JobQueue, PC 전역 미러, Stub |
| `Vcd.Hmi.Wpf` | WPF HMI(테마·뷰·로그 뷰어 등) |
| `*.Tests` | 위 모듈 단위 테스트 |

솔루션 파일: [`src/Vcd.slnx`](src/Vcd.slnx)

---

## 기타 폴더

- **`docs/`** — SPEC, 로드맵, 개발 가이드
- **`sequences/`** — 시퀀스 샘플(JSON 등)
- **`analytics/`** — 분석 보조 스크립트·메모([`analytics/README.md`](analytics/README.md))
- **`.cursor/rules/`** — Cursor 에이전트용 역할 규칙(선택)

---

## 2026-04-02 작업 요약 (feature1)

이 브랜치 일괄 반영 내용을 한 줄로 묶으면 다음과 같습니다.

- **모션**: ACS SPiiPlus 연동 계약에 맞춘 `IMotionCommands`·`IMotionGateway`, 단일 워커 `MotionJobQueue`, `MotionPcGlobalMirror`(전 벡터 Write·연결 시 시드), `StubMotionGateway`로 DLL 없이 UI·시퀀스 검증 가능
- **PLC**: 맵 직렬화·머지·인메모리 브로커·시뮬레이터 및 테스트
- **장비 코어**: `EquipmentSnapshot`·팩토리, 인터락·시퀀스 방향 스캐폴딩, 테스트
- **로깅**: CSV 작성·디렉터리 레이아웃·보관 정리, HMI **로그 뷰어** 창
- **HMI**: `appsettings.json`, 서비스 등록, MVVM 셸·테마·뷰 정리
- **문서**: 아키텍처·모션·시퀀스·UI SPEC 및 로드맵·가이드 보강, HMI 시퀀스 관련 [`docs/CONVENTIONS_Hmi_Sequences.md`](docs/CONVENTIONS_Hmi_Sequences.md), [`docs/PLAN_Hmi_Sequence_Execution.md`](docs/PLAN_Hmi_Sequence_Execution.md)
- **협업**: [`AGENTS.md`](AGENTS.md) 및 `.cursor/rules/` 에이전트 규칙 추가

빌드는 통과했으며, Release 기준 단위 테스트 **32건 통과**(Motion·Logging·Core·History·Plc.Map)입니다. WPF 프로젝트는 `HelixToolkit.Wpf`에 대한 **NU1701** 호환 경고가 있을 수 있습니다.

---

## 다음 단계

의존 순서는 [`docs/ROADMAP.md`](docs/ROADMAP.md)를 따릅니다 (PLC → 스냅샷/인터락 → 시퀀스 → 모션 통합 등).
