using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestsInteractionUI : MonoBehaviour
{
    public TMP_Text QuestDescription1;

    public void AcceptClicked()
    {
        QuestDescription1.text = "ABOBA";
    }
}
