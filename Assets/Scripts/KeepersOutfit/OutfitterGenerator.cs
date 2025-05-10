using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class Generate : MonoBehaviour
{
    // Префаб с вложенными SpriteResolver
    public GameObject _unitPrefab; 
    public int _unitCount = 1;
    public float _spacing = 2.5f;
    private static int _stop = 0;

    private List<SpriteResolver> _resolvers = new List<SpriteResolver>();

    private enum UnitType
    {
        Earth,
        Sand,
        Ice,
        Fire
    }

    void Start()
    {
       if (_stop != _unitCount)
       {
           GenerateUnits();
            _stop++;
       }
    }

    void GenerateUnits()
    {
        for (int i = 0; i < _unitCount; i++)
        {
            float x = Random.Range(-5f, 5f);
            float y = Random.Range(-2.5f, 2.5f);
            Vector3 pos = new Vector3(x, y, 0);
            GameObject unit = Instantiate(_unitPrefab, pos, Quaternion.identity);
            Debug.Log($"Spawned unit at {pos}, actual position: {unit.transform.position}");

            var resolversInUnit = unit.GetComponentsInChildren<SpriteResolver>();
            _resolvers.AddRange(resolversInUnit);

            // Случайный стиль
            foreach (var r in resolversInUnit)
            {
                UnitType type = (UnitType)Random.Range(0, 4);
                r.SetCategoryAndLabel(r.GetCategory(), type.ToString());
            }
        }
    }
}
