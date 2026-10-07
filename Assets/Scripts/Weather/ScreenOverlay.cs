using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Создаёт полноэкранные цветные наложения (затемнение ночью, туман, вспышки молний).
/// </summary>
public static class ScreenOverlay
{
    /// <summary>
    /// Создаёт Canvas поверх сцены. sortingOrder меньше, чем у игрового UI, чтобы не затемнять интерфейс.
    /// </summary>
    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        var canvasGO = new GameObject(name, typeof(Canvas));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        return canvas;
    }

    /// <summary>
    /// Создаёт прозрачную картинку на весь экран, не перехватывающую клики.
    /// </summary>
    public static Image CreateImage(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = go.GetComponent<Image>();
        image.color = Color.clear;
        image.raycastTarget = false;
        return image;
    }
}
