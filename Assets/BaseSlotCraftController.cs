using UnityEngine;
using UnityEngine.EventSystems;

public class BaseSlotCraftController : RBContextMenuController, IPointerEnterHandler
{
    //private status

    public void OnPointerEnter(PointerEventData eventData)
    {
        /// Здесь нужна часть кода, которая отбирала бы для списка в контекстном меню
        /// только соответствующие айтему (только база или ингредиенты)
        return;
    }


}
