using UnityEngine;
using TMPro;

/// <summary>
/// Функция для отображения информации класса item
/// </summary>
public class ShowInfo : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro;
    public Item Item;
    void Update()
    {
        textMeshPro.text = "Имя: " + Item.item_name 
            + "\nОписание: " + Item.item_description
            + "\nСтак: " + Item.stackable
            + "\nТип предмета: " + Item.type
            + "\nТип ингридиента: " + Item.ingredientType
            + "\nТипы эффектов: " + string.Join("\n", Item.effectTypes);
    }
}
