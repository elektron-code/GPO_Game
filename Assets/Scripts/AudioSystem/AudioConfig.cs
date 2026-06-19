using UnityEngine;

/// <summary>
/// Конфигурация всех звуков в игре.
/// Содержит ссылки на аудио-клипы для каждой категории.
/// </summary>
[CreateAssetMenu(fileName = "AudioConfig", menuName = "Audio/AudioConfig")]
public class AudioConfig : ScriptableObject
{
    [Header("Music")]
    public AudioClip[] musicClips;

    [Header("Sound Effects")]
    public AudioClip[] sfxClips;

    [Header("Ambient")]
    public AudioClip[] ambientClips;

    [Header("Dialogues")]
    public AudioClip[] dialogueClips;
}