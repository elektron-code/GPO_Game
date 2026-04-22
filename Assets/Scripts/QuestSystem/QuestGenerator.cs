using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static QuestDataStorage;

/// <summary>
/// Создает квесты
/// </summary>
public class QuestGenerator : MonoBehaviour
{
    [SerializeField] private int minSteps = 2;
    [SerializeField] private int maxSteps = 4;
    [SerializeField] private bool useRules = true; // Включить/выключить правила для A/B теста

    [Header("Настройки ReachQuest")]
    public float reachMinDistance = 0.005f;
    public float reachMaxDistance = 0.005f;

    [Header("Префаб точки")]
    public GameObject reachPointPrefab;

    public RuleBasedAtom[] allAtoms;

    public List<EnemySO> enemies;

    private void Start()
    {

    }

    /// <summary>
    /// Создает новый квест на сбор предметов со случайными параметрами
    /// </summary>
    public CollectQuest GenerateCollectQuest()
    {
        CollectQuest quest = ScriptableObject.CreateInstance<CollectQuest>();

        // Базовая настройка квеста
        quest.QuestType = QuestType.Collect;
        quest.QuestID = GenerateQuestID(); // Уникальный ID
        quest.TargetItem = GetRandomCollectibleItem(); // Случайный предмет
        quest.RequiredAmount = UnityEngine.Random.Range(5, 16); // Случайное количество

        // Генерация описания из шаблонов
        quest.QuestDescription = GetCollectDescription(quest.TargetItem, quest.RequiredAmount);
        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;
        return quest;
    }


    /// <summary>
    /// Создает новый квест на убийство монстров со случайными параметрами
    /// </summary>
    public KillQuest GenerateKillQuest()
    {
        KillQuest quest = ScriptableObject.CreateInstance<KillQuest>();

        // Базовая настройка квеста
        quest.QuestType = QuestType.Kill;
        //quest.EnemyID = GetRandomEnemyID(); // Случайный тип монстра
        quest.Enemy = enemies[UnityEngine.Random.Range(0, 2)];
        quest.RequiredAmount = UnityEngine.Random.Range(1, 3); // Случайное количество убийств

        // Генерация описания
        quest.QuestDescription = GetKillDescription(quest.Enemy, quest.RequiredAmount);

        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;
        return quest;
    }

    /// <summary>
    /// Создает квест на достижение точки.
    /// </summary>
    /// <returns></returns>
    public ReachQuest GenerateReachQuest()
    {
        ReachQuest quest = ScriptableObject.CreateInstance<ReachQuest>();

        // Базовая настройка квеста
        quest.QuestType = QuestType.Reach;

        // Генерация описания
        quest.QuestDescription = GetReachDescription();

        quest.targetPosition = CreateReachPointInWorld();

        quest.RequiredAmount = 1;

        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;
        return quest;
    }

    /// <summary>
    /// Создает многошаговый квест.
    /// </summary>
    /// <returns></returns>
    public MultiStepQuest GenerateAtomicQuest()
    {
        // 1. Определяем длину цепочки
        int chainLength = 2;

        // 2. Генерируем цепочку типов атомов с учетом правил
        List<AtomType> atomChain = new List<AtomType> { };

        if (useRules)
        {
            // С правилами: логическая последовательность
            atomChain = AtomRules.GenerateAtomChain(chainLength, GetRandomStartAtom());
        }
        else
        {
            // Без правил: случайная последовательность (для сравнения)
            //atomChain = GenerateRandomChain(chainLength);
        }

        // 3. Создаем квест
        var quest = new MultiStepQuest
        {
            QuestName = "Многошаговый квест",
            generationMethod = useRules ? "RULES" : "RANDOM" // Для аналитики
        };

        quest.QuestType = QuestType.MultiStep;

        // 4. Заполняем шаги конкретными атомами и целями
        foreach (var atomType in atomChain)
        {
            AtomStep step = CreateStepForAtom(atomType);
            if (step != null)
            {
                switch (step.atom.atomType)
                {
                    case AtomType.COLLECT:
                        step.description = GetCollectDescription(step.targetItem,
                            step.requiredCount);
                        break;
                    case AtomType.ELIMINATE:
                        step.description = GetKillDescription(step.enemyTarget,
                            step.requiredCount);
                        break;
                    case AtomType.REACH:
                        step.description = GetReachDescription();
                        break;
                }

                quest.steps.Add(step);
                quest.QuestDescription += step.description + " ";
                Debug.Log($"Шаг добавлен в квест: {step.description}");
                Debug.Log($"Теперь в квесте шагов: {quest.steps.Count}");
            }
            else
            {
                Debug.LogError($"Не удалось создать шаг для атома {atomType}!");
            }

        }
        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;

        Debug.Log($"Сгенерирован {'(' + quest.generationMethod + ')'} квест: {quest.QuestName} " +
                 $"({quest.steps.Count} шагов)");

        return quest;
    }

