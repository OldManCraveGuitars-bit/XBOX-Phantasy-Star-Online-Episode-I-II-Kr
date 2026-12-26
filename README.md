![판타시스타 온라인 에피소드 I & II 한글 타이틀](docs/screenshots/title.png)

# 판타시스타 온라인 에피소드 I & II 한글패치 v0.9.1

**Phantasy Star Online Episode I & II** · Xbox 일본판 · Windows 64비트용 비공식 패처

**일본판 원본 ISO 하나만 선택하면 한글판 ISO와 hakuX용 업데이트 ZIP이 함께 생성됩니다.** 기존 업데이트 ZIP이나 XBE, 하드디스크 백업은 입력에 필요하지 않습니다.

**[Windows 패처와 한국어 설명서 받기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.9.1/PSO-XBOX-KR-v0.9.1.zip)** · [EXE만 받기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.9.1/PSO-XBOX-KR-v0.9.1.exe) · [해시 확인](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.9.1/SHA256SUMS.txt)

> [!IMPORTANT]
> Xbox 본체 또는 에뮬레이터의 시스템 언어를 **일본어(日本語 / Japanese)**로 설정하세요. 게임 안에서 언어를 선택할 수 있다면 일본어를 고르세요. 한글패치는 일본어 데이터에 적용됩니다.

## PC에서 한글판 만들기

1. Windows 64비트 PC에서 **`PSO-XBOX-KR-v0.9.1.zip`**을 새 폴더에 풀고 `PSO-XBOX-KR-v0.9.1.exe`를 실행합니다. 저장할 드라이브에 2GB 이상 여유 공간을 확보하세요.
2. **01 일본판 원본 ISO**에서 본인이 보유한 `Phantasy Star Online Episode I & II (Japan) (En,Ja,Fr,De,Es)` 원본을 선택합니다. 이전 한글판 ISO는 원본으로 사용할 수 없습니다.
3. **02 한글판 저장 위치**에서 폴더와 이름을 확인하고 **한글판 만들기**를 누릅니다. 패처가 두 파일을 만들고 검증할 때까지 기다리세요. 같은 이름의 ISO나 ZIP이 있으면 다른 이름을 지정하세요.

| 생성된 파일 | 용도 |
| --- | --- |
| `PSO_KR-v0.9.1.iso` | 게임 목록에서 실행할 한글판입니다. 오른쪽 스틱 카메라가 포함됩니다. |
| `PSO_KR-v0.9.1.zip` | hakuX에 이미 설치된 판스온 Live 업데이트에도 같은 실행 파일을 적용합니다. 압축을 풀지 마세요. |

저장할 때 ISO 이름을 바꾸면 ZIP에도 같은 이름을 사용합니다. 원본 파일은 그대로 보존됩니다.

![Windows 패처 화면](docs/screenshots/patcher.png)

## 노바와 hakuX에서 실행하기

먼저 게임 안에서 저장하고 접속을 종료한 뒤 게임을 완전히 닫으세요. 기존 ISO, 업데이트 ZIP과 세이브를 백업해 두세요.

- **판스온 Live 업데이트가 설치되어 있지 않다면** 새 ISO만 기기에 복사해서 실행하세요. 생성된 ZIP은 나중에 필요할 때 사용할 수 있도록 보관하세요.
- **이미 설치되어 있다면** ISO와 함께 새 ZIP도 기기로 복사하고 아래 순서로 한 번 가져오세요. 기존 한글 업데이트 ZIP을 가져온 적이 있으면 이 경우에 해당합니다.

### hakuX 통합판에서 업데이트 ZIP 가져오기

**Settings → Console → Xbox hard disk → Game saves → + Import saves**

1. 게임을 실행할 hakuX의 게임 목록 오른쪽 위 **톱니바퀴(Settings)**를 누릅니다.
2. **Console** 구역에서 **Xbox hard disk**를 열고 **Game saves**까지 내려가 **+ Import saves**를 누릅니다. **Restore a backup**은 전체 복원용입니다.
3. 패처가 ISO 옆에 만든 **`PSO_KR-v0.9.1.zip`**을 선택합니다. GitHub에서 받은 `PSO-XBOX-KR-v0.9.1.zip`은 PC용입니다.
4. **Import saves?** 창에서 판스온(`4D53004A`) 파일 **1개**를 확인하고 **Import**를 누릅니다. 다른 게임이나 여러 파일이 보이면 취소하세요.
5. 게임 목록에서 새 ISO를 실행하고 게임 안에서 기존 캐릭터를 불러오세요. 예전 실행 상태를 복원하면 이전 코드가 계속 실행될 수 있습니다.

