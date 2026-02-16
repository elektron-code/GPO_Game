using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Создает квесты
/// </summary>
public class QuestGenerator : MonoBehaviour
{
    [SerializeField] private int minSteps = 2;
    [SerializeField] private int maxSteps = 4;
    [SerializeField] private bool useRules = true; // Включить/выключить правила для A/B теста

    [Header("Настройки ReachQuest")]
    public float reachMinDistance = 3f;
    public float reachMaxDistance = 4f;

    [Header("Префаб точки (опционально)")]
    public GameObject reachPointPrefab;

    public RuleBasedAtom[] allAtoms;

    public List<string> collectQuestTemplates = new List<string>()
    {
        "Мне нужно [количество] [объект]. Не мог бы ты помочь?",
        "Я ищу [количество] [объект]. Мне нужно для дома.",
        "Мне срочно нужно [количество] [объект]. Доставить как можно быстрее!"
    };

    public List<string> killQuestTemplates = new List<string>()
    {
        "Монстры [тип] атакуют нашу деревню! Убей [количество] из них.",
        "Нам нужно очистить территорию от [тип]. Уничтожь [количество].",
        "Охотник ищет помощь против [тип]. Принеси доказательства убийства [количество]."
    };

    // Базы данных целей
    private Dictionary<AtomType, string[]> targetDatabase = new Dictionary<AtomType, string[]>
    {
        { AtomType.COLLECT, new string[] { "0001", "0002", "0003", "0004", "0005" } },
        { AtomType.ELIMINATE, new string[] { "0001" } },
    };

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
        //quest.TargetItem = ItemController.Instance.GetItem("0001");
        quest.RequiredAmount = UnityEngine.Random.Range(5, 16); // Случайное количество

        // Генерация описания из шаблонов
        quest.QuestDescription = GetCollectDescription(quest.TargetItem, quest.RequiredAmount);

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
        quest.EnemyID = GetRandomEnemyID(); // Случайный тип монстра
        quest.RequiredKills = UnityEngine.Random.Range(1, 3); // Случайное количество убийств

        // Генерация описания
        quest.QuestDescription = GetKillDescription(quest.EnemyID, quest.RequiredKills);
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
        quest.QuestDescription = "Посмотри что там такое";

        quest.targetPosition = CreateReachPointInWorld();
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
            isAtomic = true,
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
                        step.description = GetKillDescription(step.targetName,
                            step.requiredCount);
                        break;
                    case AtomType.REACH:
                        step.description = "Сходи туда, пж";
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
    /// <param name="type"></param>
    /// <returns></returns>
    private QuestBase GenerateQuestOfType(QuestType type)
    {
        // Реализация генерации конкретного типа
        /*if (type == QuestType.Collect)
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
        */
        if (type == QuestType.MultiStep)
            return GenerateAtomicQuest();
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
    /// Выбирает случайный тип монстра из доступных
    /// </summary>
    private string GetRandomEnemyID()
    {
        return "0001";
    }

    /// <summary>
    /// Генерирует описание для квеста на сбор из шаблонов
    /// </summary>
    private string GetCollectDescription(Item item, int amount)
    {
        // Выбор случайного шаблона
        string template = collectQuestTemplates[UnityEngine.Random.Range(0, collectQuestTemplates.Count)];
        // Замена плейсхолдеров на реальные значения
        return template.Replace("[количество]", amount.ToString())
                      .Replace("[объект]", item.Name);
    }

    /// <summary>
    /// Генерирует описание для квеста на убийство из шаблонов
    /// </summary>
    private string GetKillDescription(string enemyID, int amount)
    {
        string template = killQuestTemplates[UnityEngine.Random.Range(0, killQuestTemplates.Count)];
        return template.Replace("[количество]", amount.ToString())
                      .Replace("[тип]", "Слайм");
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
        string target = GetRandomTarget(atomType);

        // Определяем количество
        int count = UnityEngine.Random.Range(1, 3);

        // Создаем шаг
        var atomStep = atom.CreateStep(target, count);

        if (atomStep.atom.atomType == AtomType.COLLECT)
            {
                atomStep.targetItem = ItemController.Instance.GetItem(target);
            }
        else if (atomStep.atom.atomType == AtomType.REACH)
            {
            atomStep.targetPosition = CreateReachPointInWorld();
            }
        return atomStep;
    }

    /// <summary>
    /// Возвращает цель для атома.
    /// </summary>
    /// <param name="atomType"></param>
    /// <returns></returns>
    private string GetRandomTarget(AtomType atomType)
    {
        if (targetDatabase.ContainsKey(atomType) && targetDatabase[atomType].Length > 0)
            return targetDatabase[atomType][UnityEngine.Random.Range(0, targetDatabase[atomType].Length)];

        return "цель";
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
        Vector2 targetPos = playerPos + direction * distance;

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