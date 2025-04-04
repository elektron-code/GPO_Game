using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Food Item", menuName = "Inventory/Items/New Food Item")]
public class FoodItem : ItemScriiptableObject
{
    public float HealthAmount;

    private void Start()
    {
        ItemType = ItemType.Food;
    }
}
