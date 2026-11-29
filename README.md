![][image1]

[![Badge](https://img.shields.io/badge/Language-English%20(US)-green)](https://github.com/droplet92/AbyssTogether/blob/master/README.en.md)
[![Badge](https://img.shields.io/badge/Language-Japanese%20(JP)-yellow)](https://github.com/droplet92/AbyssTogether/blob/master/README.jp.md)

----
Abyss Together는 카드 기반 로그라이크 RPG 게임입니다. 플레이어는 수직 동굴로 떨어진 4명의 용사 파티를 이끌어 앞길을 가로막는 몬스터들을 해치우면서 지상으로 귀환하고자 하는 리더가 됩니다. 17개로 이루어진 스테이지에서 아이템과 포션을 수집하여 점점 강해지는 몬스터들을 모두 처치해야 합니다.

게임 디자인의 핵심은 파티 멤버를 잃어버리지 않는 데 있습니다. 이는 덱빌딩 로그라이크를 뒤집어 보는 것에서 시작했습니다. 파티 멤버가 사망하면 해당 파티 멤버가 발동하는 카드들을 사용할 수 없으며, 마치 절벽에서 떨어지는 것만큼 순식간에 패가 부족해지게 됩니다.

Unity Engine과 C#을 이용해 개발했으며, 이미지 일부를 제작할 때 생성형 AI를 사용했습니다. 코드 작성은 대개 기능 구현에 초점을 맞추고 있으며, 특히 DOTween을 이용한 애니메이션 제작에 중점을 두었습니다. 기획, 디자인, 개발을 단독으로 진행한 1인 개발 프로젝트이고 v1.0까지 소요 기간은 2주입니다.


## 코드 구성

씬마다 하나씩 있는 시작점이 화면, 규칙, 진행 세 갈래를 잇고, 세 갈래는 서로를 참조하지 않습니다. 참조는 아래 층으로만 갑니다.

| 어셈블리 | 하는 일 |
|---|---|
| `AbyssTogether.Keys` | 효과, 대상, 동료 같은 열거형 키. Unity를 쓰지 않습니다. |
| `AbyssTogether.Rules` | 전투와 캠프 규칙(`BattleSession`, `CampSession`). Unity 없이 테스트합니다. |
| `AbyssTogether.Definitions` | 카드, 몬스터, 장비 같은 콘텐츠 정의(`~Data`). |
| `AbyssTogether.Progress` | 저장, 게임 내내 하나씩 있는 서비스(`~Service`), 콘텐츠 표(`~Table`). |
| `AbyssTogether.View` | 화면(`~Screen`)과 그 부품(`~View`, `~Widget`). |
| `Assembly-CSharp` | 씬 시작점(`Scripts/Scenes`의 `~Scene`). 세 갈래를 잇습니다. |

`Assets/Editor`에는 빌드할 때 도는 검사기(`~Validator`)와 폰트 아틀라스 도구가, `Assets/Tests`에는 규칙 테스트가 있습니다. 처음 읽는다면 `Rules/BattleSession.cs`(전투 한 판의 규칙, 일어난 일을 이벤트로 돌려줌)에서 `Scenes/BattleScene.cs`(그 이벤트를 화면에 재생) 순서가 좋습니다. `Awake`와 `Start`는 엔진이 부르는 진입점이라 본문은 하는 일의 이름을 가진 함수 하나만 부릅니다.

© 2025 Hansu Lee. All rights reserved.

[image1]: Assets/Resources/Images/title.png