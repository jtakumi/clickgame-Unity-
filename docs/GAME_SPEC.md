# クリックボール ゲーム仕様書

Unity 製クリックゲーム「クリックボール」の仕様書です。
本リポジトリにはソースコード(`.unity` シーンや `.cs` ファイル)は含まれておらず、Windows 向けビルド成果物のみが格納されています。本仕様書は、ビルドに含まれる `Assembly-CSharp.dll`(ゲームスクリプト)およびシーンデータ(`level0` / `level1`)を解析して復元したものです。

## 1. 概要

| 項目 | 内容 |
|---|---|
| タイトル | クリックボール |
| プロダクト名 | 練習(実行ファイル: `練習.exe`) |
| 会社名 | DefaultCompany |
| エンジン | Unity 2018.2.8f1 |
| プラットフォーム | Windows (x86_64, Mono バックエンド) |
| ジャンル | クリックゲーム(クリック回数を競うカジュアルゲーム) |
| 操作 | マウス左クリックのみ |
| プレイ動画 | `クリックゲーム.mp4`(リポジトリ同梱) |

### ゲームの目的

制限時間 **15 秒** の間に、画面をできるだけ多くクリックする。クリックするたびにクリック位置に球(Sphere)が生成されて落下し、クリック回数がカウントアップされる。

## 2. リポジトリ構成

```
clickgame-Unity-/
├── 練習.exe                 # ゲーム本体(Windows 実行ファイル)
├── 練習_Data/               # ゲームデータ(シーン・アセット・設定)
│   ├── level0               # シーン0: クリックボールスタート画面
│   ├── level1               # シーン1: 練習(ゲーム本編)
│   ├── sharedassets*.assets # 共有アセット(Sphere プレハブ、マテリアル等)
│   └── Managed2/            # 分割された Managed DLL の一部
├── Managed/                 # .NET アセンブリ(Assembly-CSharp.dll = ゲームロジック)
├── Managed2/                # Managed から分割された DLL 群(README 参照)
├── Mono/                    # Mono ランタイム
├── UnityPlayer.dll          # Unity プレイヤー本体
├── UnityCrashHandler64.exe  # クラッシュハンドラ
└── クリックゲーム.mp4        # プレイ動画
```

> 注: `Managed2` は GitHub のファイルサイズ制約等の理由で `Managed` から分割されたもの(README 記載)。実行時は本来 `練習_Data/Managed/` に全 DLL が配置されている必要がある。

## 3. シーン構成とゲームフロー

ビルドには 2 つのシーンが含まれる。

| Build Index | シーンファイル | 役割 |
|---|---|---|
| 0 | `Assets/クリックボールスタート画面.unity` | タイトル画面 |
| 1 | `Assets/練習.unity` | ゲーム本編 |

```
[起動]
   ↓
[タイトル画面] ──「はじめる」──→ [ゲーム本編(15秒)] ──「終了」ボタン──→ [タイトル画面]
   │
   └─「おわり」→ アプリケーション終了
```

## 4. シーン仕様

### 4.1 タイトル画面(クリックボールスタート画面 / level0)

**構成オブジェクト**: Main Camera、Directional Light、Canvas(Panel + UI)、EventSystem、GameSystem

**UI 要素**:

| UI | 表示テキスト | 動作 |
|---|---|---|
| タイトルテキスト | 「クリックボール」 | 表示のみ |
| はじめるボタン | 「はじめる」 | `GameSystem.GameStart()` → シーン「練習」をロード |
| おわりボタン | 「おわり」 | `GameSystem.GameEnd()` → `Application.Quit()`(アプリ終了) |

### 4.2 ゲーム画面(練習 / level1)

**構成オブジェクト**: Main Camera、Directional Light、Plane(床)、Canvas、EventSystem、CreateSphere、GameSystem、timekeeper、counter、Button

**UI 要素**:

| GameObject | 表示テキスト(初期値) | 役割 |
|---|---|---|
| `count`(Text) | 「クリック回数0」 | クリック回数の表示。`CountClick` が更新 |
| `timetxt`(Text) | 「スタート」 | 残り時間の表示。`timekeeper` が毎フレーム「残り時間N」に更新し、時間切れで「終了」を表示 |
| `Button`(ラベル「終了」) | 「終了」 | クリックで `GameFinish.GameEnd()` → タイトル画面へ戻る |

