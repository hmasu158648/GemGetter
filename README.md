# Gem Getter

<p align="center">
  <img src="GemGetter/Images/titleImage.png" alt="Gem Getter のタイトル画像" width="720">
</p>

**Webカメラに映った自分の両手でカゴを動かし、落ちてくる宝石を集める Unity 製のゲームです。**  
MediaPipe で手の位置を検出し、画面上のカゴに反映しています。

[Windows 版をダウンロード](https://github.com/hmasu158648/GemGetter/releases/tag/v1.0.0) ｜ [仕様書（PDF）](GemGetter/仕様書/GemGetter仕様書.pdf) ｜ [プレゼンテーション資料（PDF）](GemGetter/仕様書/GemGetterプレゼンテーション資料.pdf) ｜ [ソースコード](GemGetter/Scripts)

## プレイ動画（2分36秒）

https://github.com/user-attachments/assets/0194b73a-a11a-472a-a278-1d42661f2564

## ゲーム内容

制限時間内に、できるだけ多くの宝石をカゴに入れてハイスコアを目指します。

- **宝石**を取るとスコアが増えます。
- **モンスター**に当たると HP が減ります。
- 制限時間が終わると**ゲームクリア**、その前に HP が 0 になると**ゲームオーバー**です。
- 時間がたつほどモンスターの出現間隔が短くなり、落下も速くなります。

### 特殊アイテム

| アイテム | 効果 |
| --- | --- |
| HP 回復ポーション | HP が全回復する |
| カゴ拡大ポーション | 左右のカゴが一定時間大きくなる |
| 魔法のランプ | モンスターを一掃し、宝石が大量に降ってくる |
| ゴールドリング | 画面内の宝石をカゴに吸い寄せる |

## 遊び方

**必要なもの:** Windows PC、Webカメラ

1. [リリースページ](https://github.com/hmasu158648/GemGetter/releases/tag/v1.0.0)から `GemGetter_v1.zip` をダウンロードします。
2. zip ファイルを解凍し、フォルダ内の exe ファイルを起動します。
3. タイトル画面のボタンからゲームを始めます。遊び方の説明もタイトル画面から開けます。
4. Webカメラの前で両手を動かし、カゴで宝石を受け止めます。

終了するときは「おしまい」ボタンか Esc キーを押します。

## 使用技術

| 分類 | 内容 |
| --- | --- |
| エンジン / 言語 | Unity 2022.3 系 / C# |
| 手のトラッキング | MediaPipe Unity Plugin |
| 演出 | DOTween、Cinemachine |
| UI / データ保存 | Unity UI / PlayerPrefs |

## 実装の見どころ

### 1. 手の動きとカゴの連動

MediaPipe Unity Plugin のスクリプトに処理を追記し、検出した手の位置に左右のカゴが付いてくるようにしました。カゴは Inspector から登録でき、当たり判定用のオブジェクトと組み合わせて宝石やモンスターとの接触を判定します。

### 2. 役割ごとに分けたスクリプト

スコア、HP、タイマー、生成、シーン遷移、演出を別々のスクリプトに分けています。カゴに入ったものは [`BasketIntoGemAndMonster.cs`](GemGetter/Scripts/BasketIntoGemAndMonster.cs) がタグで見分け、それぞれの処理を呼び出します。

### 3. 特殊アイテム生成の共通化

生成時刻や出現位置の計算、落下速度の設定など、複数のアイテムで重複していた処理を [`SpecialItemSpawnHelper.cs`](GemGetter/Scripts/SpecialItemSpawnHelper.cs) にまとめました。

### 4. 結果がすぐ伝わる演出

取得したアイテムの効果やダメージを、音、エフェクト、画面の点滅、キャラクターの表情で伝えます。スコア表示、HP バー、フェード、カゴの拡大には DOTween を使っています。

## 設計資料

### 画面遷移図

[![画面遷移図](GemGetter/画面遷移図/画面遷移図.png)](GemGetter/画面遷移図/画面遷移図.png)

### クラス図（簡易版）

[![クラス図（簡易版）](GemGetter/クラス図/クラス図_簡易.png)](GemGetter/クラス図/クラス図_簡易.png)

### その他の図

- [クラス図（詳細版）](GemGetter/クラス図/クラス図_詳細.png)
- シーケンス図: [タイトルからゲーム開始まで](GemGetter/シーケンス図/01-title-to-main.png) / [ゲーム中の処理](GemGetter/シーケンス図/02-main-gemeplay.png) / [リザルト画面の処理](GemGetter/シーケンス図/03-result-flow.png)

## スクリプト一覧

コードを読む場合は、ゲームの中心となる [`BasketIntoGemAndMonster.cs`](GemGetter/Scripts/BasketIntoGemAndMonster.cs) から見ると全体の流れを追いやすくなっています。

<details>
<summary><b>主要スクリプトの役割を開く</b></summary>

#### ゲーム進行

| スクリプト | 役割 |
| --- | --- |
| [`BasketIntoGemAndMonster.cs`](GemGetter/Scripts/BasketIntoGemAndMonster.cs) | 宝石、モンスター、特殊アイテムがカゴに入ったときの処理 |
| [`CountDownTimer.cs`](GemGetter/Scripts/CountDownTimer.cs) | 制限時間の管理と、時間切れ時のゲームクリアへの遷移 |
| [`HP_Control.cs`](GemGetter/Scripts/HP_Control.cs) | HP の増減と、HP が 0 になったときのゲームオーバー処理 |
| [`SceneChangeManager.cs`](GemGetter/Scripts/SceneChangeManager.cs) | 各画面への遷移 |

#### スコア・リザルト

| スクリプト | 役割 |
| --- | --- |
| [`ScoreManager.cs`](GemGetter/Scripts/ScoreManager.cs) | ゲーム中のスコア加算と保存 |
| [`ScoreResult.cs`](GemGetter/Scripts/ScoreResult.cs) | リザルト画面のスコア、ハイスコア、ランキング（上位3件）の表示 |
| [`GemPoint.cs`](GemGetter/Scripts/GemPoint.cs) | 宝石ごとの得点 |

#### 生成処理

| スクリプト | 役割 |
| --- | --- |
| [`GemSpawner.cs`](GemGetter/Scripts/GemSpawner.cs) | 宝石の生成 |
| [`MonsterGenerator.cs`](GemGetter/Scripts/MonsterGenerator.cs) | モンスターの生成と、時間経過に応じた難易度の調整 |
| [`RecoverPotionGeneratorSC.cs`](GemGetter/Scripts/RecoverPotionGeneratorSC.cs) | HP 回復ポーションの生成 |
| [`BigPotionGenerator.cs`](GemGetter/Scripts/BigPotionGenerator.cs) | カゴ拡大ポーションの生成 |
| [`SpecialItemGeneratorSC.cs`](GemGetter/Scripts/SpecialItemGeneratorSC.cs) | 魔法のランプの生成 |
| [`GoldRingGeneratorSC.cs`](GemGetter/Scripts/GoldRingGeneratorSC.cs) | ゴールドリングの生成 |
| [`ClockItemGenerator.cs`](GemGetter/Scripts/ClockItemGenerator.cs) | 時間追加アイテムの生成（現在は未使用） |
| [`SpecialItemSpawnHelper.cs`](GemGetter/Scripts/SpecialItemSpawnHelper.cs) | 特殊アイテムの生成に共通する処理 |

#### 演出・補助

| スクリプト | 役割 |
| --- | --- |
| [`SEAudio.cs`](GemGetter/Scripts/SEAudio.cs) | 効果音とボイスの再生 |
| [`BGMFade.cs`](GemGetter/Scripts/BGMFade.cs) | シーンに応じた BGM の再生とフェード |
| [`FadeIOManager.cs`](GemGetter/Scripts/FadeIOManager.cs) | 画面フェード |
| [`FaceExpressionChange.cs`](GemGetter/Scripts/FaceExpressionChange.cs) | HP に応じた表情の切り替え |
| [`DamageRed.cs`](GemGetter/Scripts/DamageRed.cs) | ダメージ時に画面を赤く点滅させる演出 |
| [`ForceGemRenderOrder.cs`](GemGetter/Scripts/ForceGemRenderOrder.cs) / [`ForcePotionRenderOrder.cs`](GemGetter/Scripts/ForcePotionRenderOrder.cs) | 宝石とポーションの描画順の調整 |

</details>

## このリポジトリについて

企業提出用に、**自作スクリプトと設計資料を中心に公開しています。** ライセンスと二次配布の制限に配慮し、Unity プロジェクト全体は含めていません。そのため、このリポジトリだけではゲームをビルドできません。実際の動作は[ビルド版](https://github.com/hmasu158648/GemGetter/releases/tag/v1.0.0)で確認できます。

| 含めているもの | 含めていないもの |
| --- | --- |
| 自作の C# スクリプト | Scene、Prefab、Material、Shader、Font、Audio ファイル |
| ゲームで使用した画像の一部 | Asset Store 素材、有償素材 |
| 仕様書、プレゼンテーション資料 | MediaPipe Unity Plugin と DOTween の本体 |
| クラス図、シーケンス図、画面遷移図 | Packages 配下と Unity の生成ファイル |

一部の画像は ChatGPT の画像生成機能で作成し、Unity 上でゲーム用に調整しています。

## 今後の改善点

- MediaPipe の操作部分とゲームロジックのつながりを、ドキュメントで分かりやすくする
- スクリプト間の参照関係を整理し、アイテム生成処理の共通化をさらに進める
- ランキングの保存処理を拡張しやすい形にする
- 公開できる代替素材を用意し、サンプルシーンとして再現できるようにする
