using System.Collections.Generic;

public interface IStatusEffectFactory
{
    StatusEffect CreateEffect(string className, float basePower);
    CompositeEffect CreateCompositeEffect(float duration, float power, float basePower, StatusEffectLevel level, List<StatusEffect> effects);
}