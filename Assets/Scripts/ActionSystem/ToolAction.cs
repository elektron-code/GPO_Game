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

    public void Perform(GameObject user, ISFXPlayer sfxPlayer = null)
    {
        _lastUseTime = Time.time;

        PlayerVisual visual = user.GetComponentInChildren<PlayerVisual>();
        Vector2 direction = visual != null ? visual.FaceDirection : Vector2.right;

        Vector2 origin = (Vector2)user.transform.position + direction * (_tool.AttackRange * 0.5f);
        float angle = Vector2.SignedAngle(Vector2.right, direction);

        Collider2D[] hits = Physics2D.OverlapBoxAll(origin, new Vector2(_tool.AttackRange, 0.8f), angle);

        foreach (var hit in hits)
        {
            if (hit.gameObject == user) continue;
            if (!hit.CompareTag("Mineable")) continue;

            IMineable mineable = hit.GetComponent<IMineable>();
            if (mineable != null && mineable.CanMine && mineable.RequiredToolType == _tool.ToolType)
            {
                mineable.Mine(_tool.Power, user);
                Debug.Log($"Mined {hit.name}");
                break;
            }
        }
        //PlayMiningFeedback(user);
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
