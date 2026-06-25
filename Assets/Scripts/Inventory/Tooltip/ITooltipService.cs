/// <summary>
/// Сервис для отображения подсказок над предметами.
/// </summary>
public interface ITooltipService
{
    void ShowTooltip(Item item);
    void HideTooltip();
}