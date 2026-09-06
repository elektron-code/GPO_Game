public interface IHealable 
{
    void Heal(float amount);

    bool IsRegenerationEnabled { get; set; }

    event System.Action<float> OnHealed;
}
