using UnityEngine;

public class PotionCraftController : MonoBehaviour
{
    private bool _isPotionPreviewEnabled = false;

    private string baseIngredient = null;
    private string firstIngredient = null;
    private string secondIngredient = null;

    public ContextMenuItem[] ItemOnList;
    public CraftSlotController[] CraftSlot;
    public GameObject PotionSlot;

    public void Start()
    {
        ItemOnList[0].SetItemStatus("Water");
        ItemOnList[1].SetItemStatus("Oil");
        ItemOnList[2].SetItemStatus("Grass");
        ItemOnList[3].SetItemStatus("Moss");
    }





    public void SetPotionPreview(bool isPotionPreviewEnabled)
    {
        _isPotionPreviewEnabled = isPotionPreviewEnabled;
    }

    public bool CheckAllIngredients()
    {
        if ((baseIngredient != null) && (firstIngredient != null) && (secondIngredient != null))
        {
            _isPotionPreviewEnabled = true;
            return true;
        }
        else
        {
            _isPotionPreviewEnabled = false;
            return false;
        }
    }

    public void SlotCheck(int slotIndex)
    {
        if (CraftSlot[slotIndex].CompareTag("BaseSlot"))
        {
            return;

        }
        else if (true)
        {
            return;
        }
    }
}
