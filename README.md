<div align="center">

# Color Sink 3D

**Swallow the right colours. Clear the arena.**

A casual 3D puzzle built in Unity 6 — drag the hole, sink the matching objects, and clear 30 hand-authored levels.

[![Unity 6000.4.8f1](https://img.shields.io/badge/Unity-6000.4.8f1-000000?logo=unity&logoColor=white)](https://unity.com/releases/editor/whats-new/6000.4.8)
[![Platforms](https://img.shields.io/badge/Platforms-Windows%20%7C%20Android-2ea44f)](#build)
[![Genre](https://img.shields.io/badge/Genre-Casual%20Puzzle-8a2be2)](#gameplay)

<img src="docs/media/preview.gif" alt="Color Sink 3D gameplay preview" width="300">

[▶ Watch the full trailer (MP4)](docs/media/ColorSink3d.mp4) · [Gameplay still](docs/gameplay.png)

</div>

## Gameplay

- Drag (mouse on PC, touch on mobile) to move the hole around the arena.
- Sink the colored objects that match the hole's color; avoid obstacles and the wrong-colored objects.
- Each level has a fixed set of objects and obstacles with per-level color palettes.
- Progress through 30 hand-authored levels; complete all to finish the game.
- In-game settings panel (sound toggle), level progress bar, level-select grid, and a restart option.

## Technical details

| Item | Value |
|---|---|
| Engine | Unity 6000.4.8f1 |
| Render pipeline | Built-in (URP migration-ready) |
| Scripting backend | Mono (IL2CPP optional) |
| Target platforms | Windows (Standalone), Android (AAB) |
| Screen orientation | Portrait (9:16 design, 720×1280 reference) |
| Save system | `PlayerPrefs` (current level index + audio toggle) |
| Levels | 30 (ColorSink_Level0 … ColorSink_Level29) |

### Architecture

- **`HoleMovemant`** drives the hole: it deforms a `MeshFilter`/`MeshCollider` mesh in real time, moving the vertices that fall within a radius of the hole center. Input is read from mouse or touch (`TypePlatfrom` enum) and clamped to `moveLimits`.
- **`Level`** is a singleton holding the object/obstacle counts, per-level color palette (ground, borders, objects, obstacles, camera, fade), and the win FX. It applies colors to materials in `UpdateLevelColors()` and plays firework audio on completion.
- **`UIManager`** tracks level progress (objects sunk vs. total), updates the progress bar with `DOTween` (`DOFillAmount`), handles level completion, level loading (`SceneManager.LoadScene`), restart, and the not-more-levels panel.
- **`ColorSinkMainMenu`** builds its entire UI procedurally at runtime (canvas, level-select grid, settings, end panel) and adapts to portrait safe areas via `PortraitSafeArea`.
- **`PortraitLayout`** (a.k.a. `PortraitSafeArea`) fits a fixed-design RectTransform inside the Android safe area and scales it to fit.
- **`Magnet`** attracts nearby matching objects toward the hole; **`Destroy`** removes objects when sunk; **`BezierFollow`**, **`Enemy_Potroll`**, **`Rout`**, **`UnderGroundCollison`** handle object motion and collision.
- **`AudioManager`** is a singleton with a `Sound[]` array; clips are played by name (tightening, win, game-over, firework, click, etc.).
- **`ColorSinkOverlayTheme`** applies the per-game accent theme to HUD elements.

### Folder layout

```
Assets/
  ColorSink/
    Games/ColorSink/
      Animation_Clip/
      Materials/
      Models/
      Objects/
      Prefab/        # Obstacles, etc.
      Scene/
        Levels/      # ColorSink_Level0..29.unity
        Lights/
        ColorSink_MainMenu.unity
      Scripts/
        Manager/     # UIManager, Level, Button_GM_Color_Hole, GM_Settings_Color_Hole
        UI/          # ColorSinkMainMenu, ColorSinkOverlayTheme, PortraitLayout
      Sprite/
  Core/            # Skybox shader/material, auto-shot helper
  Editor/          # BuildColorSink.cs (Windows build menu)
  Plugins/         # DOTween, TextMesh Pro
ProjectSettings/
docs/              # Screenshots
```

### Controls

| Input | Action |
|---|---|
| Drag (mouse/touch) | Move the hole |
| Level card (menu) | Jump to a level |
| Settings button | Open/close settings panel |
| Sound toggle | Mute/unmute audio |
| Restart | Reset progress and reload |

## How to open

1. Open the project in Unity Hub with **Unity 6000.4.8f1**.
2. Open scene `Assets/ColorSink/Games/ColorSink/Scene/ColorSink_MainMenu.unity`.
3. Press Play.

## Build

- **Editor menu:** `ColorSink → Build Windows` produces `Builds/Windows/ColorSink3D/ColorSink3D.exe`.
- **Unity Build Settings:** File → Build Settings, add `ColorSink_MainMenu.unity` plus all `ColorSink_Level*.unity`, choose target (Standalone Windows 64 / Android), Build.

## Author

Anniket Prajapati — [GitHub](https://github.com/Anniket074) · [Portfolio](https://portfolio-web-pi-inky.vercel.app)

## More from the collection

- [Number Drop 3D](https://github.com/Anniket074/NumberDrop3D)
- [Paint Roller 3D](https://github.com/Anniket074/PaintRoller3D)