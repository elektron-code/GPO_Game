using System.Collections.Generic;
using UnityEngine;

public static class AtomRules
{
    // Матрица совместимости: [из какого атома] -> [в какой атом можно перейти]
    private static Dictionary<AtomType, List<AtomType>> transitionRules =
        new Dictionary<AtomType, List<AtomType>>
    {
        // COLLECT: после сбора можно охотиться или достигать чего-то
        { AtomType.COLLECT, new List<AtomType> {
            AtomType.ELIMINATE
        }},
        
        // ELIMINATE: после убийства можно собирать или доставлять
        { AtomType.ELIMINATE, new List<AtomType> {
            AtomType.COLLECT
        }},
        
        // REACH: после достижения можно делать что угодно
        { AtomType.REACH, new List<AtomType> {
            AtomType.COLLECT,
            AtomType.ELIMINATE
        }},
        // CRAFT: после крафта обычно доставляют
        
        // DELIVER: доставка обычно завершает цепочку
    };

    // Проверка, может ли атом B следовать за атомом A
    public static bool CanFollow(AtomType atomA, AtomType atomB)
    {
        if (!transitionRules.ContainsKey(atomA))
            return true; // Если правил нет - разрешаем всё

        return transitionRules[atomA].Contains(atomB);
    }

    // Получить все возможные следующие атомы
    public static List<AtomType> GetPossibleNextAtoms(AtomType currentAtom)
    {
        if (transitionRules.ContainsKey(currentAtom))
            return new List<AtomType>(transitionRules[currentAtom]);

        return new List<AtomType>();
    }

    // Создание цепочки с учетом правил
    public static List<AtomType> GenerateAtomChain(int length, AtomType startAtom = AtomType.COLLECT)
    {
        var chain = new List<AtomType> { startAtom };
        var currentAtom = startAtom;

        for (int i = 1; i < length; i++)
        {
            var possibleNext = GetPossibleNextAtoms(currentAtom);

            if (possibleNext.Count == 0)
                break; // Не можем продолжать

            // Выбираем случайный следующий атом из разрешенных
            var nextAtom = possibleNext[Random.Range(0, possibleNext.Count)];
            chain.Add(nextAtom);
            currentAtom = nextAtom;
        }

        return chain;
    }
}
