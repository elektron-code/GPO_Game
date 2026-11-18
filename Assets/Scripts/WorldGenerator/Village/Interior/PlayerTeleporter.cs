using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Переносит игрока в другую точку мира (вход в дом и выход) с затемнением экрана.
/// Камера сдвигается на то же расстояние, чтобы не «лететь» через всю карту.
/// </summary>
public class PlayerTeleporter : MonoBehaviour
{
    private const float FadeDuration = 0.2f;
    private const int FadeSortingOrder = 1000;

    private static PlayerTeleporter _instance;

    public static bool IsBusy => _instance != null && _instance._busy;

    public static PlayerTeleporter Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameObject("PlayerTeleporter").AddComponent<PlayerTeleporter>();
            }
            return _instance;
        }
    }

    private bool _busy;

    public void TeleportTo(Vector3 position)
    {
        if (_busy) return;
        StartCoroutine(Run(position));
    }

    private IEnumerator Run(Vector3 position)
    {
        var player = FindFirstObjectByType<Player>();
        if (player == null) yield break;

        _busy = true;

        Canvas canvas = ScreenOverlay.CreateCanvas("TeleportFade", FadeSortingOrder);
        Image fade = ScreenOverlay.CreateImage("Fade", canvas.transform);

        yield return Fade(fade, 0f, 1f);

        position.z = player.transform.position.z;
        Vector3 delta = position - player.transform.position;

        var body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.position = position;
        }
        player.transform.position = position;

        Camera cam = Camera.main;
        if (cam != null) cam.transform.position += delta;

        yield return Fade(fade, 1f, 0f);

        Destroy(canvas.gameObject);
        _busy = false;
    }

    private static IEnumerator Fade(Image image, float from, float to)
    {
        for (float t = 0f; t < FadeDuration; t += Time.unscaledDeltaTime)
        {
            image.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / FadeDuration));
            yield return null;
        }
        image.color = new Color(0f, 0f, 0f, to);
    }
}
