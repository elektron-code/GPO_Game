using System.Collections.Generic;
using UnityEngine;

public class AlchemyController : MonoBehaviour
{
    public AlchemyRules Rules;

    private AlchemySystem _alchemySystem;

    private List<AlchemySlot> _slots = new List<AlchemySlot>();

    public static AlchemyController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        _alchemySystem = new AlchemySystem(Rules);
    }


}
