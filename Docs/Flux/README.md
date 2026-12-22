# FLUX / Spin League

Unity 6000.6.3f1에서 Assets/Scenes/SampleScene.unity를 연 다음 Play를 누른다. 편집 모드에서 Arena, Blue, Gold를 확인할 수 있다. Showroom은 메뉴 전용이다. Assets/Flux 아래 네 프리팹은 외형 비교용이며 Models 폴더의 OBJ와 Finishes 폴더의 재질을 공유한다. FLUX League의 Library에서 부품 메시와 재질을 교체할 수 있다.

## 조작

- 부품은 메인 메뉴에서 변경한다. 부품 이름 위에 마우스를 올려 수치를 비교하고 클릭하면 교체한다. 팽이 위에서 좌우로 드래그하여 각도를 바꾼다.
- 발사 방향과 기울기, 강도를 정한 뒤 Space를 누른다. WASD는 화면 기준 이동이며 회전력을 소모한다. Space는 이동 방향 돌진이며 방향 입력을 생략하면 진행 방향으로 돌진한다.
- 청록색 표시는 호스트, 주황색 표시는 게스트 또는 AI다. YOU가 자신이다. 외곽 레일은 접선 방향으로 가속한다.
- Spin 1점, Over 2점, Burst 2점, 주황 출구 Xtreme 3점. 동시 종료는 무승부. 기본 5점 선취. Space로 다음 라운드나 재경기를 요청하고 Esc로 메뉴에 돌아간다.
- Assets/Flux/Resources/League.asset에서 수치와 경기 설정을 변경한다. 현 버전은 배열 순서와 크기 4/3/3을 유지해야 하며 양쪽에서 같은 데이터를 사용한다.

## 직접 연결

같은 네트워크에 있는 두 PC에서 각각 실행한다. 방을 만들 때 접속 가능한 호스트 IPv4를 입력하거나 자동 감지를 사용한다. 호스트는 방 코드를 복사해 상대에게 전달하고 상대는 코드로 참가한다. 각자 준비를 누른다. 라운드와 재경기에도 두 사람의 동의가 필요하다.

코드는 IPv4와 TCP 포트의 Base64 표현이며 인증 기능이 없다. 신뢰하는 상대와 사설망 또는 VPN에서 사용한다. 전용 중계 서버나 자동 NAT 통과, 암호화 및 재접속은 지원하지 않는다. 네트워크가 끊기면 경기를 종료한다.

## 플레이 모드 검사

진행 중인 경기가 없는 메인 메뉴에서 프로젝트 루트 기준으로 한 번에 하나씩 실행한다. 각 검사 후 Play를 종료하고 다시 시작한다. 검사 스크립트는 현재 게임 상태를 변경한다.

    unity cmd script eval --file Docs/Flux/Parts.cs
    unity cmd script eval --file Docs/Flux/Finishes.cs
    unity cmd script eval --file Docs/Flux/AI.cs
    unity cmd script eval --file Docs/Flux/Loopback.cs

Parts는 36개 조합의 메시를 검사한다. Finishes는 4점에서 종료 조건을 강제로 설정해 5, 6, 7, 6점으로 끝나는지 확인한다. AI는 난이도별 약 4초의 관찰값을 남긴다. Loopback은 단일 에디터에서 TCP 게스트를 모의하고 카운트다운을 단축해 회전 정지와 재경기 및 연결 종료를 확인한다. 별도 PC의 게스트 렌더링이나 인터넷 지연은 검사하지 않는다.
