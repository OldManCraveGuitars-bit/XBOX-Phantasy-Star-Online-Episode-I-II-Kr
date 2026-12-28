# 판타시스타 온라인 에피소드 I & II 한글패치 v0.93

**Xbox 일본판** · Windows 64비트용 패처 · 에피소드 I & II

**[패처와 한국어 설명서 받기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.93/PSO-XBOX-KR-v0.93.zip)**　[EXE만 받기](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.93/PSO-XBOX-KR-v0.93.exe)　[SHA-256](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.93/SHA256SUMS.txt)　[변경 기록](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases)

> [!IMPORTANT]
> Xbox 시스템 언어를 **일본어(日本語 / Japanese)**로 설정하세요. 게임 안에서 언어를 선택할 때도 일본어를 고르세요.

**기존 캐릭터로 플레이하셨다면** 게임 안에서 저장하고 완전히 종료한 뒤 새 ISO로 시작하세요. 노바의 hakuX에서는 기존 Live 업데이트를 그대로 둔 채 디스크의 한글판이 실행됩니다. 세이브와 다운로드 퀘스트를 지울 필요가 없습니다.

| 한글 타이틀 | VR 탑 알파 · 노바에서 확인한 대화 |
| :---: | :---: |
| ![한글 타이틀](docs/screenshots/title.png) | ![제어탑에 대해 알려 주는 NPC](docs/screenshots/vr-alpha.png) |

## 빠른 설치

1. PC에서 [PSO-XBOX-KR-v0.93.zip](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/releases/download/v0.93/PSO-XBOX-KR-v0.93.zip)을 풀고 `PSO-XBOX-KR-v0.93.exe`를 실행합니다. 출력 드라이브에 2GB 이상 여유 공간을 확보하세요.
2. **파일 선택**을 눌러 본인이 보유한 일본판 원본 ISO를 지정합니다. 이전 한글판을 사용 중이라도 패처 입력은 일본판 원본입니다.
3. 저장 위치를 확인하고 **한글판 만들기**를 누릅니다. 패처가 결과를 검증할 때까지 기다리세요. 기존 파일은 덮어쓰지 않습니다.
4. **`PSO_KR-v0.93.iso`만** 게임 폴더로 복사합니다. 게임 목록에서 새 파일을 선택해 처음부터 부팅한 뒤, 게임 안에서 기존 캐릭터를 불러오세요. 이전 버전의 이어하기 상태를 복원하면 예전 코드가 그대로 실행될 수 있습니다.

<details>
<summary>패처 화면과 지원 원본 확인</summary>

![한글판 만들기](docs/screenshots/patcher.png)

지원 원본은 `Phantasy Star Online Episode I & II (Japan) (En,Ja,Fr,De,Es)`입니다. [원본과 결과 해시](docs/hashes.txt)에서 확인할 수 있습니다. 업데이트 파일 선택이나 별도 다운로드는 필요 없습니다.

</details>

## v0.93에서 달라진 점

- **ISO 우선 실행**　기존 업데이트가 있어도 새 ISO의 게임 실행 파일을 읽도록 시작 방식을 바꿨습니다. 타이틀 ID `4D53004A`와 게임 본체의 업데이트 버전 `0x101`을 유지했습니다.
- **다운로드 퀘스트**　기존 방식으로 폴더를 찾지 못할 때 다른 방식으로 한 번 더 찾습니다. 매그 육성용 퀘스트(930)의 상점, 선택지, 가격, 구입 수량과 의뢰서를 번역했습니다.
- **온라인 퀘스트**　VR 탑 알파·베타와 황혼의 성역 1.5+에서 확보한 대화, 훈련 안내, 보상, 선택지와 의뢰서를 반영했습니다.
- **번역 검수**　추가 번역표에 560개 항목을 넣고 기존 315개 항목의 오역, 금액, 용어와 표현을 다듬었습니다.

## 설치 후 문제가 생겼다면

| 증상 | 확인할 내용 |
| --- | --- |
| 시작부터 일본어가 나옵니다 | 시스템과 게임 언어를 일본어로 설정하고 v0.93 ISO의 파일명을 확인하세요. 이전 실행 상태를 닫고 새로 부팅하세요. |
| 예전 카메라나 번역이 그대로입니다 | 게임을 종료한 뒤 실행한 ISO가 맞는지 확인하세요. hakuX에서 이전 실행 파일이 계속 로드될 때만 아래 호환용 ZIP을 사용하세요. |
| 업데이트 요구가 반복됩니다 | 게임을 종료한 뒤 새 ISO를 직접 선택하세요. 패처의 ZIP은 온라인 서비스에서 요구하는 공식 업데이트를 설치하는 용도가 아닙니다. |
| 930번이 목록에 없습니다 | 보유 중인 다운로드 퀘스트는 오프라인 길드에서 확인하세요. 패치에 DLC 데이터는 들어 있지 않습니다. |
| 일부 의뢰만 원문입니다 | 서버가 보낸 문구와 번역표의 내용이 다를 수 있습니다. 퀘스트 이름과 해당 화면을 알려 주세요. |

<details>
<summary><strong>hakuX 호환용 -Live.zip은 언제, 어디에 적용하나요?</strong></summary>

패처가 ISO 옆에 만든 `PSO_KR-v0.93-Live.zip`은 이전 실행 파일을 계속 읽는 환경에서만 쓰세요. ISO 이름을 바꾸면 ZIP에도 같은 이름 뒤에 `-Live`가 붙습니다. GitHub에서 받은 `PSO-XBOX-KR-v0.93.zip`은 PC에서 푸는 패처 묶음입니다.

