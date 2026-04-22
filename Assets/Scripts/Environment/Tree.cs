using UnityEngine;

public class Tree : MineableResource
{
    [Header("Tree Specific")]
    [SerializeField] private AudioClip _chopSound;
    [SerializeField] private GameObject _chopEffect;

    public override void Mine(float power, GameObject miner)
    {
        // Проигрываем звук и эффект рубки (через SoundEmitter или глобальный менеджер)
        PlayChopFeedback();

        base.Mine(power, miner);
    }

    private void PlayChopFeedback()
    {
        // Звук
        if (_chopSound != null)
        {
            AudioSource.PlayClipAtPoint(_chopSound, transform.position);
        }

        // Визуальный эффект (можно создать и уничтожить через время)
        if (_chopEffect != null)
        {
            Instantiate(_chopEffect, transform.position, Quaternion.identity);
        }
    }
}