# Windows 패처 빌드

Windows 64비트와 .NET Framework 4.8 환경에서 `src` 폴더의 `build.cmd`를 실행합니다. 빌드한 파일은 저장소 루트의 `out` 폴더에 생성됩니다. 별도 패키지를 내려받지 않습니다.

- `Patcher.cs`는 Windows Forms 사용자 인터페이스와 명령행 진입점입니다.
- `Engine.cs`는 Xbox 디스크의 파일 목록을 읽고 입력과 결과를 검증합니다.
- `patch.gz`는 v0.93 전용 파일별 변경 데이터와 출력 디렉터리 정보입니다. 오른쪽 스틱 카메라와 0x101 기반 한글 실행 파일을 만드는 변경분을 포함합니다. 자체 시작 프로그램도 포함하며 컴파일할 때 EXE 리소스로 들어갑니다.
- [start.s](start.s)는 디스크 시작용 프로그램의 소스입니다. 이 프로그램은 디스크의 `pso_kr.xbe`를 호출합니다. 배포 리소스에 빌드된 시작 프로그램이 이미 들어 있어 패처 빌드에는 별도 Xbox 도구가 필요하지 않습니다.

## 명령행

PowerShell에서 저장소 루트를 기준으로 실행하는 예시입니다.

```powershell
.\src\build.cmd
$proc = Start-Process -FilePath '.\out\PSO-XBOX-KR-v0.93.exe' -ArgumentList '--patch "D:\PSO\Japan.iso" "D:\PSO\PSO_KR-v0.93.iso"' -WindowStyle Hidden -Wait -PassThru
$proc.ExitCode
```

입력은 일본판 원본 ISO와 결과 ISO의 경로 두 개입니다. 예전 업데이트 파일을 인수로 넘기지 마세요. 출력 ISO와 같은 폴더에 파일명 끝에 `-Live.zip`이 붙은 호환용 ZIP이 생성됩니다. 두 경로 중 하나라도 이미 존재하면 덮어쓰지 않습니다. 종료 코드 0은 성공, 1은 처리 오류, 2는 인수 오류입니다.

## 검증

[해시 목록](../docs/hashes.txt)에서 원본과 결과를 확인할 수 있습니다. 빌드 환경과 컴파일 시각에 따라 EXE의 해시는 달라질 수 있습니다. 패처는 원본의 파일별 SHA-256과 결과 ISO의 SHA-256을 검사하고, ZIP을 다시 열어 ISO에 기록한 `pso_kr.xbe`와 일치하는지 대조합니다.
