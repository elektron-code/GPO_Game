using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffectUI : MonoBehaviour
{
    [SerializeField] private Image _effectImage;
    [SerializeField] private TextMeshProUGUI _timerText;

    private ActiveEffect _activeEffect;

    private string _defaultIconPath = "Sprites/Icons/StatusEffects/Default";
    private string _iconFolderPath = "Sprites/Icons/StatusEffects/";

    public bool IsActive => gameObject.activeSelf;

    public ActiveEffect GetActiveEffect => _activeEffect;

    public void SetEffect(ActiveEffect effect)
    {
        // Отписываемся от старого эффекта
        if (_activeEffect != null)
        {
            _activeEffect.OnTimeChanged -= UpdateTimer;
        }

        if (effect == null)
        {
            gameObject.SetActive(false);

            return;
        }
        gameObject.SetActive(true);

        _activeEffect = effect;
        
        Sprite sprite = SpriteProvider.GetSprite($"{_iconFolderPath}{effect.Effect.GetType().Name}");

        if (sprite == null )
        {
            _effectImage.sprite = SpriteProvider.GetSprite(_defaultIconPath);
        }
        else
        {
            _effectImage.sprite = sprite;
        }
        UpdateTimer(effect.RemainingTime);

        _activeEffect.OnTimeChanged += UpdateTimer;
    }

    private void UpdateTimer(float time)
    {
        if (_activeEffect == null) return;

        if (time <= 0)
        {
            _timerText.text = "00:00";
        }
        else
        {
            int totalSeconds = Mathf.CeilToInt(time);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            _timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
}
