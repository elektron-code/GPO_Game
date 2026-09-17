using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static QuestDataStorage;

/// <summary>
/// Создает квесты.
/// </summary>
public class QuestGenerator : MonoBehaviour
{
    /// <summary>
    /// Минимальное количество шагов атомарного квеста.
    /// </summary>
    [SerializeField]
    private int _minSteps = 2;

    /// <summary>
    /// Максимальное количество шагов атомарного квеста.
    /// </summary>
    [SerializeField] 
    private int _maxSteps = 4;

    [Header("Настройки ReachQuest")]
    [SerializeField]
    private float _reachMinDistance = 0.005f;
    [SerializeField]
    private float _reachMaxDistance = 0.005f;
    [SerializeField]
    private bool _spawnReachFlag = false;

    /// <summary>
    /// Префаб точки.
    /// </summary>
    [SerializeField]
    private GameObject _reachPointPrefab;

    /// <summary>
    /// Доступные враги для KillQuest.
    /// </summary>
    [SerializeField]
    private List<EnemySO> _enemies;

    private void Start()
    {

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
            return GenerateMultiStepQuest();
        if (type == QuestType.Reach)
            return GenerateReachQuest();
        else
        {
            return GenerateMultiStepQuest();
        }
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
        //var atom = Array.Find(allAtoms, a => a.atomType == atomType);
        var atom = new RuleBasedAtom { atomType = atomType };

        if (atom == null) return null;

        // Выбираем цель
        //string target = GetRandomTarget(atomType);

        // Определяем количество
        int count = UnityEngine.Random.Range(1, 3);

        // Создаем шаг
        var atomStep = atom.CreateStep(count);

        if (atomStep.Atom.atomType == AtomType.COLLECT)
        {
            atomStep.targetItem = GetRandomCollectibleItem();
        }
        else if (atomStep.Atom.atomType == AtomType.REACH)
        {
            //atomStep.targetPosition = CreateReachPointInWorld();
        }
        else if (atomStep.Atom.atomType == AtomType.ELIMINATE)
        {
            atomStep.enemyTarget = _enemies[UnityEngine.Random.Range(0, 2)];
        }
        return atomStep;
    }

    /// <summary>
    /// Возвращает позицию игрока.
    /// </summary>
    /// <returns>Vector2 игрока.</returns>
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

    /// <summary>
    /// Создает новый квест на сбор предметов со случайными параметрами
    /// </summary>
    public CollectQuest GenerateCollectQuest()
    {
        //CollectQuest quest = ScriptableObject.CreateInstance<CollectQuest>();

        CollectQuest quest = new CollectQuest();

        // Базовая настройка квеста
        quest.QuestType = QuestType.Collect;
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
        //KillQuest quest = ScriptableObject.CreateInstance<KillQuest>();

        KillQuest quest = new KillQuest();
        // Базовая настройка квеста
        quest.QuestType = QuestType.Kill;

        //quest.EnemyID = GetRandomEnemyID(); // Случайный тип монстра

        quest.Enemy = _enemies[UnityEngine.Random.Range(0, 2)];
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
        //ReachQuest quest = ScriptableObject.CreateInstance<ReachQuest>();

        ReachQuest quest = new ReachQuest();
        // Базовая настройка квеста
        quest.QuestType = QuestType.Reach;

        // Генерация описания
        quest.QuestDescription = GetReachDescription();

        //quest.targetPosition = CreateReachPointInWorld();

        quest.RequiredAmount = 1;

        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;
        return quest;
    }

    /// <summary>
    /// Создает многошаговый квест.
    /// </summary>
    /// <returns></returns>
    public MultiStepQuest GenerateMultiStepQuest()
    {
        // 1. Определяем длину цепочки
        int chainLength = 2;

        // 2. Генерируем цепочку типов атомов с учетом правил
        List<AtomType> atomChain = new List<AtomType> { };

        // С правилами: логическая последовательность
        atomChain = AtomRules.GenerateAtomChain(chainLength, GetRandomStartAtom());

        // 3. Создаем квест
        var quest = new MultiStepQuest
        {
            QuestName = "Многошаговый квест",
        };

        quest.QuestType = QuestType.MultiStep;

        // 4. Заполняем шаги конкретными атомами и целями
        foreach (var atomType in atomChain)
        {
            AtomStep step = CreateStepForAtom(atomType);
            if (step != null)
            {
                switch (step.Atom.atomType)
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

                quest.Steps.Add(step);
                quest.QuestDescription += step.description + " ";
                Debug.Log($"Шаг добавлен в квест: {step.description}");
                Debug.Log($"Теперь в квесте шагов: {quest.Steps.Count}");
            }
            else
            {
                Debug.LogError($"Не удалось создать шаг для атома {atomType}!");
            }

        }
        quest.RewardAmount.Coins = GetCoinsAmount();

        quest.Status = QuestStatus.NotAccepted;

        Debug.Log($"Сгенерирован квест: {quest.QuestName} " +
                 $"({quest.Steps.Count} шагов)");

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
    /// Возвращает сгенерированную точку для ReachQuest.
    /// </summary>
    /// <returns>ReachPoint.</returns>
    public ReachPoint CreateReachPointInWorld()
    {
        Vector2 playerPos = GetPlayerPosition();

        // Генерируем случайное направление
        float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = UnityEngine.Random.Range(_reachMinDistance, _reachMaxDistance);

        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        //Vector2 targetPos = playerPos + direction * distance;
        
        //Случайное значение для выбора спавна точки
        int randomValue = UnityEngine.Random.Range(0, 2);
        
        //Vector2 targetPos = playerPos * 0.1f;

        Vector2 targetPos;

        //В зависимости от randomValue выбираем позицию точки
        if (randomValue == 0 && !_spawnReachFlag)
        {
            targetPos.x = -3f;
            targetPos.y = 0f;
            _spawnReachFlag = true;
        }
        else
        {
            targetPos.x = -5f;
            targetPos.y = 0f;
        }

        // Если есть префаб - используем его
        if (_reachPointPrefab != null)
        {
            GameObject pointObj = Instantiate(_reachPointPrefab, targetPos, Quaternion.identity);
            var point = pointObj.GetComponent<ReachPoint>();
            point.PointName = "Пункт назначения";
            return point;
        }
        else
        {
            Debug.LogError("reachPointPrefab равен null");
            return null;
        }
    }
}