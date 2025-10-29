using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TooltipController : MonoBehaviour
{
    [SerializeField] private GameObject _tooltip;

    [SerializeField] private TextMeshProUGUI _itemNameText;

    private Coroutine followCursorCoroutine;

    public static TooltipController Instance; 

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }
    }

    private System.Collections.IEnumerator FollowCursor()
    {
        while (_tooltip.activeInHierarchy)
        {
            _tooltip.transform.position = (Vector2)Input.mousePosition;
            yield return null; // Ждем следующий кадр
        }
    }

    public void ShowTooltip(Item item)
    {
        if (item == null) return;

        _itemNameText.text = item.Name;

        _tooltip.SetActive(true);

        // Запускаем корутину для следования за курсором
        if (followCursorCoroutine != null)
            StopCoroutine(followCursorCoroutine);
        followCursorCoroutine = StartCoroutine(FollowCursor());
    }

    public void HideTooltip()
    {
        _tooltip.SetActive(false);
    }
}
