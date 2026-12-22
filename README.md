![판타시스타 온라인 에피소드 I & II 한글 타이틀](docs/screenshots/title.png)

# 판타시스타 온라인 에피소드 I & II 한글패치 v0.85

**Phantasy Star Online Episode I & II** · Xbox 일본판 · Windows 64비트용 비공식 패처

> [!IMPORTANT]
> **Xbox 본체 또는 에뮬레이터의 시스템 언어를 반드시 일본어(日本語 / Japanese)로 설정하세요.**  
> 게임 안에서 언어를 선택할 수 있다면 여기서도 일본어를 고르세요. 한글패치는 일본어 데이터에 적용됩니다. 설정을 바꾼 뒤 게임을 완전히 종료하고 새 ISO로 시작하세요.

**[한글패치 v0.85 다운로드 (ZIP)](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.85/PSO-XBOX-KR-v0.85.zip)**　·　[EXE만 받기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.85/PSO-XBOX-KR-v0.85.exe)　·　[릴리스 전체 보기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/tag/v0.85)

원본 게임, Live 업데이트, DLC, 계정과 세이브는 배포본에 포함하지 않습니다. 패처는 PC에서 파일을 처리하며 원본을 그대로 둡니다.

## 내 경우에는 어떤 파일이 필요한가요?

| 현재 상태 | 패처의 ‘기존 Live 업데이트’ 칸 | 생성되는 파일 |
| --- | --- | --- |
| 이 게임의 Live 업데이트를 설치한 적이 없음 | 비워 두기 | 한글판 ISO 하나 |
| 이전 한글 업데이트 v017~v025 사용 중 | 해당 버전의 업데이트 ZIP 선택 | 한글판 ISO와 hakuX용 업데이트 ZIP |
| 호환되는 0x101 업데이트가 설치되어 있음 | 본인의 hakuX 전체 백업 ZIP 또는 해당 업데이트 XBE 선택 | 한글판 ISO와 hakuX용 업데이트 ZIP |

기준은 **PSO 게임 업데이트 설치 여부**입니다. 온라인 계정만 만들었거나 대시보드만 업데이트했다면 그 자체로 게임 업데이트 파일이 필요한 것은 아닙니다. 패처는 지원하는 업데이트의 크기와 SHA-256을 검사합니다. 0x101 버전 중 기존 v016 환경에서 확보한 판본으로 검증했습니다.

## 설치 방법

1. [배포 ZIP](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.85/PSO-XBOX-KR-v0.85.zip)을 새 폴더에 풀고 `PSO-XBOX-KR-v0.85.exe`를 실행하세요. 저장할 드라이브에 2GB 이상 여유 공간이 필요합니다.
2. **일본판 원본 ISO**에서 본인이 보유한 `Phantasy Star Online Episode I & II (Japan) (En,Ja,Fr,De,Es)` 디스크 이미지를 선택하세요. 이전 한글판은 원본으로 쓸 수 없습니다.
3. **기존 Live 업데이트**는 위 표에 따라 선택하세요. 처음 설치하는 경우 대부분 비워 두면 됩니다.
4. **새 한글판 ISO**의 저장 위치를 확인하고 **한글판 만들기**를 누르세요. 기본 파일명은 `PSO_KR-v0.85.iso`입니다. 같은 이름의 결과가 있으면 새 이름을 지정하세요.
5. 완료 메시지를 확인하세요. 업데이트 ZIP도 생성됐다면 아래 절차를 먼저 진행하세요.
6. **Xbox 언어를 일본어로 설정**하고 새 ISO를 실행하세요. 기존 캐릭터는 게임 내 저장 데이터로 불러오세요. 이전 버전의 실행 상태를 바로 복원하면 변경 사항이 반영되지 않을 수 있습니다.

![실제 Windows 패처 화면](docs/screenshots/patcher.png)

### hakuX에서 업데이트를 이미 사용 중이라면

> [!WARNING]
> GitHub에서 받은 **`PSO-XBOX-KR-v0.85.zip`은 PC용 패처 묶음**입니다. hakuX에 가져올 파일은 패처가 ISO 옆에 만든 **`PSO_KR-v0.85.zip`**입니다. 저장할 때 ISO 이름을 바꿨다면 ZIP도 같은 이름으로 생성됩니다.

1. 게임에서 정상적으로 저장하고 접속을 종료한 뒤 게임을 완전히 닫으세요. 기존 ISO와 업데이트 ZIP, 세이브를 백업하세요.
2. 기존 업데이트 ZIP이 없다면 hakuX 통합판에서 **Settings → Console → Xbox hard disk → Back up everything**으로 만든 전체 백업을 패처의 두 번째 칸에 지정할 수 있습니다. 계정과 세이브가 들어 있는 전체 백업은 본인 PC에서만 사용하세요.
3. 패처로 만든 ISO와 업데이트 ZIP을 기기에 복사하세요. hakuX 통합판의 **Settings → Console → Xbox hard disk → Game saves → Import saves**에서 새 업데이트 ZIP을 선택하세요. 대상이 판스온 게임 업데이트 한 건인지 확인하세요.
4. 새 ISO를 실행하세요. 이 ZIP은 **버전을 바꿀 때 한 번** 적용하면 됩니다. 매번 실행할 때 가져올 필요는 없습니다. 이후 서버가 업데이트를 새로 설치하면 적용 상태가 바뀔 수 있습니다.

