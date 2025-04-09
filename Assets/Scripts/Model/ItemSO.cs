using UnityEngine;

namespace Inventory.Model
{
    /// <summary>
    /// Предмет инвентаря.
    /// </summary>
    [CreateAssetMenu]
    public class ItemSO : ScriptableObject
    {
        /// <summary>
        /// Возвращает и задает true, если предметы можно объединить в стопку, false
        /// в противном случае.
        /// </summary>
        [field: SerializeField]
        public bool IsStackable { get; set; }

        /// <summary>
        /// Возвращает и задает ID для предмета.
        /// </summary>
        public int ID => GetInstanceID();

        /// <summary>
        /// Возвращает и задает максимальное количество предметов в стопке.
        /// </summary>
        [field: SerializeField]
        public int MaxStackSize { get; set; } = 1;

        /// <summary>
        /// Возвращает и задает название предмета.
        /// </summary>
        [field: SerializeField]
        public string Name { get; set; }

        /// <summary>
        /// Возвращает и задает описание предмета.
        /// </summary>
        [field: SerializeField]
        [field: TextArea]
        public string Description { get; set; }

        /// <summary>
        /// Возвращает и задает спрайт предмета.
        /// </summary>
        [field: SerializeField]
        public Sprite ItemImage { get; set; }
    }

}

