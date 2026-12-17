# ボスラッシュ

複数のボスと1対1で闘う2D横スクロールのボスバトルアクションです。
現在は巨大スライム1体のみの実装でこれから増やしていく予定です。
剣・魔法・回避を使い分け、跳ね回り・踏みつけ・スライム弾・分裂と攻撃を変えてくるボスを倒します。

<img src="Images/bossrush-title.png" width="700">

---

## 目次

- [概要](#概要)
- [開発情報](#開発情報)
- [プレイ方法](#プレイ方法)
- [使用技術](#使用技術)
- [実装内容](#実装内容)
- [こだわり・工夫](#こだわり工夫)
- [ディレクトリ構成](#ディレクトリ構成)
- [スクリーンショット](#スクリーンショット)
- [使用アセット](#使用アセット)

---

## 概要

### どんなゲームか

| 項目 | 詳細 |
|------|------|
| ジャンル | 2D横スクロール ボスバトルアクション |
| プラットフォーム | PC（Windows） |

1. タイトル画面からゲームを開始する
2. 「3・2・1」のカウントダウンのあと、BGMが流れてバトルが始まる
3. 剣（近接）・魔法弾（遠距離・クールタイムあり）・回避（無敵）を使い分けてスライムボスと戦う
4. ボスは跳ねて近づきながら、**踏みつけ（衝撃波）**・**スライム弾**・**分裂（ミニスライム召喚）** を使い分けて攻撃してくる
5. HPが減ったボスは行動間隔が短くなり、後半戦はより激しくなる
6. ボスのHPを0にするとゲームクリア、プレイヤーのHPが0になるとゲームオーバー（リトライ／タイトルへ戻るを選べる）

### 制作の目的

- 当たり判定・物理演算・ゲームの開始から終了までの流れを一通り実装し、2D アクションの基本的な仕組みを理解する
- UniTask と CancellationToken を使い、キャラクターの行動（ため・移動・攻撃・硬直など）を非同期処理で組み立て、途中で中断できる設計を練習する
- 敵 AI の行動選択ロジック（距離に応じた重み付きランダム、同じ行動の連続防止、HP による行動間隔の変化など）を設計する
- アニメーション・BGM・SE・UI まで含めて、1 本のゲームを最後まで完成させる

---

## 開発情報

| 項目 | 詳細 |
|------|------|
| 開発期間 | 3日間（2026/12/15 〜 2026/12/17） |
| 開発人数 | 1人 |
| 担当 | 企画・プログラム・アニメーション設定・UI・サウンド組み込み（全工程）<br>※ 画像は AI（Claude）で生成、BGM・SE は無料アセットを使用 |

機能ごとに `feature/*` ブランチを切り、Pull Request でマージする流れで開発しました（animation → player → boss-move → boss-AI → UI → audio）。

---

## プレイ方法

### ブラウザでプレイ

unityroomでデモ版を公開しています：[こちらからプレイ](https://unityroom.com/games/boss-battle)

### プレイ動画

> *(YouTube のプレイ動画リンクをここに追加)*

### 動作環境

- Unity 6000.4.10f1（Unity 6.4）以降
- Universal Render Pipeline（2D Renderer）
- Input System パッケージ
- UniTask（Git URL で `Packages/manifest.json` に登録済み。初回起動時に自動取得されるため、ネット接続が必要）

### Unity エディタで起動する手順

```bash
# 1. リポジトリのクローン
git clone https://github.com/nasu-cell/Boss-Battle.git

# 2. Unity Hub でプロジェクトを開く
#    [Open] → クローンしたフォルダを選択

# 3. 最初のシーンを開く
#    Assets/Scenes/TitleScene.unity

# 4. Play ボタンでゲーム開始
```

### 操作方法

| 操作 | キー |
|------|------|
| 左右移動 | `A` / `D` |
| ジャンプ | `Space` |
| 剣攻撃 | `マウス左クリック` |
| 魔法弾（クールタイムあり） | `マウス右クリック` |
| 回避（無敵・クールタイムあり） | `Shift` |

---

## 使用技術

| カテゴリ | 技術 |
|----------|------|
| **ゲームエンジン** | Unity 6000.4.10f1 |
| **言語** | C# |
| **非同期処理** | UniTask（Cysharp） |
| **グラフィクス** | URP（2D Renderer）、2D Sprite / Animator |
| **UI** | uGUI（Image の fillAmount による HP バー）、TextMesh Pro |
| **入力** | Input System（`GameInput.inputactions` から生成した C# クラスを使用） |
| **データ管理** | ScriptableObject（プレイヤー・ボス・ミニスライムのパラメータ） |
| **バージョン管理** | Git / GitHub |
| **開発環境** | Windows 11 / *(IDE を記入：Visual Studio・Rider など)* |

---

## 実装内容

### 全体構成

```
GameManager              ゲーム進行（カウントダウン・開始・クリア／ゲームオーバー判定）
  ├─ UIManager           HPバー・カウントダウン・リザルト表示
  ├─ AudioManager        BGM / SE の再生
  │    └─ GameSE         各キャラのイベントを受けて対応する SE を鳴らす
  │
  ├─ Player
  │    ├─ PlayerInput       Input System の入力を読み取り、Controller に伝える
  │    ├─ PlayerController  移動・ジャンプ・剣・魔法・回避・被弾の状態管理
  │    ├─ PlayerAnimation   Controller のイベントを受けてアニメ再生・無敵点滅
  │    └─ PlayerHealth      HP管理（IDamageable）
  │
  └─ SlimeBoss
       ├─ SlimeBossAI        次の行動を決める「頭脳」
       ├─ SlimeBossBehavior  跳ね・踏みつけ・スライム弾・分裂の「実行」
       ├─ SlimeBossAnimation イベントを受けてアニメ再生・被弾フラッシュ
       ├─ SlimeBossHealth    HP管理（IDamageable）
       └─ MiniSlime*         分裂で生まれるミニスライム（独立して追跡）

SceneMover               Title ⇔ Game のシーン遷移・リトライ
```

### 1. UniTask による行動の非同期制御

ボスやプレイヤーの行動は「溜め → 発動 → 硬直」のように時間経過を伴う段階を持つため、各行動を `async UniTask` のメソッドとして1本の流れで記述しています。
行動ごとに `CancellationTokenSource` を作り直し、被弾や死亡などの割り込みが来たら前の行動をキャンセルします。`destroyCancellationToken` とリンクしているため、オブジェクト破棄時にも処理が残りません。

```csharp
public async UniTask Hop(int direction)
{
    actionCts = CtsReset(actionCts);   // 前の行動をキャンセルして作り直す
    state = State.Move;

    OnPlayAction?.Invoke("Boss_Hop");  // 溜め
    bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.chargeTime),
        cancellationToken: actionCts.Token).SuppressCancellationThrow();
    if (canceled) return;

    rb.linearVelocityX = slimeBossData.moveSpeed * direction;   // 跳ぶ
    rb.linearVelocityY = slimeBossData.jumpPower;
    await UniTask.WaitUntil(() => rb.linearVelocityY <= 0, cancellationToken: actionCts.Token);
    // 頂点 → 落下 → 着地 → 着地隙 … と続く
}

private CancellationTokenSource CtsReset(CancellationTokenSource cts)
{
    cts?.Cancel();
    cts?.Dispose();
    return CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
}
```

### 2. ボスAI（重み付きランダムによる行動選択）

`SlimeBossAI.Think()` がループで「行動を決める → 実行を待つ → 思考時間を待つ」を繰り返します。

- まずランダムな回数（`minHopCount`〜`maxHopCount`）だけプレイヤーの方向へ跳ねて接近する
- その後、プレイヤーとの距離で **近距離用／遠距離用** の重みを切り替え、踏みつけ・スライム弾・分裂から重み付きランダムで選ぶ
- 直前と同じ攻撃は重みを0にして連続させない
- ミニスライムが上限数いる時は分裂を選ばない
- ボスのHPが `judgeHP` を下回ると思考時間が短い `thinkingTime2` に切り替わり、後半戦が激しくなる

```csharp
isNear = Mathf.Abs(transform.position.x - player.position.x) <= slimeBossData.judgeDistance;
float stompNum = isNear ? slimeBossData.stompNumNear : slimeBossData.stompNumFar;
float spitNum  = isNear ? slimeBossData.spitNumNear  : slimeBossData.spitNumFar;
float splitNum = isNear ? slimeBossData.splitNumNear : slimeBossData.splitNumFar;

switch (lastAction)            // 同じ攻撃を連続させない
{
    case SlimeAction.Stomp: stompNum = 0f; break;
    case SlimeAction.Spit:  spitNum  = 0f; break;
    case SlimeAction.Split: splitNum = 0f; break;
}
if (slimeBossBehavior.MiniSlimeCount >= slimeBossData.miniMaxCount) splitNum = 0f;

float n = UnityEngine.Random.Range(0f, stompNum + spitNum + splitNum);
```

### 3. ボスの攻撃パターン

| 攻撃 | 仕組み |
|------|--------|
| **跳ね移動** | 溜め → 横方向＋上方向の速度を与えてジャンプ → 着地隙。ステージ端では内側へ向きを変える |
| **踏みつけ** | 真上に跳び、頂点で重力を0にして空中停止。停止時間内にプレイヤーの真上へ来る速度を `(player.x - boss.x) / stompStopTime` で計算して追尾し、急降下。着地時に左右へ衝撃波を発生させる |
| **スライム弾** | 撃つたびにプレイヤーの方へ向き直り、ランダムな初速で放物線の弾を `spitCount` 発連射 |
| **分裂** | ミニスライムを2体生成。ミニスライムはプレイヤーへ向かって跳ね続け、倒されるとボス側のリストから自身を外すイベントを発行する |

### 4. プレイヤーアクション

`PlayerController` が `Normal / Attack / Magic / Dodge / Hurt / Dead` の状態を持ち、`Normal` の時だけ新しい行動を受け付けます。

- **剣攻撃**: アニメーションイベント（`AttackStartEvent` / `AttackEndEvent`）で剣の当たり判定を有効／無効化し、見た目と判定のタイミングを一致させる
- **魔法弾**: 溜めの後に弾を生成。クールタイムは行動とは別の `CancellationTokenSource` で管理し、撃った直後から別の行動ができる
- **回避**: 前方へ高速移動し、その間はレイヤーを `PlayerDodge` に切り替えて敵との衝突自体を無効化
- **被弾**: ノックバック後に一定時間無敵。無敵中は `Time.time` を使ってスプライトを点滅させる

### 5. ダメージ処理の共通化（IDamageable）

プレイヤー・ボス・ミニスライムの HP クラスはすべて `IDamageable` を実装しています。
攻撃側（剣・魔法弾・衝撃波・スライム弾・体当たり）は相手の種類を気にせず `TryGetComponent(out IDamageable)` で `TakeDamage` を呼ぶだけで済みます。

```csharp
public interface IDamageable
{
    void TakeDamage(float damage);
}
```

### 6. ゲーム進行・UI・サウンド

- `GameManager` がカウントダウン（3→2→1→START）の後に `IsPlaying` を立て、ボスの `Think()` を開始。それまではプレイヤー入力も無効
- プレイヤー／ボスの `OnDefeat` イベントを受けてクリア・ゲームオーバーを判定し、一定時間後にリザルトとボタン（リトライ・タイトルへ）を表示
- HP バーは `OnHurt` イベントを受けた時だけ `Image.fillAmount` を更新
- SE は `GameSE` が `"Jump"`・`"Attack"`・`"Spit"` などの文字列イベントを受け取り、インスペクタで設定した `名前 → AudioClip` の対応表から再生

---

## こだわり・工夫

### 「行動ロジック」と「見た目・音」をイベントで分離

- **課題:** 行動のコードの中でアニメーション再生や SE 再生まで行うと、1つのクラスが肥大化し、演出を差し替えるたびに行動ロジックに手を入れることになる
- **解決:** `PlayerController` / `SlimeBossBehavior` は `OnPlayAction`・`OnMovement`・`OnActionEnd` などのイベントを発行するだけにし、アニメーションは `*Animation` クラス、SE は `GameSE` がそれを購読して処理する構成にした
- **設計意図:** 行動側は演出の存在を知らないため、アニメーションや SE の追加・変更が行動ロジックに影響しない。HP（`*Health`）→ UI も同じくイベントで繋ぎ、毎フレームのポーリングを避けている

### AI（判断）と Behavior（実行）の分離

- **課題:** 「次に何をするか」と「その行動をどう動かすか」が混ざると、AI の調整と動きの調整が同じコードに絡み合う
- **解決:** `SlimeBossAI` は行動の選択と待ち時間だけを担当し、実際の動きは `SlimeBossBehavior` の `Hop / Stomp / Spit / Split` を `await` するだけにした
- **設計意図:** 行動の完了を `await` で待てるため、AI 側は「選ぶ → 実行し終わるまで待つ → 少し考える」を素直なループで書ける。将来別のボスを作る時も、Behavior を差し替えて AI の骨組みを流用しやすい

### パラメータの ScriptableObject 化

- **課題:** 溜め時間・速度・ダメージ・AI の重みなど調整項目が非常に多く、コードに直書きすると調整のたびにコンパイルが必要になる
- **解決:** `PlayerData` / `SlimeBossData` / `MiniSlimeData` を ScriptableObject にし、`[Header]` で「AI」「踏みつけ」「スライム弾」などに分類してインスペクタから調整できるようにした
- **設計意図:** ゲームバランスの調整をデータ側だけで完結させ、プレイしながら素早くチューニングするため。HP バーの最大値も同じデータを参照しているため値の二重管理が起きない

### キャンセル可能な非同期処理による割り込み・後始末

- **課題:** 行動の途中で被弾・死亡・ゲーム終了が起きた時に、待機中の処理が後から再開して状態を壊したり、破棄済みオブジェクトにアクセスしたりする恐れがある
- **解決:** 行動・クールタイム・無敵時間などの用途ごとに `CancellationTokenSource` を分け、`destroyCancellationToken` とリンクさせた。キャンセル時は `SuppressCancellationThrow()` で例外を出さずに分岐する
- **設計意図:** 例えば「被弾で攻撃はキャンセルされるが、魔法のクールタイムは継続する」といった、用途ごとに独立した寿命を自然に表現できる

### 今後の課題

- [ ] ボスの種類を増やし、`SlimeBossAI` の行動選択部分を汎用化する
- [ ] SE の指定が文字列ベースなので、enum などにしてタイプミスを防ぐ
- [ ] 弾・衝撃波・ミニスライムをオブジェクトプールで再利用する
- [ ] ゲームパッド操作への対応
- [ ] ポーズ機能・音量設定の追加

---

## ディレクトリ構成

```
Assets/
├── Animation/            # プレイヤー・ボス・エフェクトの AnimationClip / AnimatorController
├── Art/                  # スプライト画像
│   ├── Attack/           #   剣・魔法のエフェクト
│   ├── Boss/             #   スライムボス・ミニスライム・衝撃波・スライム弾
│   ├── Player/           #   プレイヤー
│   ├── Stage/            #   背景
│   └── UI/               #   ボタン・HPバー・アイコン・ロゴ・タイトル背景
├── Audio/
│   ├── BGM/              # タイトル・ゲームシーンの BGM
│   └── SE/               # 攻撃・ジャンプ・被弾・クリアなどの効果音
├── Prefabs/              # Player / Slime_Boss / MiniSlime / 各種弾・エフェクト
├── Scenes/
│   ├── TitleScene.unity  # タイトル画面
│   └── GameScene.unity   # バトル本編
├── Scripts/
│   ├── GameInput.cs      # Input Actions から自動生成された入力クラス
│   ├── IDamageable.cs    # ダメージを受けるもの共通のインターフェース
│   ├── Boss/SlimeBoss/
│   │   ├── SlimeBossAI.cs         # 行動選択AI
│   │   ├── SlimeBossBehavior.cs   # 跳ね・踏みつけ・スライム弾・分裂の実行
│   │   ├── SlimeBossAnimation.cs  # アニメ再生・被弾フラッシュ
│   │   ├── SlimeBossHealth.cs     # ボスのHP
│   │   ├── MiniSlime*.cs          # ミニスライムの行動・アニメ・HP
│   │   ├── Shockwave.cs           # 踏みつけの衝撃波
│   │   └── SpitBullet.cs          # スライム弾
│   ├── Manager/
│   │   ├── GameManager.cs   # ゲーム進行・勝敗判定
│   │   ├── UIManager.cs     # HPバー・カウントダウン・リザルト
│   │   ├── AudioManager.cs  # BGM / SE 再生
│   │   ├── GameSE.cs        # イベント → SE の対応付け
│   │   └── SceneMover.cs    # シーン遷移
│   ├── Parameter/        # ScriptableObject の定義と各データアセット
│   └── Player/
│       ├── PlayerInput.cs       # 入力の読み取り
│       ├── PlayerController.cs  # 移動・攻撃・魔法・回避・被弾
│       ├── PlayerAnimation.cs   # アニメ再生・無敵点滅
│       ├── PlayerHealth.cs      # プレイヤーのHP
│       ├── SwordHitBox.cs       # 剣の当たり判定
│       ├── MagicBullet.cs       # 魔法弾
│       └── DeleteMagicEffect.cs # 着弾エフェクトの削除
├── Settings/             # URP・2D Renderer の設定
└── GameInput.inputactions  # 入力アクション定義
```

外部アセットは [使用アセット](#使用アセット) を参照してください。

---

## スクリーンショット
<img src="Images/bossrush-1.png" width="700">
<img src="Images/bossrush-2.png" width="700">
<img src="Images/bossrush-3.png" width="700">
<img src="Images/bossrush-4.png" width="700">
<img src="Images/bossrush-5.png" width="700">


---

## 使用アセット

| 素材名 | 提供元 | 用途 | ライセンス |
|--------|--------|------|------------|
| キャラクター・エフェクト・背景・UI画像 | AI生成（Claude / Anthropic） | スプライト・背景・UI | Anthropic の利用規約に準拠 |
| 8Bit Music - 062022 | GWriterStudio（無料アセット） | BGM | 提供元の利用規約に準拠 |
| Casual & Relaxing Game Music | *(提供元を記入)*（無料アセット） | BGM | 提供元の利用規約に準拠 |
| Casual Game Sounds U6 | Dustyroom（無料アセット） | 効果音 | 提供元の利用規約に準拠 |
| UniTask | Cysharp | 非同期処理ライブラリ | MIT License |
| Liberation Sans | TextMesh Pro 同梱 | フォント | SIL Open Font License |

- 画像素材はすべて Claude で生成したものを、ゲーム用にスプライトとして切り出して使用しています。
- BGM・効果音はすべて無料のアセットを使用しています（`Assets/Audio/` 内のファイルは、上記アセットから用途ごとに選び名前を付け直したものです）。

本プロジェクトに含まれるサードパーティアセットは、各提供元のライセンスに従います。
