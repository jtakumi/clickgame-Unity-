# クリックゲーム スマホ対応ガイド

このゲームをスマホで遊べるようにするための資料一式です。

## 前提:このリポジトリの状態

このリポジトリに入っているのは **Windows 用にビルドされた完成品**(`練習.exe` と
そのデータ)だけで、Unity プロジェクト本体(`Assets/`、シーン、プレハブ、`.cs`
ソース)は含まれていません。ビルド済みの exe をそのままスマホで動かすことは
できないため、スマホ対応には次の 2 つの方法があります。

| 方法 | 手軽さ | 内容 |
|------|--------|------|
| A. ブラウザ版で今すぐ遊ぶ | ★★★ | [`mobile-web/index.html`](../mobile-web/index.html) をスマホのブラウザで開くだけ |
| B. Unity で Android/iOS 向けに再ビルド | ★ | 復元したスクリプトを使って Unity プロジェクトを組み直す |

ゲームのロジックは `Managed/Assembly-CSharp.dll` を逆コンパイルして完全に
復元済みで、このフォルダに入っています。ゲーム全体の詳細仕様
(シーン構成・インスペクタ設定値など)は
[docs/GAME_SPEC.md](../docs/GAME_SPEC.md) を参照してください。

- [`OriginalDecompiled/`](OriginalDecompiled/) — ビルドから復元した元のソースコード(参考用)
- [`MobileScripts/`](MobileScripts/) — スマホ(タッチ)対応済みのスクリプト(方法 B で使う)

---

## 方法 A:ブラウザ版で今すぐスマホで遊ぶ

[`mobile-web/index.html`](../mobile-web/index.html) は、復元したロジックを元に
ゲームを HTML5(Canvas)でリメイクしたものです。1 ファイルだけで動き、
スマホのブラウザ(Safari / Chrome)でそのまま遊べます。

- タイトル画面「クリックボール」:「はじめる」「おわり」ボタン(`GameSystem` 相当)
- タップした場所に球が生成されて落下・バウンドする(`CreateSphereScript` + Rigidbody 相当)。生成時に効果音も鳴る
- タップ回数が「クリック回数N」と表示される(`CountClick` 相当)
- 「残り時間N」が 15 秒からカウントダウンされ、0 になると「終了」表示(`timekeeper` 相当)
- 元の仕様どおり、時間切れ後もタップのカウント・球の生成は続き、「終了」ボタンでタイトルへ戻る(`GameFinish` 相当)
- 球が床に当たると床が赤くなる(`CollisionEnterScript` 相当。元ビルドでは生成された球の名前が
  `Sphere(Clone)` になるため発動しないバグがあったが、Web 版では意図どおり動くようにした)

### 公開のしかた(GitHub Pages)

1. GitHub のリポジトリページで **Settings → Pages** を開く
2. 「Build and deployment」の Source を **Deploy from a branch** にする
3. Branch でこのファイルが入っているブランチと **/(root)** を選んで Save
4. 数分後に `https://<ユーザー名>.github.io/<リポジトリ名>/mobile-web/` で遊べる

※ リポジトリが Private の場合、GitHub Pages は有料プランが必要です。
その場合は `index.html` を LINE やメールでスマホに送って開くだけでも動きます。

### 注意

- 制限時間は元ビルドと同じ **15 秒** です。変えたい場合は `index.html` 冒頭の
  `TOTAL_TIME` を書き換えてください。
- 「おわり」ボタンはブラウザではアプリ終了ができないため、タブを閉じる
  試行のみ行います(効かないブラウザもあります)。

---

## 方法 B:Unity で Android / iOS アプリとして再ビルドする

見た目やアプリとしての配布までやりたい場合はこちら。元プロジェクトが無いので
シーンは組み直しになりますが、スクリプトは `MobileScripts/` にすべて揃って
います。

### 1. プロジェクト作成

1. Unity Hub で新規 3D プロジェクトを作成(元ビルドは Unity 2018.2.8f1 ですが、
   最新の LTS で問題ありません)
2. Unity Hub の Installs でエディタに **Android Build Support**
   (iOS なら iOS Build Support)モジュールを追加
3. `MobileScripts/` の `.cs` ファイルを `Assets/Scripts/` にコピー

### 2. シーンを 2 つ作る

