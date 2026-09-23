using UnityEngine;

/// <summary>
/// Описывает визуальное представление одного runtime-состояния.
/// Не содержит логики поведения существа.
/// </summary>
[System.Serializable]
public class CreatureVisualState
{
    [SerializeField]
    private string _stateId;

    [SerializeField]
    private string _animationState;

    public string StateId => _stateId;

    public void Play(Animator animator)
    {
        if (animator == null || string.IsNullOrEmpty(_animationState))
        {
            return;
        }

        animator.Play(_animationState);
    }
}