패처가 만드는 업데이트 ZIP에는 `hakuX.properties`와 `TDATA/4d53004a/$u/default.xbe` 두 항목만 있습니다. 기존 다운로드 퀘스트와 캐릭터는 그대로 두세요. 이전 버전으로 돌아갈 때는 보관해 둔 ISO와 그 버전의 업데이트를 함께 사용하세요.

## 한글화 범위

| 구분 | v0.85에 반영한 내용 |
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

아래 원본은 전체 디스크 이미지입니다. 패처는 게임 파일을 읽어 XISO 형식으로 다시 구성하므로 패치 후 용량이 작아집니다. 같은 일본판을 다른 방식으로 추출한 XISO는 전체 해시가 다를 수 있습니다. 패처는 내부 파일 2,243개의 크기와 SHA-256을 확인하고 결과 ISO까지 검사합니다.

| 파일 | 크기 (바이트) | SHA-256 |
| --- | ---: | --- |
| 패치 전 · 일본판 원본 | 7,825,162,240 | `df05c4bfac7ee28d65a494ee5f480a3d06e4cd1035d781eb8627c0645d9fa5b6` |
| 패치 후 · 일반판 | 1,918,631,936 | `0320a3ecb7872f3f68a93ab883728a02cd8d86ea7f65c6b551a4f40f79be48cf` |
| 패치 후 · Live 업데이트판 | 1,918,697,472 | `29fa56125332aa70a41b875c173c52e44a84f9cdabd17888afe679dd911dbe19` |

| 파일 | MD5 | CRC32 |
| --- | --- | --- |
| 패치 전 · 일본판 원본 | `4cf94372274e1e7c4f5213e7146a92ef` | `39729A63` |
| 패치 후 · 일반판 | `01bc6901e5bf427e4c17cd5735e5e991` | `6116DA44` |
| 패치 후 · Live 업데이트판 | `eb0571fd07c9f4d4d4b053179684b3cc` | `8C378946` |

- 패처 EXE의 SHA-256은 `24c7d6407513a98e5b76e920a2d0d0a5595372f07ce5e97ce8b21ff305e5ff76`입니다.
- 업데이트판으로 만든 ZIP 안의 `default.xbe`는 SHA-256이 `92dee05604f174d6e01966ab85f7728bb2ad9ed913cf80d0e455839728f4d1dc`입니다. ZIP 압축 방식에 따라 컨테이너의 해시는 달라질 수 있습니다.
- [배포 ZIP과 EXE의 SHA-256 확인](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.85/SHA256SUMS.txt) · [ISO 해시 모음](docs/hashes.txt)

Windows PowerShell에서 확인할 파일 이름에 맞춰 다음 명령을 사용하세요.

```powershell
Get-FileHash -LiteralPath '.\PSO_KR-v0.85.iso' -Algorithm SHA256
```

## 자주 묻는 질문

**타이틀은 한글인데 대사가 영어로 나옵니다.**  
Xbox 본체 또는 에뮬레이터의 시스템 언어와 게임의 언어 설정을 모두 일본어로 확인하세요. 게임을 완전히 종료한 뒤 새 ISO로 시작하세요. 서버가 보낸 미등록 문장은 그대로 표시될 수 있습니다.

**이미 패치한 ISO에 덧씌울 수 있나요?**  
일본판 원본 ISO로 새로 만드세요. 기존 한글 업데이트 ZIP은 두 번째 칸에만 사용할 수 있습니다.

**업데이트 파일을 인식하지 못합니다.**  
PC용 배포 ZIP을 선택하지 않았는지 확인하세요. hakuX의 전체 백업이나 지원하는 이전 업데이트 ZIP을 사용하세요. 호환되지 않는 업데이트는 적용이 중단됩니다. 설치된 업데이트나 세이브를 임의로 지우지 마세요.

**오류를 제보하려면 무엇이 필요한가요?**  
[이슈 등록](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/issues)에 사용 환경, 일반판 또는 업데이트판 여부, 퀘스트명과 재현 순서를 적어 주세요. 캡처에서 계정과 사용자 이름을 가려 주세요. ISO, 실행 파일, 전체 백업과 세이브는 첨부하지 마세요.

---

비공식 팬 한글패치입니다. 원작 게임과 화면의 권리는 각 권리자에게 있습니다. 한글 글꼴은 [Neo둥근모](licenses/NeoDunggeunmo-OFL.txt)를 사용했습니다. [패처 소스 및 빌드 방법](src/README.md)