1. 게임을 저장하고 완전히 종료하세요. 기존 업데이트와 세이브를 먼저 백업하세요.
2. hakuX 게임 목록의 톱니바퀴에서 **Settings → Console → Xbox hard disk → Game saves → + Import saves**를 누릅니다. 전체 백업 복원은 선택하지 마세요.
3. PC에서 만든 **`PSO_KR-v0.93-Live.zip`**을 그대로 선택합니다. 압축은 풀지 마세요.
4. **Import saves?** 창에서 판스온(`4D53004A`) 파일 **1개**를 확인하고 **Import**를 누릅니다. 다른 파일이 표시되면 취소하세요.
5. 새 ISO를 실행하고 게임 내 캐릭터를 불러옵니다.

이 작업은 `TDATA/4d53004a/$u/default.xbe`를 교체합니다. ZIP에는 해당 실행 파일과 `hakuX.properties`만 들어 있습니다. 계정, 캐릭터, 퀘스트는 포함되지 않습니다.

</details>

<details>
<summary><strong>Xbox 실기나 하드디스크에서 실행할 수 있나요?</strong></summary>

실기에서는 아직 검증하지 못했습니다. 수정한 게임을 실행할 수 있는 환경이 필요합니다. ISO로 실행할 때는 디스크 시작용 `default.xbe`가 같은 디스크의 `pso_kr.xbe`를 엽니다. 파일을 풀어 하드디스크 폴더에서 실행하는 경우에는 게임 본체인 `pso_kr.xbe`를 직접 선택하세요. hakuX의 가져오기 메뉴는 에뮬레이터용입니다.

</details>

## 오른쪽 아날로그 카메라

| 조작 | 동작 |
| --- | --- |
| 왼쪽 스틱 | 캐릭터가 이동하고 기존 자동 카메라가 따라옵니다. |
| 오른쪽 스틱 좌우 | 카메라가 캐릭터 주위를 회전합니다. 많이 기울일수록 빨리 돕니다. |
| 오른쪽 스틱 상하 | 위아래를 살펴봅니다. 놓으면 원래 높이로 돌아옵니다. |
| LT | 시점을 캐릭터 뒤로 맞춥니다. 트리거를 서로 바꿨다면 RT를 사용하세요. |

이동 중 오른쪽 스틱을 놓으면 다음 프레임부터 원래 자동 추적을 따릅니다. 중심에서 약 20%까지는 작은 쏠림을 무시합니다. 일반 단일 화면용입니다. 메뉴와 채팅 창, 분할 화면, 특수 시점에서는 기존 조작을 유지합니다. 마을에서 메뉴를 닫고 트리거를 놓은 채 오른쪽 스틱을 좌우로 기울여 동작을 확인하세요.

## 한글화 범위

| 구분 | 한글화 내용 |
| --- | --- |
| 본편 | 타이틀, 메뉴, 아이템, 안내문, NPC 대사, 선택지 및 퀘스트 대본 54개 |
| 화면 구성 | 반각 띄어쓰기, 안내창 여백, 게임 모드와 옵션 도움말 줄바꿈, 상태창 문자와 숫자 가독성 조정 |
| 영상 | 오프닝, 노래 및 엔딩에 재생 중 한글 자막 표시. 엔딩 자막은 화면 하단에 배치하고 영상과 음원은 재인코딩하지 않음 |
| 온라인 및 DLC | 퀘스트 제목과 카테고리, 오른쪽 요약 269개 항목. 표기 차이 857종과 총독부 의뢰 1-1부터 8-3까지 33개 지원 |
| 대화와 의뢰서 | 추가 대사·선택지·상세 설명 17,409개 항목. 본편과 같은 문장은 본편 번역 우선 |
| 채팅 | 일반 채팅의 일본어 소프트 키보드에서 **L/R**로 한글 탭을 선택한 뒤 자음과 모음을 조합해 입력 |

한글 채팅을 읽으려면 상대방도 같은 한글 글꼴을 사용하는 패치가 필요합니다. 이름과 비밀번호 칸은 원래 입력 제한을 따릅니다.

일부 서버 전용 의뢰 설명은 지역과 목표를 중심으로 요약했습니다. 일부 대사는 기계 번역 초안과 다른 판본을 참고했습니다. 서버 전용 퀘스트의 모든 분기를 확인하지 못했으며, 미등록 문구나 서버에서 변경한 대사에는 영어·일본어가 남을 수 있습니다.

[검증 범위와 제한](docs/verification.md) · [파일별 해시](docs/hashes.txt) · [빌드 방법](src/README.md)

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

게임 원본과 완성된 ISO, 업데이트 실행 파일, DLC, 세이브, 계정은 배포하지 않습니다.

**오류를 제보하려면 무엇이 필요한가요?**
[이슈 등록](https://github.com/OldManCraveGuitars-bit/XBOX-Phantasy-Star-Online-Episode-I-II-Kr/issues)에 사용 환경, 패치 버전과 실행 방식, 퀘스트명과 재현 순서를 적어 주세요. 캡처에서 계정과 사용자 이름을 가려 주세요. ISO, 실행 파일, 전체 백업과 세이브는 첨부하지 마세요.

---

비공식 팬 한글패치입니다. 원작 게임과 화면의 권리는 각 권리자에게 있습니다. 한글 글꼴은 [Neo둥근모](licenses/NeoDunggeunmo-OFL.txt)를 사용했습니다. [패처 소스 및 빌드 방법](src/README.md)
