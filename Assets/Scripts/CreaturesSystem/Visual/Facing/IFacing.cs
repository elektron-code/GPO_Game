using System;
using UnityEngine;

public interface IFacing
{
    Vector2 Direction { get; }

    event Action<Vector2> OnDirectionChanged;

    void SetDirection(Vector2 direction);
}