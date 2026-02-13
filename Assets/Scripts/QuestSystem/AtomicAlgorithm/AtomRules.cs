using System.Collections.Generic;
using UnityEngine;

public static class AtomRules
{
    // Ìàòðèöà ñîâìåñòèìîñòè: [èç êàêîãî àòîìà] -> [â êàêîé àòîì ìîæíî ïåðåéòè]
    private static Dictionary<AtomType, List<AtomType>> transitionRules =
        new Dictionary<AtomType, List<AtomType>>
    {
        // COLLECT: ïîñëå ñáîðà ìîæíî îõîòèòüñÿ èëè äîñòèãàòü ÷åãî-òî
        { AtomType.COLLECT, new List<AtomType> {
            AtomType.ELIMINATE
        }},
        
        // ELIMINATE: ïîñëå óáèéñòâà ìîæíî ñîáèðàòü èëè äîñòàâëÿòü
        { AtomType.ELIMINATE, new List<AtomType> {
            AtomType.COLLECT
        }},
        
        // REACH: ïîñëå äîñòèæåíèÿ ìîæíî äåëàòü ÷òî óãîäíî
        
        // CRAFT: ïîñëå êðàôòà îáû÷íî äîñòàâëÿþò
        
        // DELIVER: äîñòàâêà îáû÷íî çàâåðøàåò öåïî÷êó
    };

    // Ïðîâåðêà, ìîæåò ëè àòîì B ñëåäîâàòü çà àòîìîì A
    public static bool CanFollow(AtomType atomA, AtomType atomB)
    {
        if (!transitionRules.ContainsKey(atomA))
            return true; // Åñëè ïðàâèë íåò - ðàçðåøàåì âñ¸

        return transitionRules[atomA].Contains(atomB);
    }

    // Ïîëó÷èòü âñå âîçìîæíûå ñëåäóþùèå àòîìû
    public static List<AtomType> GetPossibleNextAtoms(AtomType currentAtom)
    {
        if (transitionRules.ContainsKey(currentAtom))
            return new List<AtomType>(transitionRules[currentAtom]);

        return new List<AtomType>();
    }

    // Ñîçäàíèå öåïî÷êè ñ ó÷åòîì ïðàâèë
    public static List<AtomType> GenerateAtomChain(int length, AtomType startAtom = AtomType.COLLECT)
    {
        var chain = new List<AtomType> { startAtom };
        var currentAtom = startAtom;

        for (int i = 1; i < length; i++)
        {
            var possibleNext = GetPossibleNextAtoms(currentAtom);

            if (possibleNext.Count == 0)
                break; // Íå ìîæåì ïðîäîëæàòü

            // Âûáèðàåì ñëó÷àéíûé ñëåäóþùèé àòîì èç ðàçðåøåííûõ
            var nextAtom = possibleNext[Random.Range(0, possibleNext.Count)];
            chain.Add(nextAtom);
            currentAtom = nextAtom;
        }

        return chain;
    }
}
