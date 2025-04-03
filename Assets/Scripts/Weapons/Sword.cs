using UnityEngine;
using System;

public class Sword : MonoBehaviour
{
    /// <summary>
    /// Событие при махании меча.
    /// </summary>
    public event EventHandler OnSwordSwing;
    public void Attack()
    {
        OnSwordSwing?.Invoke(this, EventArgs.Empty);
    }
}
