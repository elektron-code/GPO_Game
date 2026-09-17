public interface IItemCatalog
{
    Item GetItem(string id);
    void AddNewPotion(Potion potion);
}