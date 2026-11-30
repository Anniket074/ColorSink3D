using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Applies the new Toy Box look to the in-level settings / end overlays.
/// Runs automatically in every ColorSink level scene, so all 30 levels are themed
/// without needing to edit each scene. Only visuals change - all buttons, listeners,
/// animators and localization components are left intact.
/// </summary>
public static class ColorSinkOverlayTheme
{
    private static readonly Color Panel = new Color32(11, 58, 48, 255);
    private static readonly Color PanelInner = new Color32(16, 74, 60, 255);
    private static readonly Color Cream = new Color32(245, 238, 216, 255);
    private static readonly Color Mint = new Color32(96, 224, 160, 255);
    private static readonly Color Ink = new Color32(34, 28, 40, 255);
    private static readonly Color Outline = new Color32(20, 20, 24, 255);
    private static readonly Color Shadow = new Color32(74, 56, 40, 220);

    private const string Prefix = "[INTERFACE]/[UI_CANVAS]/UI_Menu/Body/";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Apply()
    {
        if (!SceneManager.GetActiveScene().name.StartsWith("ColorSink_Level")) return;

        // Settings overlay
        var panel = Find(Prefix + "Panel_Menu/GB_Panel");
        if (panel != null)
        {
            Tint(panel, Panel, 5f, -8f);
            AddOutline(panel, Mint, 4f, -5f);

            var levels = Find(Prefix + "Panel_Menu/GB_Panel/Panel_Levels");
            if (levels != null) Tint(levels, PanelInner, 0f, 0f);

            ThemeButton(Prefix + "Panel_Menu/GB_Panel/Button_Sound", Cream);
            ThemeButton(Prefix + "Panel_Menu/GB_Panel/Button_Exit_This_Game", Mint);
            ThemeButton(Prefix + "Panel_Menu/GB_Panel/Button_Close_Settings_Panel", Cream);
            ThemeButton(Prefix + "Button_Settings", Mint);

            ThemeText(Prefix + "Panel_Menu/GB_Panel/Panel_Levels/Text_Levels", Mint, 46f);
            ThemeText(Prefix + "Panel_Menu/GB_Panel/Panel_Levels/Text_Number_Levels", Cream, 44f);
        }

        // "No more levels" overlay
        var end = Find(Prefix + "Panel_NotMoreLevels");
        if (end != null)
        {
            var bg = Find(Prefix + "Panel_NotMoreLevels/BG_Panel");
            if (bg != null) { Tint(bg, Panel, 5f, -8f); AddOutline(bg, Mint, 4f, -5f); }

            ThemeButton(Prefix + "Panel_NotMoreLevels/Button_Exit_To_Menu", Mint);
            ThemeButton(Prefix + "Panel_NotMoreLevels/Button_Start_Over", Cream);
            ThemeText(Prefix + "Panel_NotMoreLevels/Text_NotMoreLevels", Mint, 46f);
        }
    }

    private static GameObject Find(string path)
    {
        return GameObject.Find(path);
    }

    private static void Tint(GameObject go, Color color, float shadowX, float shadowY)
    {
        var img = go.GetComponent<Image>();
        if (img == null) return;
        img.color = color;

        var shadow = go.GetComponent<Shadow>();
        if (shadow != null)
        {
            shadow.effectColor = Shadow;
            shadow.effectDistance = new Vector2(shadowX, shadowY);
            shadow.useGraphicAlpha = true;
        }
    }

    private static void AddOutline(GameObject go, Color color, float x, float y)
    {
        var outline = go.GetComponent<Outline>();
        if (outline == null) outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(x, y);
        outline.useGraphicAlpha = true;
    }

    private static void ThemeButton(string path, Color fill)
    {
        var go = Find(path);
        if (go == null) return;

        Tint(go, fill, 5f, -8f);
        AddOutline(go, Outline, 4f, -5f);

        // Icons are plain Images: darken them so they read on cream/mint fills.
        foreach (var icon in go.GetComponentsInChildren<Image>(true))
        {
            if (icon.gameObject == go) continue;
            icon.color = Ink;
        }
    }

    private static void ThemeText(string path, Color color, float size)
    {
        var go = Find(path);
        if (go == null) return;
        var text = go.GetComponent<TMP_Text>();
        if (text == null) return;
        text.color = color;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
    }
}
