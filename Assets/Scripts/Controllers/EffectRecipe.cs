using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using System.Runtime.InteropServices.WindowsRuntime;

[System.Serializable]
public class EffectRecipe
{
    [SerializeField] public string recipeName;
    [SerializeField] public string description;
    [SerializeField] public int baseDuration;
    [SerializeField] public List<string> requiredItemsId = new List<string>(); // Массив из 3 элементов


    // ручка для будущего обновления из бд (TODO)
    public bool CreateRecipe(string itemId1, string itemId2, string itemId3)
    {
        requiredItemsId.Add(itemId1);
        requiredItemsId.Add(itemId2);
        requiredItemsId.Add(itemId3);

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