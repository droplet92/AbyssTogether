![][image1]

[![Badge](https://img.shields.io/badge/Language-Korean%20(KR)-red)](https://github.com/droplet92/AbyssTogether/blob/master/README.md)
[![Badge](https://img.shields.io/badge/Language-Japanese%20(JP)-yellow)](https://github.com/droplet92/AbyssTogether/blob/master/README.jp.md)

----
Abyss Together is a card-based roguelike RPG game. The player takes on the role of the leader of a party of four heroes who have fallen into a vertical cave. The leader guides the party through battles against monsters blocking their path in order to return to the surface. Across 17 stages, players must collect items and potions to defeat increasingly powerful monsters.

The core of the game design is centered on not losing party members. This concept started by subverting typical deck-building roguelikes. If a party member dies, the cards that member would have provided are no longer available, and the deck can quickly become depleted as if falling off a cliff.

Developed using the Unity Engine and C#, generative AI was used to create some of the images. Coding focused mainly on implementing features, with a particular emphasis on producing animations using DOTween. This is a one-person development project where planning, design, and development were all carried out by a single individual, with a development time of 2 weeks up to v1.0.


## Code Layout

One entry point per scene connects three columns: screens, rules and progress. The columns never reference each other, and references only point to lower layers.

| Assembly | Role |
|---|---|
| `AbyssTogether.Keys` | Enum keys such as effects, targets and party members. No Unity dependency. |
| `AbyssTogether.Rules` | Battle and camp rules (`BattleSession`, `CampSession`), tested without Unity. |
| `AbyssTogether.Definitions` | Content definitions such as cards, monsters and equipment (`~Data`). |
| `AbyssTogether.Progress` | Saving, services that live for the whole game (`~Service`), content tables (`~Table`). |
| `AbyssTogether.View` | Screens (`~Screen`) and their parts (`~View`, `~Widget`). |
| `Assembly-CSharp` | Scene entry points (`~Scene` in `Scripts/Scenes`) that connect the three columns. |

`Assets/Editor` holds the build-time checks (`~Validator`) and the font atlas tool, and `Assets/Tests` holds the rule tests. A good first read is `Rules/BattleSession.cs` (the rules of one battle, which report what happened as events), then `Scenes/BattleScene.cs` (which plays those events on screen). `Awake` and `Start` are entry points the engine calls, so each body calls one function named for what it does.

© 2025 Hansu Lee. All rights reserved.

[image1]: Assets/Resources/Images/title.png