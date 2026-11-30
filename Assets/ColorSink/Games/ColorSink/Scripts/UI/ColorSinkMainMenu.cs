using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Runtime-built main menu for Color Sink 3D.
/// Visual language follows the provided reference: deep green gradient backdrop with faint
/// geometric shapes, chunky cream/mint buttons, a goofy bird mascot and stacked polaroid cards.
/// </summary>
public class ColorSinkMainMenu : MonoBehaviour
{
    private const float RefW = 720f;
    private const float RefH = 1280f;
    private const int LevelCount = 30;

    private static readonly Color Cream = new Color32(245, 238, 216, 255);
    private static readonly Color Mint = new Color32(96, 224, 160, 255);
    private static readonly Color Ink = new Color32(30, 26, 34, 255);
    private static readonly Color Outline = new Color32(20, 20, 24, 255);
    private static readonly Color Shadow = new Color32(74, 56, 40, 255);
    private static readonly Color Lavender = new Color32(150, 132, 186, 255);

    private RectTransform _canvasRoot;
    private RectTransform _bgRoot;
    private RectTransform _content;
    private GameObject _levelPanel;
    private Sprite _round;
    private Sprite _circle;

    private void Awake()
    {
        BuildSprites();
        BuildCanvas();
        BuildBackground();
        BuildMascot();
        BuildMainButtons();
        BuildPolaroids();
        BuildFooter();
        BuildLevelPanel();
    }

    // ------------------------------------------------------------------ sprites

    private void BuildSprites()
    {
        _round = MakeRoundedSprite(64, 20);
        _circle = MakeCircleSprite(64);
    }

    private static Sprite MakeRoundedSprite(int size, float radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Rounded" };
        var px = new Color32[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - (half - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - (half - radius), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                byte a = (byte)(Mathf.Clamp01(radius - d + 0.5f) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        var border = new Vector4(radius, radius, radius, radius);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }

    private static Sprite MakeCircleSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Circle" };
        var px = new Color32[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                byte a = (byte)(Mathf.Clamp01(half - d) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    // ------------------------------------------------------------------ canvas

    private void BuildCanvas()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(transform, false);
        }

        var canvasGo = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(RefW, RefH);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        // Portrait: Expand keeps the whole 720x1280 design visible on tall Android
        // screens (18:9 / 19.5:9 / 20:9) instead of cropping the sides.
        // Landscape editor: fit the height so the menu stays a comfortable size.
        if ((float)Screen.width / Mathf.Max(1f, Screen.height) < 1f)
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        else
            scaler.matchWidthOrHeight = 1f;
        _canvasRoot = canvasGo.GetComponent<RectTransform>();
        // Background container is created first so it always renders behind the menu content.
        _bgRoot = Stretch("Background", _canvasRoot);

        var contentGo = new GameObject("Content", typeof(RectTransform));
        _content = contentGo.GetComponent<RectTransform>();
        _content.SetParent(canvasGo.transform, false);
        _content.anchorMin = _content.anchorMax = new Vector2(0.5f, 0.5f);
        _content.sizeDelta = new Vector2(RefW, RefH);
        _content.anchoredPosition = Vector2.zero;

        var fitter = contentGo.AddComponent<PortraitSafeArea>();
        fitter.target = _content;
        fitter.designSize = new Vector2(RefW, RefH);
    }

    private RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size, float rot = 0f)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.sizeDelta = size;
        r.anchoredPosition = pos;
        r.localRotation = Quaternion.Euler(0f, 0f, rot);
        return r;
    }

    private static RectTransform Stretch(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        return r;
    }

    private Image MakeImage(string name, Transform parent, Vector2 pos, Vector2 size, Color color, Sprite sprite = null, float rot = 0f)
    {
        var r = Rect(name, parent, pos, size, rot);
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = sprite ?? _round;
        img.type = sprite == null || sprite == _round ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private TextMeshProUGUI Text(string name, Transform parent, Vector2 pos, Vector2 size, string value,
        int fontSize, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, float rot = 0f)
    {
        var r = Rect(name, parent, pos, size, rot);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.fontStyle = FontStyles.Bold;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        return t;
    }

    private Button MakeButton(string name, Transform parent, Vector2 pos, Vector2 size, string label,
        Color fill, Color textColor, Action onClick, float rot = 0f, int fontSize = 42)
    {
        MakeImage(name + "Shadow", parent, pos + new Vector2(5f, -8f), size, Shadow, _round, rot);
        var img = MakeImage(name, parent, pos, size, fill, _round, rot);
        img.raycastTarget = true;

        var outline = img.gameObject.AddComponent<Outline>();
        outline.effectColor = Outline;
        outline.effectDistance = new Vector2(4f, -5f);
        outline.useGraphicAlpha = true;

        var button = img.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
        colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        colors.selectedColor = Color.white;
        colors.colorMultiplier = 1f;
        button.colors = colors;
        if (onClick != null)
            button.onClick.AddListener(() => onClick());

        Text(name + "Label", img.transform, Vector2.zero, size - new Vector2(16f, 8f), label, fontSize, textColor);
        return button;
    }

    // ------------------------------------------------------------------ background

    private void BuildBackground()
    {
        const int w = 360, h = 640;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false) { name = "MenuBackdrop", wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[w * h];

        var top = new Color32(11, 58, 48, 255);
        var bottom = new Color32(4, 12, 12, 255);
        for (int y = 0; y < h; y++)
        {
            float t = y / (float)(h - 1);
            Color c = Color.Lerp(bottom, top, Mathf.Pow(t, 0.85f));
            for (int x = 0; x < w; x++)
            {
                float dx = x / (float)w - 0.42f;
                float dy = y / (float)h - 0.58f;
                float glow = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) * 2.1f);
                c = Color.Lerp(c, new Color(0.05f, 0.42f, 0.33f), glow * 0.55f);
                px[y * w + x] = c;
            }
        }

        var faint = new Color32(120, 220, 175, 26);
        DrawPlus(px, w, h, 34, 560, 26, 4, faint);
        DrawPlus(px, w, h, 214, 522, 34, 5, faint);
        DrawPlus(px, w, h, 28, 300, 22, 4, faint);
        DrawRing(px, w, h, 330, 530, 72, 6, faint);
        DrawRing(px, w, h, 18, 122, 60, 6, faint);
        DrawSquare(px, w, h, 150, 600, 40, 5, faint);
        DrawSquare(px, w, h, 292, 250, 30, 4, faint);
        DrawTriangle(px, w, h, 334, 150, 62, faint);

        tex.SetPixels32(px);
        tex.Apply();

        // Stretch across the whole canvas so wide editor views never reveal the 3D scene.
        var r = Stretch("Backdrop", _bgRoot);
        var raw = r.gameObject.AddComponent<RawImage>();
        raw.texture = tex;
        raw.raycastTarget = false;

        // soft vignette anchored to the bottom edge of the screen
        var fade = Stretch("BottomFade", _bgRoot);
        fade.anchorMax = new Vector2(1f, 0.18f);
        var fadeImg = fade.gameObject.AddComponent<Image>();
        fadeImg.color = new Color(0f, 0f, 0f, 0.45f);
        fadeImg.raycastTarget = false;
    }

