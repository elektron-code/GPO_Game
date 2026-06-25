/// <summary>
/// Интерфейс для управления предметом на курсоре.
/// </summary>
public interface IInventoryCursor
{
    bool HasItem();
    string GetItemId();
    int GetAmount();
    void SetCursorItem(string itemId, int amount);
    void ClearCursor();
}