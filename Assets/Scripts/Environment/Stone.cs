using UnityEngine;

public class Stone : MineableResource
{
    public override ToolType RequiredToolType => ToolType.Pickaxe;

    [Header("Stone Effects")]
    [SerializeField] private AudioClip _mineSound;
    [SerializeField] private GameObject _mineEffect;

    public override void Mine(float power, GameObject miner)
    {
        if (_mineSound != null)
            AudioSource.PlayClipAtPoint(_mineSound, transform.position);
        if (_mineEffect != null)
            Instantiate(_mineEffect, transform.position, Quaternion.identity);

        base.Mine(power, miner);
    }
}