# Windows 패처 빌드

Windows 64비트와 .NET Framework 4.8 환경에서 `src` 폴더의 `build.cmd`를 실행합니다. 빌드한 파일은 저장소 루트의 `out` 폴더에 생성됩니다. 별도 패키지를 내려받지 않습니다.

- `Patcher.cs`는 Windows Forms 사용자 인터페이스와 명령행 진입점입니다.
- `Engine.cs`는 Xbox 디스크의 파일 목록을 읽고 입력과 결과를 검증합니다.
- `patch.gz`는 v0.9 전용 파일별 변경 데이터와 출력 디렉터리 정보입니다. 일반판과 Live판에 적용할 오른쪽 스틱 카메라 변경분을 모두 포함합니다. 컴파일할 때 EXE 리소스로 들어갑니다.

## 명령행

PowerShell에서 저장소 루트를 기준으로 실행하는 예시입니다.

```powershell
.\src\build.cmd
$proc = Start-Process -FilePath '.\out\PSO-XBOX-KR-v0.9.exe' -ArgumentList '--patch "D:\PSO\Japan.iso" "D:\PSO\PSO_KR-v0.9.iso"' -Wait -PassThru
$proc.ExitCode
```

기존 Live 게임 업데이트가 있다면 마지막에 인수로 업데이트 ZIP이나 XBE 경로를 하나 더 전달합니다. ISO와 같은 경로에 확장자가 `.zip`인 파일도 만들어집니다. 종료 코드 0은 성공, 1은 처리 오류, 2는 인수 오류입니다. 패처는 기존 파일을 덮어쓰지 않습니다.

## 검증

원본 파일과 결과의 SHA-256은 [해시 목록](../docs/hashes.txt)에 있습니다. 빌드 환경과 컴파일 시각에 따라 직접 컴파일한 EXE의 해시는 달라질 수 있습니다. 같은 패치 데이터를 사용하면 완성된 ISO는 각 판본의 해시와 일치해야 합니다.

기존 백업을 선택해도 판스온 게임 업데이트 경로에서만 실행 파일을 읽습니다. 원본 이미지와 개인 백업은 저장소에 커밋하지 마세요.
