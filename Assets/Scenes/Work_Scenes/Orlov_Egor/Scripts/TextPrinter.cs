using TMPro;
using UnityEngine;
using System.Collections;

public class TextPrinter : MonoBehaviour
{
    [Header("Настройки по умолчанию")]
    [Tooltip("Скорость вывода (задержка между символами в секундах)")]
    [SerializeField] private float defaultSpeed = 0.05f;
    [SerializeField] private float speed = -1f;

    [Tooltip("Очищать текст перед началом новой печати?")]
    [SerializeField] private bool clearBeforePrint = true;

    

    private TMP_Text textComponent;
    private Coroutine printingCoroutine;

    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
        if (textComponent == null)
        {
            Debug.LogError("TextPrinter: на объекте отсутствует компонент TMP_Text!");
            enabled = false;
        }
    }

    public void DisplayText(string message)
    {
        if (textComponent == null) return;
        
        if (printingCoroutine != null)
            StopCoroutine(printingCoroutine);

        if (clearBeforePrint)
            textComponent.text = "";

        float actualSpeed = (speed > 0) ? speed : defaultSpeed;

        
        printingCoroutine = StartCoroutine(PrintCharacters(message, actualSpeed));
    }

    private IEnumerator PrintCharacters(string message, float speed)
    {
        
        string currentText = textComponent.text;
        string remainingMessage = message;

        for (int i = 0; i < message.Length; i++)
        {
            textComponent.text += message[i];
            yield return new WaitForSeconds(speed);
        }

        printingCoroutine = null;
    }

    public void DisplayImmediate(string message)
    {
        if (textComponent != null)
        {
            if (printingCoroutine != null)
                StopCoroutine(printingCoroutine);
            textComponent.text = message;
            printingCoroutine = null;
        }
    }

    public void StopAndClear()
    {
        if (printingCoroutine != null)
            StopCoroutine(printingCoroutine);
        if (textComponent != null)
            textComponent.text = "";
        printingCoroutine = null;
    }
}