### ISO만 바꿨는데 카메라가 움직이지 않는 경우

hakuX는 디스크와 버전이 같거나 더 높은 게임 업데이트가 설치되어 있으면 하드디스크의 실행 파일을 먼저 실행합니다. 예전 업데이트에서도 한글이 표시되므로 타이틀 화면만으로는 구별하기 어렵습니다. 위 절차로 새 ZIP을 가져온 다음 게임을 새로 시작하세요. 이후 온라인 접속 등으로 다른 업데이트가 설치되면 보관한 ZIP을 다시 적용할 수 있습니다.

이 ZIP에는 `hakuX.properties`와 `TDATA/4d53004a/$u/default.xbe`만 들어 있습니다. 계정, 캐릭터 세이브, 다운로드 퀘스트를 포함하지 않습니다. 이전 버전으로 돌아가려면 백업한 ISO와 해당 버전의 업데이트를 함께 사용하세요.

## 오른쪽 아날로그 카메라

| 조작 | 동작 |
| --- | --- |
| 왼쪽 스틱 | 캐릭터가 이동하고 기존 자동 카메라가 따라옵니다. |
| 오른쪽 스틱 좌우 | 카메라가 캐릭터 주위를 회전합니다. 많이 기울일수록 빨리 돕니다. |
| 오른쪽 스틱 상하 | 위아래를 살펴봅니다. 놓으면 원래 높이로 돌아옵니다. |
| LT | 시점을 캐릭터 뒤로 맞춥니다. 트리거를 서로 바꿨다면 RT를 사용하세요. |

이동 중 오른쪽 스틱을 놓으면 다음 프레임부터 원래 자동 추적을 따릅니다. 중심에서 약 20%까지는 작은 쏠림을 무시합니다. 일반 단일 화면용입니다. 메뉴와 채팅 창, 분할 화면, 특수 시점에서는 기존 조작을 유지합니다. 마을에서 메뉴를 닫고 트리거를 놓은 채 오른쪽 스틱을 좌우로 기울여 동작을 확인하세요.

## v0.9.1 변경 사항

- 기존 Live 업데이트 파일 선택란을 없앴습니다. PC에서 일본판 원본 ISO 하나로 두 파일을 만들 수 있습니다.
- 결과는 v0.9에서 기존 Live 업데이트를 지정했을 때의 ISO와 동일합니다. 이미 v0.9 Live판으로 카메라를 사용하고 있다면 다시 만들 필요가 없습니다.
- 설치된 게임 업데이트를 읽거나 인터넷에서 내려받지 않습니다. 패처에 내장한 변경 데이터를 일본판 원본에 적용해 0x101 기반 한글판을 만듭니다.

## 한글화 범위

| 구분 | 한글화 내용 |
| --- | --- |
| 본편 | 타이틀, 메뉴, 아이템, 안내문, NPC 대사, 선택지 및 퀘스트 대본 54개 |
| 화면 구성 | 반각 띄어쓰기, 안내창 여백, 게임 모드와 옵션 도움말 줄바꿈, 상태창 문자와 숫자 가독성 조정 |
| 영상 | 오프닝, 노래 및 엔딩에 재생 중 한글 자막 표시. 엔딩 자막은 화면 하단에 배치하고 영상과 음원은 재인코딩하지 않음 |
| 온라인 및 DLC | 퀘스트 제목과 카테고리, 오른쪽 요약 269개 항목. 표기 차이 853종과 총독부 의뢰 1-1부터 8-3까지 33개 지원 |
| 대화와 의뢰서 | 추가 대사·선택지·상세 설명 16,849개 항목. 본편과 같은 문장은 본편 번역 우선 |
| 채팅 | 일반 채팅의 일본어 소프트 키보드에서 **L/R**로 한글 탭을 선택한 뒤 자음과 모음을 조합해 입력 |

