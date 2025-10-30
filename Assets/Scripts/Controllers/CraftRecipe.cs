using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using System.Runtime.InteropServices.WindowsRuntime;

[System.Serializable]
public class CraftRecipe
{
    [SerializeField] public string recipeName;
    [SerializeField] public List<string> requiredItemsId = new List<string>(); // Массив из 3 элементов
    [SerializeField] public string resultItemId;
    [SerializeField] public int resultAmount;





    // ручка для будущего обновления из бд (TODO)
    public bool CreateRecipe(string itemId1, string itemId2, string itemId3, string result, int amount)
    {
        requiredItemsId.Add(itemId1);
        requiredItemsId.Add(itemId2);
        requiredItemsId.Add(itemId3);
        resultItemId = result;
        resultAmount = amount;

        return true;
    }

    public bool IfRecipeMatch(List<string> ingredientIdSelected)
    {
        if (new HashSet<string>(requiredItemsId).SetEquals(ingredientIdSelected))
        {
            return true;
        }
        return false;

    }
}