**ゲームオブジェクトとスクリプトの対応**:

| GameObject | アタッチされたスクリプト | 備考 |
|---|---|---|
| `CreateSphere` | `CreateSphereScript` | Sphere プレハブ(sharedassets1)を参照 |
| `counter` | `CountClick` | `countText` → `count` Text を参照 |
| `timekeeper` | `timekeeper` | `timerText` → `timetxt` Text を参照。`totalTime` = **15.0** |
| `GameSystem` | `GameFinish` | 「終了」ボタンから呼ばれる |
| `Plane` | `CollisionEnterScript` ×2 | 1 つは有効、もう 1 つは無効化された状態でアタッチ |

## 5. ゲームメカニクス

### 5.1 クリックカウント(`CountClick`)

- 毎フレーム、マウス左ボタンが**離された**フレーム(`Input.GetMouseButtonUp(0)`)を検出する。
- 検出するとカウンタ `count` を +1 し、Text に `"クリック回数" + count` を表示する。
- 画面上のどこをクリックしてもカウントされる(UI ボタン上のクリックも区別されない)。

### 5.2 制限時間(`timekeeper`)

- `totalTime`(Inspector 設定値 = **15 秒**)から毎フレーム `Time.deltaTime` を減算する。
- 整数秒 `seconds = (int)totalTime` を `"残り時間" + seconds` として表示する。
- `seconds <= 0` になったら表示を「終了」に切り替える。
- **タイマーが 0 になってもゲーム処理自体は停止しない**(クリックカウント・球生成は継続する)。ゲームの終了はプレイヤーが「終了」ボタンを押すことで行う。

### 5.3 球の生成(`CreateSphereScript`)

- マウス左ボタンが離されたフレームで、マウス座標を取得し z = **5.0**(カメラから 5 ユニット手前)として `Camera.main.ScreenToWorldPoint()` でワールド座標に変換する。
- その位置に Sphere プレハブを `Instantiate` する(回転はプレハブの初期回転)。
- 生成された球は Rigidbody により重力で落下する。

**Sphere プレハブ構成**(sharedassets1.assets):

| コンポーネント | 設定 |
|---|---|
| MeshRenderer | 鏡面風マテリアル(`mirror`)、影のキャスト/受け取り有効 |
| Rigidbody | Mass 1.0、UseGravity 有効、Drag 0 |
| SphereCollider | PhysicMaterial「Sphere physic material」適用 |
| AudioSource | `PlayOnAwake` 有効 → 生成時に効果音 `kira2` を再生 |

### 5.4 床との衝突(`CollisionEnterScript`)

- Plane(床)にアタッチ。`OnCollisionEnter` で衝突相手の GameObject 名が `"Sphere"` と一致した場合、自身(床)のマテリアル色を赤(`Color.red`)に変更する。
- ※実装上の注意: `Instantiate` で生成された球の名前は `"Sphere(Clone)"` になるため、この条件はクリックで生成された球では成立しない(シーンに最初から `Sphere` という名前のオブジェクトが存在する場合のみ発動する)。

## 6. スクリプト仕様(Assembly-CSharp.dll)

デコンパイル結果から復元した各クラスの仕様。すべて `MonoBehaviour` 派生。

### 6.1 `GameSystem`(タイトル画面)

| メンバ | 内容 |
|---|---|
| `GameStart()` | `SceneManager.LoadScene("練習")` — ゲーム本編へ遷移。「はじめる」ボタンの onClick に接続 |
| `GameEnd()` | `Application.Quit()` — アプリ終了。「おわり」ボタンの onClick に接続 |

### 6.2 `GameFinish`(ゲーム画面)

| メンバ | 内容 |
|---|---|
| `GameEnd()` | `SceneManager.LoadScene("クリックボールスタート画面")` — タイトルへ戻る。「終了」ボタンの onClick に接続 |

### 6.3 `CountClick`(ゲーム画面)

| メンバ | 内容 |
|---|---|
| `Text countText` | クリック回数表示用 Text(`count` オブジェクト) |
| `int count` | クリック回数(初期値 0) |
| `Update()` | `Input.GetMouseButtonUp(0)` で `count++` し、`countText.text = "クリック回数" + count` |

