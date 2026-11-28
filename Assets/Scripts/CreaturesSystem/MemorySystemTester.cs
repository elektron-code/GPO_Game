using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Тестовый компонент для проверки системы памяти существ.
/// Позволяет по кнопке создавать события между сущностями
/// и просматривать накопленное влияние воспоминаний.
/// </summary>
public class MemorySystemTester : MonoBehaviour
{
    [Header("Участники")]
    [Tooltip("Сущность, которая будет выполнять действие (Actor).")]
    [SerializeField] private Entity _actor;

    [Tooltip("Сущность, на которую направлено действие (Target).")]
    [SerializeField] private Entity _target;

    [Header("Настройки события")]
    [Tooltip("Тип создаваемого события.")]
    [SerializeField] private WorldEventType _eventType = WorldEventType.Attacked;

    [Header("Наблюдатели для проверки")]
    [Tooltip("Существа, чью память мы хотим инспектировать после события.")]
    [SerializeField] private List<Entity> _observersToInspect = new();

    // --- Публичные методы для кнопок OnGUI ---

    /// <summary>Публикует одно событие Actor -> Target.</summary>
    public void RaiseSingleEvent()
    {
        if (!ValidateParticipants())
            return;

        WorldEventSystem.RaiseEvent(
            new WorldEvent(_eventType, _actor, _target));

        Debug.Log($"[Tester] Событие {_eventType}: " +
                  $"{_actor.name} -> {_target.name}");
    }

    /// <summary>Публикует событие несколько раз подряд (проверка накопления).</summary>
    public void RaiseMultipleEvents(int count)
    {
        for (int i = 0; i < count; i++)
            RaiseSingleEvent();
    }

    /// <summary>Выводит в консоль текущее влияние воспоминаний у наблюдателей.</summary>
    public void InspectObservers()
    {
        if (_observersToInspect == null || _observersToInspect.Count == 0)
        {
            Debug.LogWarning("[Tester] Не заданы наблюдатели для инспекции.");
            return;
        }

        foreach (Entity observer in _observersToInspect)
        {
            if (observer == null)
                continue;

            CreatureMemory memory = observer.GetComponent<CreatureMemory>();
            if (memory == null)
            {
                Debug.LogWarning(
                    $"[Tester] У {observer.name} нет CreatureMemory.");
                continue;
            }

            Debug.Log($"--- Память {observer.name} (записей: {memory.Count}) ---");

            // Проверяем влияние по тегам всех известных сущностей.
            if (_actor != null)
                LogImpact(memory, observer, _actor, "Actor");
            if (_target != null)
                LogImpact(memory, observer, _target, "Target");
        }
    }

    /// <summary>Полностью очищает память у наблюдателей.</summary>
    public void ClearObserversMemory()
    {
        if (_observersToInspect == null)
            return;

        foreach (Entity observer in _observersToInspect)
        {
            if (observer == null)
                continue;

            CreatureMemory memory = observer.GetComponent<CreatureMemory>();
            memory?.Clear();
        }

        Debug.Log("[Tester] Память наблюдателей очищена.");
    }

    // --- Вспомогательные ---

    private void LogImpact(
        CreatureMemory memory,
        Entity observer,
        Entity subject,
        string role)
    {
        foreach (EntityTag tag in subject.Tags)
        {
            float impact = memory.GetRelationshipImpact(tag);
            if (!Mathf.Approximately(impact, 0f))
            {
                Debug.Log(
                    $"  {role} '{subject.name}' tag '{tag}': " +
                    $"impact = {impact:F2}");
            }
        }
    }

    private bool ValidateParticipants()
    {
        if (_actor == null || _target == null)
        {
            Debug.LogError("[Tester] Не заданы Actor и/или Target.");
            return false;
        }
        return true;
    }

    // --- ContextMenu для запуска из инспектора ---

    [ContextMenu("Raise Event (Actor -> Target)")]
    private void ContextRaiseEvent() => RaiseSingleEvent();

    [ContextMenu("Raise Event x5")]
    private void ContextRaiseEvent5() => RaiseMultipleEvents(5);

    [ContextMenu("Inspect Observers")]
    private void ContextInspect() => InspectObservers();

    [ContextMenu("Clear Observers Memory")]
    private void ContextClear() => ClearObserversMemory();

    // --- Кнопки в Play Mode ---

    private void OnGUI()
    {
        const float width = 220f;
        const float height = 30f;
        const float padding = 5f;

        GUILayout.BeginArea(new Rect(
            Screen.width - width - 10f, 10f, width, 400f));

        GUILayout.Label($"<b>Memory Tester</b>", RichLabel());

        if (GUILayout.Button($"Raise {_eventType}", GUILayout.Height(height)))
            RaiseSingleEvent();

        if (GUILayout.Button("Raise x5", GUILayout.Height(height)))
            RaiseMultipleEvents(5);

        if (GUILayout.Button("Inspect Observers", GUILayout.Height(height)))
            InspectObservers();

        if (GUILayout.Button("Clear Observers Memory", GUILayout.Height(height)))
            ClearObserversMemory();

        GUILayout.EndArea();
    }

    private static GUIStyle RichLabel()
    {
        return new GUIStyle(GUI.skin.label) { richText = true };
    }
}