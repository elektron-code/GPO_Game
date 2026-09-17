using UnityEngine;

public interface IPotionDataGenerator
{
    string GenerateId(StatusEffect effect);
    string GenerateName(StatusEffect effect);
    string GenerateDescription(StatusEffect effect);
    Color GenerateColor(StatusEffect effect);
    string GetIconPath(StatusEffect effect);
}