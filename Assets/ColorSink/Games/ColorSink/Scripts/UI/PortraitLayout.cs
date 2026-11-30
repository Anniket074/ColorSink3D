using UnityEngine;

/// <summary>
/// Keeps a fixed-design RectTransform inside the Android safe area and scales it to fit.
/// Used by the Color Sink main menu (ScreenSpaceOverlay canvas).
/// </summary>
public class PortraitSafeArea : MonoBehaviour
{
    public RectTransform target;
    public Vector2 designSize = new Vector2(720f, 1280f);

    private Canvas _canvas;

    private void LateUpdate()
    {
        Apply();
    }

    public void Apply()
    {
        if (target == null) return;
        if (_canvas == null) _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null) return;

        float scale = _canvas.scaleFactor;
        if (scale <= 0f) scale = 1f;

        Rect safe = Screen.safeArea;
        if (safe.width <= 0f || safe.height <= 0f) return;

        float canvasW = Screen.width / scale;
        float canvasH = Screen.height / scale;
        float safeW = safe.width / scale;
        float safeH = safe.height / scale;

        float fit = Mathf.Min(safeW / designSize.x, safeH / designSize.y, 1f);
        target.localScale = Vector3.one * fit;

        Vector2 safeCenter = new Vector2(
            safe.center.x / scale - canvasW * 0.5f,
            safe.center.y / scale - canvasH * 0.5f);
        target.anchoredPosition = safeCenter;
    }
}