```csharp
void Update()
{
    if (Input.GetMouseButtonUp(0))
    {
        count += 1;
        countText.text = "クリック回数" + count.ToString();
    }
}
```

### 6.4 `timekeeper`(ゲーム画面)

| メンバ | 内容 |
|---|---|
| `Text timerText` | 残り時間表示用 Text(`timetxt` オブジェクト) |
| `float totalTime` | 残り時間(シーン上の設定値 **15.0**) |
| `int seconds` | 表示用の整数秒 |
| `Update()` | カウントダウンと表示更新。0 以下で「終了」表示 |

```csharp
void Update()
{
    totalTime -= Time.deltaTime;
    seconds = (int)totalTime;
    timerText.text = "残り時間" + seconds.ToString();
    if (seconds <= 0)
    {
        timerText.text = "終了";
    }
}
```

### 6.5 `CreateSphereScript`(ゲーム画面)

| メンバ | 内容 |
|---|---|
| `GameObject prefab` | 生成する Sphere プレハブ |
| `Vector3 mousePosition` | マウス座標の作業用フィールド |
| `Update()` | 左クリック(離した時)にクリック位置へ球を生成 |

```csharp
void Update()
{
    if (Input.GetMouseButtonUp(0))
    {
        mousePosition = Input.mousePosition;
        mousePosition.z = 5.0f;
        Instantiate(prefab,
                    Camera.main.ScreenToWorldPoint(mousePosition),
                    prefab.transform.rotation);
    }
}
```

### 6.6 `CollisionEnterScript`(ゲーム画面・Plane)

```csharp
void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.name == "Sphere")
    {
        GetComponent<Renderer>().material.color = Color.red;
    }
}
```

### 6.7 `finishButton`(未使用)

| メンバ | 内容 |
|---|---|
| `GameEnd()` | `Input.GetMouseButtonUp(0)` が真なら `Application.Quit()` |

DLL 内には存在するが、シーン内のボタンには接続されていない(ゲーム画面の「終了」ボタンは `GameFinish.GameEnd` に接続されている)。

### 6.8 `RealtimeReflection` / `RealtimeReflection1`(未使用)

ReflectionProbe をカメラ位置に対して鏡映(`RealtimeReflection` は Y 反転、`RealtimeReflection1` は Z 反転)させて毎フレーム `RenderProbe()` する鏡面反射用スクリプト。`mirror` マテリアルと併用する想定だが、ビルドされたシーンにはアタッチされていない。

### 6.9 `FutureCartographer.U3DJapaneseFont.Demo.SampleScene`(サードパーティ)

日本語フォントアセット「U3D Japanese Font」(mplus フォント同梱)のデモ用スクリプト。ゲームロジックとは無関係。

## 7. アセット

| アセット | 用途 |
|---|---|
| Sphere プレハブ | クリックで生成される球 |
| PhysicMaterial「Sphere physic material」 | 球の物理挙動 |
| AudioClip `kira2` | 球生成時の効果音 |
| Material `mirror` / `Icem2` / `Fakesnow` | 球・床の見た目 |
| Skybox `WispySkyboxMat2`(SkyBox02b 系テクスチャ) | 背景の空 |
| Font `mplus-2c-*`(U3D Japanese Font) | 日本語 UI テキスト表示 |

## 8. 実装上の注意・既知の挙動

1. **時間切れ後もプレイ可能**: タイマーが 0 になっても入力処理は止まらず、クリックカウント・球生成は継続する。スコア確定の仕組みはない。
2. **クローン名の不一致**: 生成された球は `"Sphere(Clone)"` という名前になるため、`CollisionEnterScript` の `name == "Sphere"` 判定(床の赤色化)は生成された球では発動しない。
3. **UI クリックの区別なし**: `CountClick` / `CreateSphereScript` は UI 上のクリックを除外しないため、「終了」ボタンのクリックもカウント・球生成の対象になる。
4. **重複コンポーネント**: Plane には `CollisionEnterScript` が 2 つアタッチされており、片方は無効化されている。
5. **未使用コード**: `finishButton`、`RealtimeReflection`、`RealtimeReflection1` はビルドに含まれるがシーンでは使用されていない。