    private static void Plot(Color32[] px, int w, int h, int x, int y, Color32 c)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return;
        int i = y * w + x;
        float a = c.a / 255f;
        px[i] = new Color32(
            (byte)(px[i].r * (1f - a) + c.r * a),
            (byte)(px[i].g * (1f - a) + c.g * a),
            (byte)(px[i].b * (1f - a) + c.b * a),
            255);
    }

    private static void DrawPlus(Color32[] px, int w, int h, int cx, int cy, int len, int thick, Color32 c)
    {
        for (int y = cy - len; y <= cy + len; y++)
            for (int x = cx - thick; x <= cx + thick; x++) Plot(px, w, h, x, y, c);
        for (int x = cx - len; x <= cx + len; x++)
            for (int y = cy - thick; y <= cy + thick; y++) Plot(px, w, h, x, y, c);
    }

    private static void DrawRing(Color32[] px, int w, int h, int cx, int cy, int radius, int thick, Color32 c)
    {
        for (int y = cy - radius - thick; y <= cy + radius + thick; y++)
            for (int x = cx - radius - thick; x <= cx + radius + thick; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                if (Mathf.Abs(d - radius) <= thick) Plot(px, w, h, x, y, c);
            }
    }

    private static void DrawSquare(Color32[] px, int w, int h, int cx, int cy, int half, int thick, Color32 c)
    {
        for (int i = -half; i <= half; i++)
        {
            for (int t = -thick; t <= thick; t++)
            {
                Plot(px, w, h, cx + i, cy + half + t, c);
                Plot(px, w, h, cx + i, cy - half + t, c);
                Plot(px, w, h, cx + half + t, cy + i, c);
                Plot(px, w, h, cx - half + t, cy + i, c);
            }
        }
    }

    private static void DrawTriangle(Color32[] px, int w, int h, int cx, int cy, int half, Color32 c)
    {
        var a = new Vector2(cx, cy + half);
        var b = new Vector2(cx - half, cy - half);
        var d = new Vector2(cx + half, cy - half);
        for (int y = cy - half; y <= cy + half; y++)
            for (int x = cx - half; x <= cx + half; x++)
            {
                var p = new Vector2(x, y);
                if (DistToSegment(p, a, b) < 3f || DistToSegment(p, b, d) < 3f || DistToSegment(p, d, a) < 3f)
                    Plot(px, w, h, x, y, c);
            }
    }

    private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 0.0001f));
        return Vector2.Distance(p, a + ab * t);
    }

    // ------------------------------------------------------------------ mascot

    private void BuildMascot()
    {
        var root = Rect("Mascot", _content, new Vector2(-168f, 296f), new Vector2(240f, 300f));

        MakeImage("Wing", root, new Vector2(-78f, -42f), new Vector2(48f, 100f), Color.white, _round, -18f);
        MakeImage("Body", root, new Vector2(0f, -52f), new Vector2(158f, 150f), Color.white, _round);
        MakeImage("Chest", root, new Vector2(0f, -74f), new Vector2(112f, 76f), Lavender, _round);
        MakeImage("Head", root, new Vector2(0f, 58f), new Vector2(132f, 126f), Color.white, _round, -4f);
        MakeImage("Beak", root, new Vector2(0f, 38f), new Vector2(78f, 52f), new Color32(248, 160, 58, 255), _round);
        MakeImage("BeakShade", root, new Vector2(0f, 26f), new Vector2(70f, 18f), new Color32(226, 126, 40, 255), _round);

        MakeImage("EyeL", root, new Vector2(-35f, 86f), new Vector2(42f, 46f), Color.white, _circle);
        MakeImage("EyeR", root, new Vector2(35f, 86f), new Vector2(42f, 46f), Color.white, _circle);
        MakeImage("PupilL", root, new Vector2(-26f, 86f), new Vector2(17f, 21f), Ink, _circle);
        MakeImage("PupilR", root, new Vector2(44f, 86f), new Vector2(17f, 21f), Ink, _circle);
        MakeImage("BrowL", root, new Vector2(-34f, 112f), new Vector2(48f, 9f), Ink, _round, -8f);
        MakeImage("BrowR", root, new Vector2(34f, 112f), new Vector2(48f, 9f), Ink, _round, 8f);

        Text("MascotTag", _content, new Vector2(-168f, 138f), new Vector2(240f, 40f),
            "READY, SET, SWALLOW!", 22, new Color32(160, 240, 200, 255));
    }

    // ------------------------------------------------------------------ main buttons

    private void BuildMainButtons()
    {
        Text("Title", _content, new Vector2(0f, 566f), new Vector2(660f, 84f),
            "COLOR SINK 3D", 68, Mint);

        MakeButton("PlayButton", _content, new Vector2(-112f, 62f), new Vector2(340f, 84f),
            "PLAY", Cream, Ink, Play, 0f, 46);
        MakeButton("LevelsButton", _content, new Vector2(-112f, -46f), new Vector2(340f, 84f),
            "LEVEL SELECT", Mint, Color.white, OpenLevels, 0f, 40);
        MakeButton("QuitButton", _content, new Vector2(-112f, -154f), new Vector2(340f, 84f),
            "QUIT", Cream, Ink, Quit, 0f, 46);
    }

    // ------------------------------------------------------------------ polaroids

    private void BuildPolaroids()
    {
        CreatePolaroid(new Vector2(192f, 356f), 12f, "SWALLOW", new Color32(96, 72, 168, 255), new Color32(48, 34, 96, 255), false, 0.82f);
        CreatePolaroid(new Vector2(202f, 92f), -7f, "COLOR SINK", new Color32(72, 168, 152, 255), new Color32(20, 86, 92, 255), true, 1f);
        CreatePolaroid(new Vector2(178f, -204f), 9f, "30 LEVELS", new Color32(196, 104, 142, 255), new Color32(96, 44, 88, 255), false, 0.86f);

        MakeImage("ArrowTop", _content, new Vector2(74f, 470f), new Vector2(26f, 26f), Color.white, _round, 45f);
        MakeImage("ArrowBottom", _content, new Vector2(92f, -310f), new Vector2(26f, 26f), Color.white, _round, 45f);
    }

    private void CreatePolaroid(Vector2 pos, float rot, string caption, Color photoTop, Color photoBottom,
        bool pin, float scale)
    {
        var root = Rect("Polaroid_" + caption, _content, pos, new Vector2(210f * scale, 268f * scale), rot);
        root.localScale = Vector3.one * scale;

        MakeImage("Card", root, Vector2.zero, new Vector2(210f, 268f), new Color32(250, 249, 244, 255), _round);
        var photo = MakeImage("Photo", root, new Vector2(0f, 32f), new Vector2(178f, 172f), photoTop, _round);
        photo.type = Image.Type.Sliced;

        MakeImage("PhotoShade", root, new Vector2(0f, -8f), new Vector2(178f, 84f), photoBottom, _round);
        // simple "characters" in the photo
        MakeImage("Char1", root, new Vector2(-48f, 46f), new Vector2(48f, 62f), new Color32(238, 226, 210, 255), _round, -8f);
        MakeImage("Char2", root, new Vector2(0f, 58f), new Vector2(52f, 68f), Color.white, _round, 4f);
        MakeImage("Char3", root, new Vector2(50f, 44f), new Vector2(46f, 58f), new Color32(210, 198, 226, 255), _round, 10f);
        MakeImage("Hole", root, new Vector2(0f, -30f), new Vector2(86f, 34f), new Color32(12, 12, 20, 210), _round);

        Text("Caption", root, new Vector2(0f, -104f), new Vector2(196f, 44f), caption, 26, new Color32(64, 48, 118, 255));

        if (pin)
            MakeImage("Pin", root, new Vector2(104f, 134f), new Vector2(34f, 34f), new Color32(178, 92, 236, 255), _circle);
    }

    private void BuildFooter()
    {
        Text("Footer", _content, new Vector2(0f, -566f), new Vector2(640f, 54f),
            "COLOR SINK 3D  •  TOYBOX ARCADE", 26, new Color32(120, 232, 176, 255));
        Text("FooterSub", _content, new Vector2(0f, -602f), new Vector2(640f, 36f),
            "30 LEVELS  •  MATCH THE COLORS", 19, new Color32(120, 170, 150, 255));
    }

    // ------------------------------------------------------------------ level select

    private void BuildLevelPanel()
    {
        var r = Rect("LevelPanel", _content, Vector2.zero, new Vector2(RefW, RefH));
        var dim = r.gameObject.AddComponent<Image>();
        dim.sprite = _round;
        dim.type = Image.Type.Sliced;
        dim.color = new Color(0.02f, 0.06f, 0.05f, 0.94f);
        dim.raycastTarget = true;

        Text("LevelsTitle", r, new Vector2(0f, 518f), new Vector2(640f, 80f), "SELECT LEVEL", 62, Mint);
        Text("LevelsSub", r, new Vector2(0f, 462f), new Vector2(640f, 44f), "COLOR SINK 3D", 24,
            new Color32(150, 200, 175, 255));

        int current = CurrentLevel();
        float cell = 112f, gap = 10f;
        for (int i = 0; i < LevelCount; i++)
        {
            int col = i % 5;
            int row = i / 5;
            float x = -((4 * (cell + gap)) * 0.5f) + col * (cell + gap);
            float y = 372f - row * (cell + gap);
            bool isCurrent = i == current;
            int level = i;
            MakeButton("Level_" + i, r, new Vector2(x, y), new Vector2(cell, cell),
                (i + 1).ToString("00"), isCurrent ? Mint : Cream, isCurrent ? Color.white : Ink,
                () => LoadLevel(level), 0f, 38);
        }

        MakeButton("CloseLevels", r, new Vector2(0f, -562f), new Vector2(280f, 78f),
            "CLOSE", Cream, Ink, CloseLevels, 0f, 38);

        _levelPanel = r.gameObject;
        _levelPanel.SetActive(false);
    }

    // ------------------------------------------------------------------ navigation

    private static int CurrentLevel()
    {
        int level = 0;
        if (SavePlayerPrefs.Instance != null)
            level = SavePlayerPrefs.Instance.LoadInt(Dictionary.nameSaveLevelColorHole, 0);
        return Mathf.Clamp(level, 0, LevelCount - 1);
    }

    private static void Click()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClip(Dictionary.nameAudioClipClick);
    }

    private void Play()
    {
        Click();
        LoadLevel(CurrentLevel());
    }

    private void OpenLevels()
    {
        Click();
        _levelPanel.SetActive(true);
    }

    private void CloseLevels()
    {
        Click();
        _levelPanel.SetActive(false);
    }

    private static void LoadLevel(int index)
    {
        Click();
        Time.timeScale = 1f;
        SceneManager.LoadScene(Dictionary.nameSceneColorHole + index.ToString());
    }

    private void Quit()
    {
        Click();
        Application.Quit();
    }
}
