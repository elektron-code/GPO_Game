using UnityEngine;

public class ToolAction : IItemAction
{
    private readonly Tool _tool;

    private float _lastUseTime;

    public float Cooldown => 1f / _tool.AttackSpeed;

    public ToolAction(Tool tool)
    {
        _tool = tool;
    }

    public bool CanPerform(GameObject user)
    {
        return Time.time - _lastUseTime >= Cooldown;
    }

    public void Perform(GameObject user)
    {
        _lastUseTime = Time.time;

        // Направление взгляда (как у атаки)
        PlayerVisual visual = user.GetComponentInChildren<PlayerVisual>();
        Vector2 direction = visual != null ? visual.FaceDirection : Vector2.right;

        // Raycast вперёд
        RaycastHit2D hit = Physics2D.Raycast(
            user.transform.position,
            direction,
            _tool.AttackRange,
            LayerMask.GetMask("Mineable") // слой для ресурсов
        );

        if (hit.collider != null)
        {
            IMineable mineable = hit.collider.GetComponent<IMineable>();
            if (mineable != null && mineable.CanMine)
            {
                mineable.Mine(_tool.Power, user);
                Debug.Log($"Mined {hit.collider.name} with {_tool.Name}");
                // Визуальный/звуковой фидбек
                PlayMiningFeedback(user);
            }
        }
        else
        {
            Debug.Log("Nothing to mine");
        }
    }
    private void PlayMiningFeedback(GameObject user)
    {
        // Анимация удара (если есть)
        Animator anim = user.GetComponentInChildren<Animator>();
        if (anim != null) anim.SetTrigger("Mine");

        // Звук
        //SoundEmitter emitter = user.GetComponent<SoundEmitter>();
        //if (emitter != null) emitter.PlayOneShot(miningSound);
    }
}