ビルド内のシーン構成は次の 2 つです(シーン名はスクリプトから参照されるので
**この名前どおり**にしてください):

シーンの詳しい構成(配置オブジェクト・UI・スクリプトの対応)は
[docs/GAME_SPEC.md](../docs/GAME_SPEC.md) の 4 章にまとまっています。要点:

**シーン1: `クリックボールスタート画面`(タイトル画面)**

- Canvas にタイトルテキスト「クリックボール」と、ボタン 2 つを置く
- `GameSystem` を付けた空オブジェクトを作り、
  - 「はじめる」ボタンの OnClick → `GameSystem.GameStart()`(「練習」シーンへ遷移)
  - 「おわり」ボタンの OnClick → `GameSystem.GameEnd()`(アプリ終了。iOS ではタイトルに戻る動作に変更済み)

**シーン2: `練習`(ゲーム本体)**

1. 床(Plane)を置き、`CollisionEnterScript` を付ける
2. 球のプレハブを作る:
   - Sphere を作成し、名前を **`Sphere`** にする
   - `Rigidbody` を付ける(落下する)。生成時に効果音を鳴らすなら
     `AudioSource`(Play On Awake)も付ける
   - プレハブ化してシーンから削除
   - ※ 元ビルドには「生成された球は名前が `Sphere(Clone)` になるため、
     床の赤色化(`CollisionEnterScript`)が発動しない」というバグがあります
     (GAME_SPEC.md 8.2)。直したい場合は判定を
     `collision.gameObject.name.StartsWith("Sphere")` に変えてください
3. 空オブジェクトに `CreateSphereScript` と `CountClick` を付ける
   - `CreateSphereScript.prefab` に球プレハブを割り当て
4. Canvas を作り、UI Text を 2 つ置く(クリック回数用・残り時間用)
   - `CountClick.countText` と `timekeeper.timerText` にそれぞれ割り当て
   - `timekeeper` は空オブジェクトに付け、`totalTime` に制限時間を入力(元の値は **15**)
   - **Canvas Scaler** を「Scale With Screen Size」にして解像度違いに対応させる
5. 「終了」ボタンを置き、`GameFinish` の `GameEnd()` を OnClick に割り当てる
   (タイトル画面に戻る。元の仕様では時間切れ後もプレイは続き、
   このボタンを押すまでゲームは終わらない)
6. 反射(鏡面の床)を再現したい場合のみ Reflection Probe を置いて
   `RealtimeReflection` を付ける(スマホでは負荷が大きいので省略推奨。
   スマホ向けに更新間隔を間引くよう改修済み。元ビルドのシーンでは未使用)

### 3. ビルド設定

1. **File → Build Settings** で両シーンを追加
   (`クリックボールスタート画面` を先頭 = index 0 にする)
2. Platform で **Android**(または iOS)を選んで **Switch Platform**
3. **Player Settings**:
   - Company Name / Product Name を設定(Package Name は `com.example.clickgame` など)
   - Default Orientation は Portrait(縦持ち)推奨
   - Android: Minimum API Level 22 以上あたり
4. **Build** で `.apk` を出力し、スマホに転送してインストール
   (iOS は Mac + Xcode + Apple Developer アカウントが必要)

### スマホ対応でスクリプトに入れた変更点

| ファイル | 変更内容 |
|----------|----------|
| `TapInput.cs` | **新規**。タッチ(指を離した瞬間)とマウスを共通で扱うヘルパー |
| `CountClick.cs` | `Input.GetMouseButtonUp(0)` → `TapInput.GetTapUp()`(マルチタッチ対応) |
| `CreateSphereScript.cs` | 同上。タップ位置に球を生成 |
| `timekeeper.cs` | ロジックは同じ。タイマーのマイナス進行だけ防止 |
| `GameSystem.cs` / `finishButton.cs` | iOS では `Application.Quit()` が非推奨のため、iOS のみスタート画面に戻る動作に変更 |
| `RealtimeReflection(1).cs` | 毎フレームの反射レンダリングはスマホで重いため、更新間隔(既定 0.1 秒)を設定可能に |
| `GameFinish.cs` / `CollisionEnterScript.cs` | 変更なし(タッチでもそのまま動作) |

なお、Unity はデフォルトで 1 本指タッチをマウス入力として扱うため、元の
スクリプトのままでも一応動きますが、上記対応版のほうが確実です。