    /// <summary>
    /// Создает список квестов с не повторяющимися типами.
    /// </summary>
    /// <returns></returns>
    public List<QuestBase> GenerateQuests()
    {
        var types = new List<QuestType> { QuestType.Collect, QuestType.Kill,
             QuestType.Reach, QuestType.MultiStep };

        // Перемешиваем
        types = types.OrderBy(x => UnityEngine.Random.value).ToList();

        var result = new List<QuestBase>();

        for (int i = 0; i < 3; i++)
        {
            result.Add(GenerateQuestOfType(types[i]));
        }
        return result;
    }

    /// <summary>
    /// Создает квест указанного типа.
    /// </summary>
    /// <param name="type">Тип квеста.</param>
    /// <returns></returns>
    private QuestBase GenerateQuestOfType(QuestType type)
    {
        // Реализация генерации конкретного типа
        if (type == QuestType.Collect)
            return GenerateCollectQuest();
        if (type == QuestType.Kill)
            return GenerateKillQuest();
        if (type == QuestType.MultiStep)
            return GenerateAtomicQuest();
        if (type == QuestType.Reach)
            return GenerateReachQuest();
        else
        {
            return GenerateAtomicQuest();
        }
        
    }

    /// <summary>
    /// Генерирует уникальный ID для квеста на основе времени
    /// </summary>
    private string GenerateQuestID()
    {
        return $"QUEST_{DateTime.Now:yyyyMMddHHmmssfff}";
    }

    /// <summary>
    /// Возвращает количество монет, выдаваемых за
    /// выполнение квеста.
    /// </summary>
    private int GetCoinsAmount()
    {
        int randomCoins = UnityEngine.Random.Range(2, 5);
        return randomCoins;
    }

    /// <summary>
    /// Выбирает случайный предмет из доступных для сбора
    /// </summary>
    private Item GetRandomCollectibleItem()
    {
        //return collectibleItems[UnityEngine.Random.Range(0, 5)];
        //Выбирает случайно предмет для квеста.

        int randomValue = UnityEngine.Random.Range(1, 5);

        string id = "000" + Convert.ToString(randomValue);

        Item item = ItemController.Instance.GetItem(id);

        return item;
    }

    /// <summary>
    /// Возвращает случайный стартовый атом.
    /// </summary>
    /// <returns></returns>
    private AtomType GetRandomStartAtom()
    {
        AtomType[] goodStarts = { AtomType.COLLECT, AtomType.ELIMINATE, AtomType.REACH };
        return goodStarts[UnityEngine.Random.Range(0, goodStarts.Length)];
    }

    /// <summary>
    /// Создает шаг для многошагового квеста.
    /// </summary>
    /// <param name="atomType"></param>
    /// <returns></returns>
    private AtomStep CreateStepForAtom(AtomType atomType)
    {
        // Находим атом по типу
        var atom = Array.Find(allAtoms, a => a.atomType == atomType);

        if (atom == null) return null;

        // Выбираем цель
        //string target = GetRandomTarget(atomType);

        // Определяем количество
        int count = UnityEngine.Random.Range(1, 3);

        // Создаем шаг
        var atomStep = atom.CreateStep(count);

        if (atomStep.atom.atomType == AtomType.COLLECT)
            {
                atomStep.targetItem = GetRandomCollectibleItem();
            }
        else if (atomStep.atom.atomType == AtomType.REACH)
            {
            atomStep.targetPosition = CreateReachPointInWorld();
            }
        else if (atomStep.atom.atomType == AtomType.ELIMINATE)
            {
            atomStep.enemyTarget = enemies[UnityEngine.Random.Range(0,2)];
            }
        return atomStep;
    }

    private Vector2 GetPlayerPosition()
    {
        // Запасной вариант - ищем объект с тегом Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            return player.transform.position;
        }
        else
        {
            Debug.LogError("player равен null");
            return Vector2.zero;
        }
    }

    private ReachPoint CreateReachPointInWorld()
    {
        Vector2 playerPos = GetPlayerPosition();

        // Генерируем случайное направление
        float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = UnityEngine.Random.Range(reachMinDistance, reachMaxDistance);

        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        //Vector2 targetPos = playerPos + direction * distance;
        Vector2 targetPos = playerPos * 0.1f;

        // Если есть префаб - используем его
        if (reachPointPrefab != null)
        {
            GameObject pointObj = Instantiate(reachPointPrefab, targetPos, Quaternion.identity);
            var point = pointObj.GetComponent<ReachPoint>();
            point.pointName = "Пункт назначения";
            return point;
        }
        else
        {
            Debug.LogError("reachPointPrefab равен null");
            return null;
        }
    }
}