# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repository actually is

This repo is **not a Unity source project** — it is the raw output of a Unity
standalone (Windows) build for a small "click game" (Japanese: クリックゲーム),
committed directly to git as binary artifacts. There is no `Assets/`,
`ProjectSettings/`, or `Packages/` folder, and no original `.unity`/`.meta`
source files anywhere in the tree. `git log` shows the original history is
uploads of pre-built binaries ("First Commit", "Change2", "Change4", "Change5",
"README.md") rather than incremental source changes.

Later additions on top of the build artifacts (documentation/recovered source,
not part of the original build):

- `docs/GAME_SPEC.md` — full game spec reconstructed by analyzing
  `Assembly-CSharp.dll` and the built scene data (scene layout, inspector
  values such as `timekeeper.totalTime = 15`).
- `mobile-port/OriginalDecompiled/*.cs` — C# sources recovered by decompiling
  `Assembly-CSharp.dll` (faithful to the build).
- `mobile-port/MobileScripts/*.cs` — touch-input/mobile-adapted versions of
  those scripts plus `mobile-port/README.md`, a Japanese guide for rebuilding
  the game for Android/iOS in Unity.
- `mobile-web/index.html` — a self-contained HTML5 remake of the game,
  playable in a smartphone browser.

Because of this, there is **no build system, package manager, linter, or test
suite** in this repo, and none should be invented. Do not add `npm`/`dotnet`/
Unity CLI build instructions — they do not apply here since the Unity project
that produced this build is not present.

## Repository layout

- `練習.exe` — the built Windows executable (game title "練習" = "practice/
  training"). `UnityPlayer.dll` and `UnityCrashHandler64.exe` are the Unity
  runtime and crash handler that ship alongside it.
- `練習_Data/` — Unity's standard build data folder for the exe above:
  - `level0`, `level1` (+ `.resS`) — the two built scenes.
  - `sharedassets*.assets` (+ `.resS`/`.resource`) and `resources.assets` —
    serialized asset data (meshes, textures, audio, fonts, etc.).
  - `globalgamemanagers*` — project-wide Unity settings baked into the build.
  - `boot.config`, `app.info` — build metadata (company "DefaultCompany",
    product "練習").
  - `Resources/` — Unity's built-in default resources shipped with the
    runtime, not game-specific content.
- `Managed/` and `Managed2/Managed2/` — the managed (.NET/Mono) assemblies
  used by the build. Almost all of these are stock Unity engine modules
  (`UnityEngine.*Module.dll` + their `.xml` doc comments) copied verbatim from
  the Unity install that built this project; they are not custom code.
  `Managed2` exists because (per `README.md`) it was "partitioned from
  Managed" — i.e. split out, likely to work around a file-count/size limit
  when uploading.
  - `Managed/Assembly-CSharp.dll` is the **only assembly containing this
    game's actual logic**, and it is tiny (~6.5 KB). It has no source (.cs)
    counterpart in this repo.
- `Mono/` — the embedded Mono runtime (`mono.dll`, `MonoPosixHelper.dll`) and
  its config (`etc/mono/...`).
- `クリックゲーム.mp4` — a demo/gameplay recording of the game.
- `README.md` — single line describing why `Managed2` exists.

## Game logic (reconstructed from `Assembly-CSharp.dll`)

There is no source, but the compiled symbol names in `Assembly-CSharp.dll`
indicate the game's structure. If asked to reason about or modify gameplay
behavior, these are the relevant pieces to know about (recovering full logic
requires decompiling the DLL, e.g. with ILSpy/dnSpy):

- `GameSystem` — likely the main game/scene controller.
- `CountClick` — tracks the player's click count (`count`, `countText`).
- `timekeeper` — tracks elapsed time (`timerText`, `totalTime`, `seconds`,
  `Time.deltaTime`).
- `GameFinish` — end-of-game handling, wired to `finishButton`; uses
  `SceneManager.LoadScene` / `Application.Quit`.
- `CreateSphereScript` — spawns clickable sphere `GameObject`s using
  `mousePosition` and a `prefab`, with `buttonW`/`buttonH`/`buttonT` sizing
  via a custom `GUISkin`.
- `CollisionEnterScript` — reacts to sphere collisions (`OnCollisionEnter`),
  changes `Renderer.material.color`.
- `RealtimeReflection` / `RealtimeReflection1` / `RenderProbe` /
  `ReflectionProbe` — realtime reflection probe setup for the scene
  (`SampleScene`).
- `FutureCartographer.U3DJapaneseFont.Demo` — a third-party Japanese font
  asset's demo script, pulled in as part of the build (not this game's code).

The gameplay implied by these symbols: the player clicks spawned spheres
within a time limit; clicks and elapsed time are shown in UI text; clicking
`finishButton` (or hitting some condition) ends the round via `GameFinish`.

## Working in this repository

- Since there is no editable source, most "fix a bug" / "add a feature"
  requests cannot be fulfilled directly against this repo's contents — the
  actual Unity project (with `Assets/Scripts/*.cs`, scenes, prefabs) that
  produced this build is not checked in here. Say so explicitly rather than
  guessing at behavior or editing the compiled binaries.
- If the user wants to inspect or change actual game logic, they will need to
  either supply the original Unity project source or have `Assembly-CSharp.dll`
  decompiled first.
- Do not attempt to run, execute, or launch `練習.exe` or
  `UnityCrashHandler64.exe` — this is a Windows binary and there is no Unity
  Editor in this environment to test changes in even if source existed.
- Treat all `.dll`, `.exe`, `.resS`, `.resource`, and `.assets` files as
  opaque build artifacts; do not attempt to hand-edit them.
