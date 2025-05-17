using UnityEngine;
using UnityEngine.EventSystems;

public class CraftSlotController : MonoBehaviour, IPointerEnterHandler
{    public void OnPointerEnter(PointerEventData eventData)
    {
        /// Здесь нужна часть кода, которая отбирала бы для списка в контекстном меню
        /// только соответствующие айтему (только база или ингредиенты)
        return;
    }
}   
