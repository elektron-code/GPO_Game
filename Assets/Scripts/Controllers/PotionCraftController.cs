using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PotionCraftController : MonoBehaviour
{
    public List<string> ingredientIdSelected;
    public List<string> ingredientAttributeList;
    [SerializeField] private List<CraftRecipe> craftRecipes = new List<CraftRecipe>();
    // [SerializeField] private List<EffectRecipe> effectRecipes = new List<EffectRecipe>();
    [SerializeField] private Item[] itemResults;
    [SerializeField] private Image ItemPreview;
    [SerializeField] private string shownItemId = "";


    public void Start()
    {
        ingredientIdSelected = new List<string>() { "None", "None", "None" };
        ingredientAttributeList = new List<string>() { "None", "None", "None" };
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
        UpdateCraft();
    }

    public void UpdateCraft()
    {
        ItemPreview.enabled = false;
        ItemController itemController = GetComponent<ItemController>();

        foreach (CraftRecipe recipe in craftRecipes) // каждый рецепт
        {
            if (recipe.IfRecipeMatch(ingredientIdSelected))
            {
                ShowPreview(itemController.GetItem(recipe.resultItemId).IconPath, recipe.resultItemId);
                Debug.Log("Рецепт найден: " + recipe.recipeName);
                Debug.Log("Айди предмета: " + recipe.resultItemId);
                break;
            }
            else
            {
                DeletePreview();
            }
        }

        // здесь или showpreview менять описание
    }

    public void ShowPreview(string path, string id)
    {
        ItemPreview.sprite = Resources.Load<Sprite>(path);
        ItemPreview.enabled = true;
        shownItemId = id;
    }
    public void DeletePreview()
    {
        ItemPreview.enabled = false;
        shownItemId = "";
    }

    public bool ItemsInInventoryCheck()  // todo переделать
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

    public string GetItemId(int slotId)
    {
        return ingredientIdSelected[slotId];
    }

    public string GetAttribute(int slotId)
    {
        return ingredientAttributeList[slotId];
    }

    public void CreatePotion()
    {
        Debug.Log("Есть ли все выбранные ингредиенты в инвентаре?");  // todo
        if (ItemsInInventoryCheck())
        {
            Debug.Log("Все найдено");
            InventoryController inventoryController = GetComponent<InventoryController>();
            inventoryController.AddItemToInventory(shownItemId);

            // ItemController itemController = GetComponent<ItemController>();
            // string potionId = "potion_" + itemController.GetLastPotionId() + 1;



            // foreach (EffectRecipe recipe in effectRecipes)   // это не в иф
            // {
            //     if (recipe.IfRecipeMatch(ingredientIdSelected))
            //     {
            //             // test
            //             string description = "No description yet";
            //             string path = "Sprites/Icons/Items/Resources/Wood";

            //         PotionEffect potionEffect = new PotionEffect(recipe.recipeName, recipe.description, recipe.baseDuration);
            //         Potion potion = new Potion(potionId, name, description, path, true, potionEffect);
            //         itemController.SavePotionToJson(potion);

            //         Debug.Log("Рецепт найден: " + potionEffect.GetName);
            //     }
            //     else
            //     {
            //         Debug.Log("No effects found");
            //     }
            // }
        }
        else
        {
            Debug.Log("Не все предметы присутствуют в инвентаре");
        }
        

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