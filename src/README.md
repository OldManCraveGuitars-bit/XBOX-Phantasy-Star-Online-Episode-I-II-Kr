# Windows 패처 빌드

Windows 64비트와 .NET Framework 4.8 환경에서 저장소 루트의 다음 명령을 실행하세요. 완성된 패처는 `out` 폴더에 저장됩니다.

```powershell
.\src\build.cmd
```

| 파일 | 역할 |
| --- | --- |
| Patcher.cs | Windows Forms 화면과 명령행 진입점 |
| Engine.cs, patch.gz | 일본판 원본의 파일을 검사하고 변경분을 적용해 ISO 생성 |
| Direct.cs, layout.gz | 기존 v0.93, v0.931, v0.932과 Direct 1 변환, ISO와 HDD 폴더 생성 및 검증 |
| NpcMaps.cs, npc.gz | 별도 맵 대본 33개 변경분을 적용하고 32개 GSL의 결과 해시 검사 |
| DataPriority.cs, priority.s, priority.bin | 한글판 본체에 적용할 파일 선택 로직과 변경분 |
| DashboardIcon.cs | 한글 게임 본체에서 타이틀 이미지를 가져와 ISO와 HDD 시작 파일에 추가 |
| start.s | 같은 위치의 pso_kr.xbe를 실행하는 시작 파일의 소스 |
| test_launcher.py | Python과 Unicorn 2로 시작 파일의 경로 처리와 메모리 동작 검사 |

패처 빌드에 필요한 시작 파일은 두 리소스에 들어 있습니다. 패처를 빌드할 때 별도 Xbox 도구를 받을 필요가 없습니다. 시작 파일을 수정할 경우에는 32비트 x86용 GNU as와 ld, nxdk의 Xbox 커널 임포트 라이브러리와 cxbe를 사용하고 두 리소스의 시작 파일과 검증값을 함께 갱신해야 합니다.

## 명령행

```powershell
$exe = '.\out\PSO-XBOX-KR-v0.94.exe'
$proc = Start-Process -FilePath $exe -ArgumentList '--build "D:\PSO\Japan.iso" "D:\PSO\Result"' -WindowStyle Hidden -Wait -PassThru
$proc.ExitCode
```

- `--build 입력경로 새출력폴더`는 창에서 만드는 것과 같은 두 가지 결과를 저장합니다. 입력은 일본판 원본 ISO 또는 v0.93, v0.931, v0.932, Direct 1의 ISO나 게임 폴더입니다. 출력 폴더는 기존 입력 폴더 바깥에 지정하세요.
- `--check 게임폴더`는 v0.94의 HDD용 게임 폴더를 검사합니다. 위 예시의 검사 대상은 `D:\PSO\Result\PSO_KR094`입니다.
- `--patch 일본판원본ISO 새ISO`는 기존 명령행 입력 형식으로 ISO만 만듭니다. 별도 Live ZIP은 생성하지 않습니다.

종료 코드 0은 성공, 1은 처리 오류, 2는 인수 오류입니다. [배포 파일과 결과물의 해시](../docs/hashes.txt)를 확인하세요. 컴파일 시각과 환경에 따라 EXE 해시는 달라질 수 있습니다.

## 대시보드 아이콘 검사

Python과 Unicorn 2가 설치되어 있으면 아래처럼 수정본으로 만든 게임 폴더를 지정하세요. 아이콘 데이터가 본체와 일치하는지 확인하고 원래 부팅 코드와 타이틀 정보가 보존되는지 검사합니다.

```powershell
python .\src\test_launcher.py "D:\PSO\Result\PSO_KR094"
```

## 데이터 선택 검사

Python과 Unicorn 2로 수정된 두 파일 조회 경로를 검사합니다. 실제 게임 폴더의 DVD 파일 이름과 한글패치 변경 목록을 대조합니다.

```powershell
python .\src\test_priority.py "D:\PSO\Result\PSO_KR094"
```

## 업데이트 검사기 빌드

src\diagnostic\build.cmd를 실행하면 out 폴더에 PSO-TDATA-Check.exe가 생성됩니다. 기준값은 diagnostic/refs.txt에 저장됩니다. 첫 열은 게임 내 경로, 다음 두 열은 일본판과 v0.94의 SHA-256입니다.
