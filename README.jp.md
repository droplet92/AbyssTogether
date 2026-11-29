![][image1]

[![Badge](https://img.shields.io/badge/Language-Korean%20(KR)-red)](https://github.com/droplet92/AbyssTogether/blob/master/README.md)
[![Badge](https://img.shields.io/badge/Language-English%20(US)-green)](https://github.com/droplet92/AbyssTogether/blob/master/README.en.md)

----
Abyss Together はカードベースのローグライクRPGゲームです。プレイヤーは垂直な洞窟に落ちた4人の勇者パーティを率いるリーダーとなり、道を阻むモンスターを倒しながら地上へ帰還を目指します。17のステージを通じて、アイテムとポーションを収集し、次第に強くなるモンスターを全て討伐しなければなりません。

ゲームデザインの核心はパーティメンバーを失わないことにあります。これは典型的なデッキビルディングローグライクを覆す発想から始まりました。パーティメンバーが死亡すると、そのメンバーが使うはずだったカードが使用できなくなり、まるで崖から落ちるかのように手札が瞬時に不足してしまいます。

Unity Engine と C# を使用して開発され、一部の画像制作には生成型AIが使用されました。コードの作成は主に機能実装に焦点を当てており、特に DOTween を用いたアニメーション制作に力を入れました。企画、デザイン、開発を一人で行った1人開発プロジェクトで、v1.0までの開発期間は2週間です。


## コード構成

シーンごとに一つあるエントリーポイントが、画面・ルール・進行の三つの列をつなぎます。列同士は互いを参照せず、参照は下の層へだけ向かいます。

| アセンブリ | 役割 |
|---|---|
| `AbyssTogether.Keys` | 効果・対象・仲間などの列挙キー。Unity に依存しません。 |
| `AbyssTogether.Rules` | 戦闘とキャンプのルール(`BattleSession`、`CampSession`)。Unity なしでテストします。 |
| `AbyssTogether.Definitions` | カード・モンスター・装備などのコンテンツ定義(`~Data`)。 |
| `AbyssTogether.Progress` | セーブ、ゲーム全体で一つずつ存在するサービス(`~Service`)、コンテンツの表(`~Table`)。 |
| `AbyssTogether.View` | 画面(`~Screen`)とその部品(`~View`、`~Widget`)。 |
| `Assembly-CSharp` | シーンのエントリーポイント(`Scripts/Scenes` の `~Scene`)。三つの列をつなぎます。 |

`Assets/Editor` にはビルド時に動く検査(`~Validator`)とフォントアトラスのツールが、`Assets/Tests` にはルールのテストがあります。最初に読むなら、`Rules/BattleSession.cs`(戦闘一回分のルール。起きたことをイベントとして返します)から `Scenes/BattleScene.cs`(そのイベントを画面で再生します)の順がおすすめです。`Awake` と `Start` はエンジンが呼ぶエントリーポイントなので、本文は処理内容を名前に持つ関数を一つだけ呼びます。

© 2025 Hansu Lee. All rights reserved.

[image1]: Assets/Resources/Images/title.png