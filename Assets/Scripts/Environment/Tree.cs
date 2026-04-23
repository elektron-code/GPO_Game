using UnityEngine;

public class Tree : MineableResource
{
    public override ToolType RequiredToolType => ToolType.Axe;

    [Header("Tree Effects")]
    [SerializeField] private AudioClip _chopSound;
    [SerializeField] private GameObject _chopEffect;

    public override void Mine(float power, GameObject miner)
    {
        // Эффекты рубки
        if (_chopSound != null)
            AudioSource.PlayClipAtPoint(_chopSound, transform.position);
        if (_chopEffect != null)
            Instantiate(_chopEffect, transform.position, Quaternion.identity);

        base.Mine(power, miner);
    }
}