using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class PotionCraftController : MonoBehaviour
{
    public List<string> ingredientIdSelected;
    [SerializeField] private List<CraftRecipe> recipes = new List<CraftRecipe>();
    [SerializeField] private Item[] itemResults;
    [SerializeField] private Image ItemPreview;

    public void Start()
    {
        ingredientIdSelected = new List<string>() { "None", "None", "None" };
    }

    public void SelectIngredient(string itemId, int slotId)
    {
        string oldItem = ingredientIdSelected[slotId];
        if (oldItem != itemId)
        {
            ingredientIdSelected[slotId] = itemId;
        }
        else
        {
            Debug.Log("Предмет тот же самый, замена не требуется");
        }

        UpdateCraft();
    }
    public void DeleteIngredient(int slotId)
    {
        ingredientIdSelected[slotId] = "None";
    }

    public void UpdateCraft()
    {
        ItemPreview.enabled = false;
        ItemController itemController = GetComponent<ItemController>();

        foreach (CraftRecipe recipe in recipes) // каждый рецепт
        {
            if (recipe.IfRecipeMatch(ingredientIdSelected))
            {
                ShowPreview(itemController.GetItem(recipe.resultItemId));

                Debug.Log("Рецепт найден:");
            }
            else
            {
                DeletePreview();
            }
        }    

        // здесь или showpreview менять описание
    }

    public void ShowPreview(Item item)
    {
        ItemPreview.sprite = Resources.Load<Sprite>(item.IconPath);
        ItemPreview.enabled = true;
    }
    public void DeletePreview()
    {
        ItemPreview.enabled = false;
    }

    public void CreatePotion()  // TODO нет подвязки под кнопку
    {
        Debug.Log("Есть ли все выбранные ингредиенты в инвентаре?");
        Debug.Log(ItemsInInventoryCheck());
        if (ItemsInInventoryCheck())
        {
            // убрать ресурсы
            // добавить экземпляр зелья с определенным эффектом
        }
        else
        {
            Debug.Log("Не все предметы присутствуют в инвентаре"); // TODO может в виде уведомления сделать позже?
        }
        

    }

    public bool ItemsInInventoryCheck()
    {
        int counter = 0;
        foreach (string selectedItem in ingredientIdSelected)
        {
            if (selectedItem == "None")
            {
                counter++;
            }
            else
            {
                InventoryController inventoryController = GetComponent<InventoryController>();
                if (inventoryController.CheckItem(selectedItem))
                {
                    counter++;
                }
            }
        }

        if (counter == 3) return true;
        else return false;
    }






    // public void SetBaseIngredient(string baseIngredient)
    // {
    //     _baseIngredient = baseIngredient;
    //     PotionStat.SetPotionType(baseIngredient);
    // }

    // public string GetBaseIngredient()
    // {
    //     return _baseIngredient;
    // }

    // public void SetFirstIngredient(string firstIngredient)
    // {
    //     _firstIngredient = firstIngredient;
    //     PotionStat.SetStatus(firstIngredient);
    // }

    // public string GetFirstIngredient()
    // {
    //     return _firstIngredient;
    // }

    // public void SetSecondIngredient(string secondIngredient)
    // {
    //     _secondIngredient = secondIngredient;
    //     PotionStat.SetStatusAdditional(secondIngredient);
    // }

    // public string GetSecondIngredient()
    // {
    //     return _secondIngredient;
    // }
}