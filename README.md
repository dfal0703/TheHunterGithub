# The Hunter

대검을 든 사냥꾼이 용 보스를 상대하는 **3인칭 보스 헌팅 액션**입니다.

| 구분 | 팀크리 여름합숙 프로젝트 |
|---|---|
| 기간 | 2025.07 ~ 2025.08 |
| 상태 | 완성 (최종 빌드 2025-08-25) |

## 실행 화면

![용 보스와의 전투](docs/screenshots/battle.jpg)

[시연 영상](https://youtu.be/b0AjpTIuGJo) · [기획서 (PDF)](https://github.com/user-attachments/files/20990944/29thP.pdf)

## 기술 스택

Unity 6 (6000.0.43f1) · URP · C# · Input System · Animator (루트 모션, 애니메이션 이벤트)

## 주요 구현

- **전투**: 대검 공격과 차지 강공격 연계, 히트박스 판정, 치명타, 데미지 표시·타격 이펙트·카메라 흔들림
- **플레이어**: 3인칭 카메라, 달리기, 무적 시간이 있는 구르기, 스태미나와 탈진, 회복 물약
- **보스 AI**: 거리와 각도를 보고 돌진·물기·꼬리 휘두르기·공중 낙하 공격을 고르는 코루틴 기반 패턴
- **게임 흐름**: 타이틀, 옵션(감도·음량 저장), 제한 시간, 클리어·게임 오버, 배경음과 효과음

## 진행 상황

타이틀부터 클리어·게임 오버까지 한 판이 돌아가는 상태로 마무리했습니다.
완성본 코드는 [`recent-main-25.08.19`](../../tree/recent-main-25.08.19) 브랜치에 있고, `main` 은 초기 버전입니다.

<sub>모델·애니메이션·배경에는 외부 에셋(Four Evil Dragons, Kevin Iglesias Human Animations, FREE Low Poly Weapons Pack, Customizable Skybox, VertexModeler 등)을 사용했으며, 권리는 각 원저작자에게 있습니다.</sub>
