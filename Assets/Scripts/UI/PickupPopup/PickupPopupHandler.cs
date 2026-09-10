using PrimeTween;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class PickupPopupHandler : MonoBehaviour, IPickupPopupService
{
    [Inject] private IObjectResolver _container;

    [SerializeField] private GameObject _popupPrefab;
    [SerializeField] private Transform _popupArea;

    private Dictionary<string, PickupPopup> _popups = new Dictionary<string, PickupPopup>();

    public void ShowPopup(string itemId, int amount)
    {
        if (_popups.TryGetValue(itemId, out PickupPopup createdPopup))
        {
            createdPopup.UpdateAmount(amount);
            createdPopup.CurrentSequence.Stop();
            createdPopup.GetComponent<CanvasGroup>().alpha = 1;
            createdPopup.CurrentSequence = AnimatePopup(createdPopup, itemId);
            return;
        }

        GameObject gameObj = _container.Instantiate(_popupPrefab, _popupArea);
        PickupPopup popup = gameObj.GetComponent<PickupPopup>();

        popup.SetItem(itemId, amount);
        popup.AppearSequence = AnimateAppear(popup, itemId);

        _popups.Add(itemId, popup);
    }

    private Sequence AnimatePopup(PickupPopup popup, string itemId)
    {
        CanvasGroup canvasGroup = popup.gameObject.GetComponent<CanvasGroup>();
        Sequence sequence = Sequence.Create()
            .Chain(Tween.Delay(2f))
            .Chain(Tween.Alpha(canvasGroup, 0, 1, ease: Ease.InQuad))
            .OnComplete(() =>
            {
                Destroy(popup.gameObject);
                _popups.Remove(itemId);
            },warnIfTargetDestroyed: false);

        return sequence;
    }

    private Sequence AnimateAppear(PickupPopup popup, string itemId)
    {
        return Sequence.Create()
            .Chain(Tween.Scale(popup.gameObject.transform, startValue: 0, endValue: 1, 0.2f, ease: Ease.InQuad))
            .OnComplete(() =>
            {
                popup.CurrentSequence = AnimatePopup(popup, itemId);
            });
    }
}
