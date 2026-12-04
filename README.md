# The Hunter

팀크리 여름합숙 프로젝트. 대검을 든 사냥꾼이 되어 제한 시간 안에 용 보스를 쓰러뜨리는 3인칭 액션 게임입니다.

- 시연 영상: https://youtu.be/b0AjpTIuGJo
- 기획서: [29thP 송성현 여름합숙 기획서.pdf](https://github.com/user-attachments/files/20990944/29thP.pdf)
- 호서게임전시관 : https://hoseogamegal.netlify.app/artwork/65

> **완성본은 [`recent-main-25.08.19`](../../tree/recent-main-25.08.19) 브랜치에 있습니다** (마지막 커밋 2025-08-25).
> `main` 은 2025년 7월 초의 초기 상태라 아래의 보스전과 UI 가 들어 있지 않습니다.

## 게임 규칙

- **5분** 안에 보스를 쓰러뜨리면 클리어, 시간이 다 되거나 체력이 0이 되면 게임 오버입니다.
- 달리기와 구르기는 스태미나를 씁니다. 바닥나면 4초 동안 걷기만 하게 되고 공격할 수 없습니다.
- 구르는 동안은 무적입니다.
- 물약은 3개이고, 한 번에 체력을 30 회복합니다.
- 공격은 15% 확률로 치명타가 됩니다.
- 보스는 돌진, 물기, 꼬리 휘두르기, 공중에서 내려찍기를 섞어 씁니다.

## 조작

| 동작 | 입력 |
|---|---|
| 이동 | `W` `A` `S` `D` |
| 시점 | 마우스 |
| 달리기 | `Shift` |
| 구르기 | `Space` |
| 공격 | 마우스 좌클릭 |
| 차지 강공격 | 좌클릭 공격 직후 우클릭 |
| 물약 | `E` |
| 다시 시작 | `` ` `` 1초 누르기 |
| 게임 종료 | `Esc` 1초 누르기 |

마우스 감도와 소리는 타이틀의 옵션에서 바꿉니다.

## 실행

1. Unity **6000.0.43f1** (URP)
2. 완성본 브랜치로 바꿉니다: `git checkout recent-main-25.08.19`
3. `Assets/Scenes/SampleScene.unity` 를 열고 Play

## 코드 구성 (완성본 브랜치)

| 폴더 | 내용 |
|---|---|
| `Assets/Script(player)` | 입력, 이동·구르기, 스태미나, 공격 판정, 피격·물약 |
| `Assets/Script(Boss)` | 보스 AI 와 공격 패턴, 보스 체력 |
| `Assets/Script(camera)` | 3인칭 카메라 |
| `Assets/Script(UI)` | 타이틀·옵션, 타이머, 클리어·게임 오버, 배경음 |

## 외부 에셋

모델, 애니메이션, 하늘 등은 외부 에셋(Four Evil Dragons, Kevin Iglesias Human Animations, FREE Low Poly Weapons Pack, Customizable Skybox, VertexModeler 등)을 사용했습니다. 각 에셋의 권리는 원저작자에게 있습니다.
