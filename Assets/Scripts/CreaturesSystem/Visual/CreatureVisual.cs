using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// Отвечает за визуальное представление существа.
/// Выбирает Animator State по runtime-состоянию и
/// передаёт Animator направление движения.
/// Конкретная логика выбора анимации находится в Animator Controller.
/// </summary>
public class CreatureVisual : MonoBehaviour
{
    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private List<CreatureVisualState> _states = new();

    private Dictionary<string, CreatureVisualState> _stateLookup;

    private CreatureStateMachine _stateMachine;
    private IFacing _faceDirection;

    public void Initialize(
        CreatureStateMachine stateMachine,
        IFacing movement)
    {
        _stateMachine = stateMachine;
        _faceDirection = movement;

        _stateMachine.OnStateChanged += HandleStateChanged;
        _faceDirection.OnDirectionChanged += HandleDirectionChanged;

        if (_stateMachine.CurrentState != null)
        {
            HandleStateChanged(null, _stateMachine.CurrentState.Id);
        }
    }

    private void Awake()
    {
        BuildLookup();
    }

    private void OnDestroy()
    {
        if (_stateMachine != null)
        {
            _stateMachine.OnStateChanged -= HandleStateChanged;
        }

        if (_faceDirection != null)
        {
            _faceDirection.OnDirectionChanged -= HandleDirectionChanged;
        }
    }

    private void HandleStateChanged(string previousStateId, string currentStateId)
    {
        if (string.IsNullOrEmpty(currentStateId))
            return;

        if (!_stateLookup.TryGetValue(currentStateId, out CreatureVisualState visualState))
        {
            return;
        }

        visualState.Play(_animator);
    }

    private void HandleDirectionChanged(Vector2 direction)
    {
        if (_animator == null)
            return;

        _animator.SetFloat("Horizontal", direction.x);
        _animator.SetFloat("Vertical", direction.y);
    }

    private void BuildLookup()
    {
        _stateLookup = new Dictionary<string, CreatureVisualState>();

        foreach (CreatureVisualState state in _states)
        {
            if (state == null || string.IsNullOrEmpty(state.StateId))
            {
                continue;
            }

            _stateLookup[state.StateId] = state;
        }
    }
}