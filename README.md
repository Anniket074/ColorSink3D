# Color Sink 3D

A casual 3D puzzle game: drag the hole to swallow the matching colored objects while avoiding obstacles. Built as a standalone Unity project.

![Gameplay](docs/gameplay.png)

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

Anniket