한글 채팅을 읽으려면 상대방도 같은 한글 글꼴을 사용하는 패치가 필요합니다. 이름과 비밀번호 칸은 원래 입력 제한을 따릅니다.

### 온라인과 다운로드 퀘스트

- 다운로드한 퀘스트는 기존 캐릭터로 오프라인에서 **다운로드 퀘스트**를 선택하세요. 기존 DLC를 다시 받거나 변환할 필요는 없습니다.
- 온라인 퀘스트는 서버가 보내는 문장을 게임에서 대조해 번역합니다. Schthack 전용 문장, 서버에서 수정한 대사, 등록되지 않은 표기는 영어 또는 일본어로 남을 수 있습니다.
- 일부 서버 전용 의뢰 설명은 지역과 목표를 정리한 요약입니다. 번역에 기계 번역 초안과 다른 판본을 참고한 대사가 섞여 있습니다. 매그 육성 퀘스트(930)의 전용 대사는 미지원입니다.
- 온라인 전체 분기와 모든 기기에서의 실행은 확인하지 못했습니다. [검증 범위와 알려진 제한](docs/verification.md)을 참고하세요.

## 게임 화면

타이틀과 시작 안내는 PC의 xemu에서 확인했습니다. 영상 장면은 개발 중에 캡처한 자막 표시 예시입니다. 이미지를 누르면 원래 크기로 볼 수 있습니다.

| 데이터 생성 안내 | Xbox Live 네트워크 안내 |
| :---: | :---: |
| ![데이터 생성](docs/screenshots/save.png) | ![네트워크 안내](docs/screenshots/network.png) |
| **프롤로그** | **오프닝 영상** |
| ![프롤로그](docs/screenshots/prologue.png) | ![오프닝](docs/screenshots/opening.png) |
| **주제가 자막** | **엔딩 하단 자막** |
| ![주제가](docs/screenshots/song.png) | ![엔딩 자막](docs/screenshots/ending-normal.png) |

<details>
<summary>다른 엔딩 장면 보기 · 스포일러 주의</summary>

![다른 엔딩 장면의 하단 자막](docs/screenshots/ending.png)

</details>

## 패치 전후 해시

패처가 원본 파일 2,243개를 확인하고 XISO 형식으로 다시 구성합니다. 완성된 ISO의 SHA-256과 업데이트 ZIP의 실행 파일도 검증합니다.

| 구분 | 크기 (바이트) | SHA-256 |
| --- | ---: | --- |
| 일본판 원본 전체 디스크 이미지 | 7,825,162,240 | `df05c4bfac7ee28d65a494ee5f480a3d06e4cd1035d781eb8627c0645d9fa5b6` |
| 한글판 ISO | 1,918,697,472 | `f719b9c032987266f9f1766f9939b7f3dfdc7e9bd2f31f97a26f77ecc5cbcb76` |

<details>
<summary>패처와 업데이트 실행 파일 SHA-256 확인</summary>

- Windows 패처 EXE  `774df6b01f89e44bf65f147b74a70744210f32ec29f597dbb8d9e928a9ae2898`
- ISO와 hakuX용 ZIP의 `default.xbe`  `772be0cee8b5f33351fc8e69a6c78c565d4917969932439c888281361717df6f`

</details>

[전체 해시 목록](docs/hashes.txt) · [검증 범위와 제한](docs/verification.md) · [릴리스 기록](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases)

게임 원본과 완성된 ISO, 업데이트 실행 파일, DLC, 세이브, 계정은 배포하지 않습니다.

**오류를 제보하려면 무엇이 필요한가요?**  
[이슈 등록](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/issues)에 사용 환경, 일반판 또는 업데이트판 여부, 퀘스트명과 재현 순서를 적어 주세요. 캡처에서 계정과 사용자 이름을 가려 주세요. ISO, 실행 파일, 전체 백업과 세이브는 첨부하지 마세요.

---

비공식 팬 한글패치입니다. 원작 게임과 화면의 권리는 각 권리자에게 있습니다. 한글 글꼴은 [Neo둥근모](licenses/NeoDunggeunmo-OFL.txt)를 사용했습니다. [패처 소스 및 빌드 방법](src/README.md)
