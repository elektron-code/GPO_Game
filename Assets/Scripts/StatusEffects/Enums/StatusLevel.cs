public enum StatusEffectLevel
{
    // Порядок важен! Идём от слабого к сильному. 
    // 0 = Самое слабое, 1 = сильнее и т.д.
    // Порядок используется в CompositeEffect для определения самого слабого эффекта.
    Weak,
    Normal,
    Strong,
    Perfect,

}
