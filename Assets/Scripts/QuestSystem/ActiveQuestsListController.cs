using System.Globalization;
using UnityEngine;

public class ActiveQuestsListController : MonoBehaviour
{
    private string _activeQuestsListActionName = "ToggleActiveQuestsList";

    private bool _isListOpen = false;

    [SerializeField] private GameObject ListCanvas;

    public bool IsListOpen { get { return _isListOpen; } }

    private void Start()
    {
        ListCanvas.SetActive(false);
    }


}
