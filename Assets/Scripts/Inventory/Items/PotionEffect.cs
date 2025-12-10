/// <summary>
/// Описывает эффекты зелий.
/// </summary>
public class PotionEffect
{
    private protected string _name;
    private protected string _description;
    private protected int _duration;
    public string GetName => _name;
    public string GetDescription => _description;
    public int GetDuration => _duration;

    public PotionEffect(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }
}
