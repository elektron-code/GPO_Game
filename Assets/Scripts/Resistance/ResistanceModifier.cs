/// <summary>
/// Модификатор сопротивления к типу урона.
/// </summary>
public class ResistanceModifier
{
    public string SourceId { get; private set; }
    public DamageType Type { get; private set; }
    public float Value { get; private set; }
    public float RemainingTime { get; private set; }
    public bool IsPermanent => RemainingTime < 0f;
    public bool IsExpired => RemainingTime == 0f;

    public ResistanceModifier(string sourceId, DamageType type, float value, float duration = -1f)
    {
        SourceId = sourceId;
        Type = type;
        Value = value;
        RemainingTime = duration;
    }

    public void Update(float deltaTime)
    {
        if (IsPermanent || IsExpired) return;

        RemainingTime -= deltaTime;
        if (RemainingTime < 0f) RemainingTime = 0f;
    }
}