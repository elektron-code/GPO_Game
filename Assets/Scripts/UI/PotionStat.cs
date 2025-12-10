using TMPro;
using UnityEngine;

public class PotionStat : MonoBehaviour
{
    [SerializeField] private string _potionName = "Зелье Здоровья";  // Заглушка (должен зависеть от базового ингр.)
    [SerializeField] private string _status = "";                    // Зависит от первого ингр.
    [SerializeField] private string _statusAdditional = "";          // Зависит от второго ингр., необязательный
    [SerializeField] private string _potionType = "";                // !!TODO: переделать под енумератор

    [SerializeField] private bool _isPotionShowed = false;

    public void Start()
    {
        UpdateStatText();
    }

    public void UpdateStatText()
    {
        TMP_Text tmpText = GetComponentInChildren<TMP_Text>();
        tmpText.text = $"Potion name: {_potionName}\n" +  // TODO брать потом из таблицы мб 
            $"Potion type: {_potionType}\n" +
            $"Status: {_status}\n" +
            $"Additional status {_statusAdditional} \n" +
            $"Is potion showed: {_isPotionShowed} \n"; // TODO сделать обновление
    }

    public void SetStats(string potionName, string status, string statusAdd, string potionType, bool PotionShow)
    {
        SetPotionName(potionName);
        SetStatus(status);
        SetStatusAdditional(statusAdd);
        SetPotionType(potionType);

        SetIfPotionShow(PotionShow);
    }

    public void SetPotionName(string potionName)
    {
        _potionName = potionName;
    }

    public void SetStatus(string firstStatus)
    {
        _status = firstStatus;
    }

    public void SetStatusAdditional(string secondStatus)
    {
        _statusAdditional = secondStatus;
    }

    public void SetPotionType(string potionType)
    {
        _potionType = potionType;
    }

    public void SetIfPotionShow(bool potionStatus)
    {
        _isPotionShowed = potionStatus;
    }
}
