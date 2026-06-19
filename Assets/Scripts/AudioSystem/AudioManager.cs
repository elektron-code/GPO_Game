using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour,
                            IMusicPlayer,
                            ISFXPlayer,
                            IAmbientPlayer,
                            IDialoguePlayer,
                            IAudioSettings
{
    [Header("Audio Configuration")]
    [SerializeField] private AudioConfig _audioConfig;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _ambientSource;
    [SerializeField] private AudioSource _dialogueSource;

    [Header("SFX Pool Settings")]
    [SerializeField] private int _sfxPoolSize = 10;
    [SerializeField] private AudioSource _sfxSourcePrefab;

    [Header("Default Volumes")]
    [SerializeField] private float _defaultMasterVolume = 1f;
    [SerializeField] private float _defaultMusicVolume = 0.7f;
    [SerializeField] private float _defaultSFXVolume = 1f;
    [SerializeField] private float _defaultAmbientVolume = 0.5f;
    [SerializeField] private float _defaultDialogueVolume = 1f;

    // ===== Dictionaries =====
    private Dictionary<string, AudioClip> _musicDictionary = new();
    private Dictionary<string, AudioClip> _sfxDictionary = new();
    private Dictionary<string, AudioClip> _ambientDictionary = new();
    private Dictionary<string, AudioClip> _dialogueDictionary = new();

    // ===== SFX Pool =====
    private List<AudioSource> _sfxPool = new();
    private List<AudioSource> _activeSFXSources = new();
    private List<AudioSource> _activeLoopingSources = new();

    // ===== State =====
    private float _masterVolume = 1f;
    private float _musicVolume = 1f;
    private float _sfxVolume = 1f;
    private float _ambientVolume = 1f;
    private float _dialogueVolume = 1f;

    private string _currentMusicId = "";
    private Coroutine _musicFadeCoroutine;
    private Coroutine _ambientFadeCoroutine;

    private bool _isPaused = false;
    private MusicState _currentMusicState = MusicState.None;
    private float _currentIntensity = 0.5f;
    private float _dialoguePitch = 1f;

    private Dictionary<string, Coroutine> _layerFades = new();

    // ===== Properties =====
    public bool IsMusicPlaying => _musicSource != null && _musicSource.isPlaying;
    public string CurrentMusicId => _currentMusicId;
    public bool IsPaused => _isPaused;
    public MusicState CurrentMusicState => _currentMusicState;
    public bool IsDialoguePlaying => _dialogueSource != null && _dialogueSource.isPlaying;

    // ===== Unity Lifecycle =====

    private void Awake()
    {
        Initialize();
    }

    private void OnDestroy()
    {
        Cleanup();
    }

    // ===== IAudioManager Implementation =====

    public void Initialize()
    {
        InitializeDictionaries();
        CreateSFXPool();
        ConfigureAudioSources();
        ApplyVolumes();

        Debug.Log("[AudioManager] Initialized successfully");
    }

    public void Cleanup()
    {
        StopAllSFX();
        StopAllDialogues();
        StopAmbient();
        StopMusic(0f);

        _activeSFXSources.Clear();
        _activeLoopingSources.Clear();

        Debug.Log("[AudioManager] Cleaned up");
    }

    // ===== Initialization Helpers =====

    private void InitializeDictionaries()
    {
        if (_audioConfig == null)
        {
            Debug.LogWarning("[AudioManager] AudioConfig not assigned!");
            return;
        }

        // Music
        _musicDictionary.Clear();
        foreach (var clip in _audioConfig.musicClips)
            if (clip != null) _musicDictionary[clip.name] = clip;

        // SFX
        _sfxDictionary.Clear();
        foreach (var clip in _audioConfig.sfxClips)
            if (clip != null) _sfxDictionary[clip.name] = clip;

        // Ambient
        _ambientDictionary.Clear();
        foreach (var clip in _audioConfig.ambientClips)
            if (clip != null) _ambientDictionary[clip.name] = clip;

        // Dialogue
        _dialogueDictionary.Clear();
        foreach (var clip in _audioConfig.dialogueClips)
            if (clip != null) _dialogueDictionary[clip.name] = clip;
    }

    private void CreateSFXPool()
    {
        _sfxPool.Clear();

        for (int i = 0; i < _sfxPoolSize; i++)
        {
            AudioSource source;
            if (_sfxSourcePrefab != null)
            {
                source = Instantiate(_sfxSourcePrefab, transform);
            }
            else
            {
                source = gameObject.AddComponent<AudioSource>();
                source.spatialBlend = 0f;
                source.playOnAwake = false;
                source.loop = false;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.maxDistance = 20f;
            }
            source.volume = _defaultSFXVolume * _masterVolume * _sfxVolume;
            _sfxPool.Add(source);
        }
    }

    private void ConfigureAudioSources()
    {
        // Music Source
        if (_musicSource == null)
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.spatialBlend = 0f;
            _musicSource.playOnAwake = false;
            _musicSource.volume = _defaultMusicVolume * _masterVolume * _musicVolume;
        }

        // Ambient Source
        if (_ambientSource == null)
        {
            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.loop = true;
            _ambientSource.spatialBlend = 0f;
            _ambientSource.playOnAwake = false;
            _ambientSource.volume = _defaultAmbientVolume * _masterVolume * _ambientVolume;
        }

        // Dialogue Source
        if (_dialogueSource == null)
        {
            _dialogueSource = gameObject.AddComponent<AudioSource>();
            _dialogueSource.loop = false;
            _dialogueSource.spatialBlend = 0f;
            _dialogueSource.playOnAwake = false;
            _dialogueSource.volume = _defaultDialogueVolume * _masterVolume * _dialogueVolume;
        }
    }

    private void ApplyVolumes()
    {
        _musicSource.volume = _defaultMusicVolume * _masterVolume * _musicVolume;
        _ambientSource.volume = _defaultAmbientVolume * _masterVolume * _ambientVolume;
        _dialogueSource.volume = _defaultDialogueVolume * _masterVolume * _dialogueVolume;

        foreach (var source in _sfxPool)
            if (source != null)
                source.volume = _defaultSFXVolume * _masterVolume * _sfxVolume;
    }

    // ===== IMusicPlayer Implementation =====

    public void PlayMusic(string musicId, float fadeDuration = 1f)
    {
        if (!_musicDictionary.TryGetValue(musicId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] Music '{musicId}' not found!");
            return;
        }

        if (_musicFadeCoroutine != null)
            StopCoroutine(_musicFadeCoroutine);

        _currentMusicId = musicId;
        _musicFadeCoroutine = StartCoroutine(FadeMusic(clip, fadeDuration));
    }

    private IEnumerator FadeMusic(AudioClip clip, float duration)
    {
        // Fade out
        float startVolume = _musicSource.volume;
        float elapsed = 0f;

        while (elapsed < duration && duration > 0)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = elapsed / duration;
            _musicSource.volume = Mathf.Lerp(startVolume, 0f, progress);
            yield return null;
        }

        // Change clip
        _musicSource.clip = clip;
        _musicSource.Play();

        // Fade in
        elapsed = 0f;
        float targetVolume = _defaultMusicVolume * _masterVolume * _musicVolume;
        while (elapsed < duration && duration > 0)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = elapsed / duration;
            _musicSource.volume = Mathf.Lerp(0f, targetVolume, progress);
            yield return null;
        }

        _musicSource.volume = targetVolume;
        _musicFadeCoroutine = null;
    }

    public void StopMusic(float fadeDuration = 1f)
    {
        if (_musicFadeCoroutine != null)
            StopCoroutine(_musicFadeCoroutine);

        _musicFadeCoroutine = StartCoroutine(FadeOutMusic(fadeDuration));
    }

    private IEnumerator FadeOutMusic(float duration)
    {
        float startVolume = _musicSource.volume;
        float elapsed = 0f;

        while (elapsed < duration && duration > 0)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = elapsed / duration;
            _musicSource.volume = Mathf.Lerp(startVolume, 0f, progress);
            yield return null;
        }

        _musicSource.Stop();
        _musicSource.volume = _defaultMusicVolume * _masterVolume * _musicVolume;
        _currentMusicId = "";
        _musicFadeCoroutine = null;
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        _musicSource.volume = _defaultMusicVolume * _masterVolume * _musicVolume;
    }

    public float GetMusicVolume() => _musicVolume;

    // ===== ISFXPlayer Implementation =====

    public void PlaySFX(string sfxId, float volume = 1f, float pitch = 1f)
    {
        PlaySFX(sfxId, Vector3.zero, volume, pitch);
    }

    public void PlaySFX(string sfxId, Vector3 position, float volume = 1f, float pitch = 1f)
    {
        if (!_sfxDictionary.TryGetValue(sfxId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] SFX '{sfxId}' not found!");
            return;
        }

        if (position != Vector3.zero)
        {
            Play3DSFX(clip, position, volume, pitch);
        }
        else
        {
            Play2DSFX(clip, volume, pitch);
        }
    }

    private void Play2DSFX(AudioClip clip, float volume, float pitch)
    {
        var source = GetAvailableSFXSource();

        if (source == null)
            source = ExpandSFXPool();

        if (_isPaused)
        {
            Debug.LogWarning("[AudioManager] Cannot play SFX while paused");
            return;
        }

        source.clip = clip;
        source.volume = volume * _defaultSFXVolume * _masterVolume * _sfxVolume;
        source.pitch = pitch;
        source.loop = false;
        source.Play();

        _activeSFXSources.Add(source);
        StartCoroutine(ReturnSourceToPool(source, clip.length + 0.1f));
    }

    private void Play3DSFX(AudioClip clip, Vector3 position, float volume, float pitch)
    {
        if (_isPaused)
        {
            Debug.LogWarning("[AudioManager] Cannot play SFX while paused");
            return;
        }

        var tempSource = new GameObject($"SFX_3D_{clip.name}").AddComponent<AudioSource>();
        tempSource.transform.position = position;
        tempSource.clip = clip;
        tempSource.volume = volume * _defaultSFXVolume * _masterVolume * _sfxVolume;
        tempSource.pitch = pitch;
        tempSource.spatialBlend = 1f;
        tempSource.rolloffMode = AudioRolloffMode.Logarithmic;
        tempSource.maxDistance = 20f;
        tempSource.playOnAwake = false;

        tempSource.Play();
        Destroy(tempSource.gameObject, clip.length + 0.5f);
    }

    public AudioSource PlayLoopingSFX(string sfxId, Transform parent, float volume = 1f)
    {
        if (!_sfxDictionary.TryGetValue(sfxId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] SFX '{sfxId}' not found!");
            return null;
        }

        if (_isPaused)
        {
            Debug.LogWarning("[AudioManager] Cannot play looping SFX while paused");
            return null;
        }

        var sourceObject = new GameObject($"LoopingSFX_{clip.name}");
        sourceObject.transform.SetParent(parent);
        sourceObject.transform.localPosition = Vector3.zero;

        var source = sourceObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = volume * _defaultSFXVolume * _masterVolume * _sfxVolume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.maxDistance = 10f;
        source.playOnAwake = false;

        source.Play();
        _activeLoopingSources.Add(source);

        return source;
    }

    public AudioSource PlayLoopingSFX(string sfxId, Vector3 position, float volume = 1f)
    {
        if (!_sfxDictionary.TryGetValue(sfxId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] SFX '{sfxId}' not found!");
            return null;
        }

        if (_isPaused)
        {
            Debug.LogWarning("[AudioManager] Cannot play looping SFX while paused");
            return null;
        }

        var sourceObject = new GameObject($"LoopingSFX_{clip.name}");
        sourceObject.transform.position = position;

        var source = sourceObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = volume * _defaultSFXVolume * _masterVolume * _sfxVolume;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.maxDistance = 10f;
        source.playOnAwake = false;

        source.Play();
        _activeLoopingSources.Add(source);

        return source;
    }

    public void StopLoopingSFX(AudioSource source)
    {
        if (source != null && _activeLoopingSources.Contains(source))
        {
            source.Stop();
            Destroy(source.gameObject);
            _activeLoopingSources.Remove(source);
        }
    }

    public void StopAllSFX()
    {
        // Stop 2D sounds
        foreach (var source in _activeSFXSources)
        {
            if (source != null)
            {
                source.Stop();
                source.clip = null;
            }
        }
        _activeSFXSources.Clear();

        // Stop looping sounds
        foreach (var source in _activeLoopingSources)
        {
            if (source != null)
            {
                source.Stop();
                Destroy(source.gameObject);
            }
        }
        _activeLoopingSources.Clear();

        // Clean up pool
        foreach (var source in _sfxPool)
        {
            if (source != null)
            {
                source.Stop();
                source.clip = null;
            }
        }
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);

        foreach (var source in _sfxPool)
            if (source != null)
                source.volume = _defaultSFXVolume * _masterVolume * _sfxVolume;

        foreach (var source in _activeLoopingSources)
            if (source != null)
                source.volume = _defaultSFXVolume * _masterVolume * _sfxVolume;
    }

    public float GetSFXVolume() => _sfxVolume;

    private IEnumerator ReturnSourceToPool(AudioSource source, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (source != null && _activeSFXSources.Contains(source))
        {
            source.Stop();
            source.clip = null;
            _activeSFXSources.Remove(source);
        }
    }

    private AudioSource GetAvailableSFXSource()
    {
        foreach (var source in _sfxPool)
        {
            if (source != null && !source.isPlaying)
                return source;
        }
        return null;
    }

    private AudioSource ExpandSFXPool()
    {
        AudioSource source;
        if (_sfxSourcePrefab != null)
        {
            source = Instantiate(_sfxSourcePrefab, transform);
        }
        else
        {
            source = gameObject.AddComponent<AudioSource>();
            source.spatialBlend = 0f;
            source.playOnAwake = false;
            source.loop = false;
        }
        source.volume = _defaultSFXVolume * _masterVolume * _sfxVolume;
        _sfxPool.Add(source);
        return source;
    }

    // ===== IAmbientPlayer Implementation =====

    public void PlayAmbient(string ambientId, float volume = 1f)
    {
        if (!_ambientDictionary.TryGetValue(ambientId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] Ambient '{ambientId}' not found!");
            return;
        }

        if (_ambientFadeCoroutine != null)
            StopCoroutine(_ambientFadeCoroutine);

        _ambientSource.clip = clip;
        _ambientSource.volume = volume * _defaultAmbientVolume * _masterVolume * _ambientVolume;
        _ambientSource.Play();
    }

    public void StopAmbient()
    {
        _ambientSource.Stop();
        _ambientSource.clip = null;
    }

    public void SetAmbientVolume(float volume)
    {
        _ambientVolume = Mathf.Clamp01(volume);
        if (_ambientSource.isPlaying)
            _ambientSource.volume = _defaultAmbientVolume * _masterVolume * _ambientVolume;
    }

    public float GetAmbientVolume() => _ambientVolume;

    // ===== IDialoguePlayer Implementation =====

    public void PlayDialogue(string dialogueId, float volume = 1f, float pitch = 1f)
    {
        if (!_dialogueDictionary.TryGetValue(dialogueId, out var clip))
        {
            Debug.LogWarning($"[AudioManager] Dialogue '{dialogueId}' not found!");
            return;
        }

        if (_isPaused)
        {
            Debug.LogWarning("[AudioManager] Cannot play dialogue while paused");
            return;
        }

        StopDialogue();

        _dialogueSource.clip = clip;
        _dialogueSource.volume = volume * _defaultDialogueVolume * _masterVolume * _dialogueVolume;
        _dialogueSource.pitch = pitch * _dialoguePitch;
        _dialogueSource.Play();
    }

    public void StopDialogue()
    {
        _dialogueSource.Stop();
        _dialogueSource.clip = null;
    }

    public void SetDialogueVolume(float volume)
    {
        _dialogueVolume = Mathf.Clamp01(volume);
        _dialogueSource.volume = _defaultDialogueVolume * _masterVolume * _dialogueVolume;
    }

    public float GetDialogueVolume() => _dialogueVolume;

    public void StopAllDialogues()
    {
        StopDialogue();
    }

    public void SetSpeechSpeed(float speedMultiplier = 1f)
    {
        _dialoguePitch = Mathf.Clamp(speedMultiplier, 0.5f, 2f);
        if (_dialogueSource.isPlaying)
            _dialogueSource.pitch = _dialoguePitch;
    }

    // ===== IAudioSettings Implementation =====

    public void SetMasterVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);
        ApplyVolumes();
    }

    public float GetMasterVolume() => _masterVolume;

    public void PauseAllSounds()
    {
        if (_isPaused) return;

        _isPaused = true;

        // Pause music
        if (_musicSource.isPlaying)
            _musicSource.Pause();

        // Pause ambient
        if (_ambientSource.isPlaying)
            _ambientSource.Pause();

        // Pause dialogue
        if (_dialogueSource.isPlaying)
            _dialogueSource.Pause();

        // Pause SFX pool
        foreach (var source in _sfxPool)
            if (source != null && source.isPlaying)
                source.Pause();

        // Pause active SFX
        foreach (var source in _activeSFXSources)
            if (source != null && source.isPlaying)
                source.Pause();

        // Pause looping SFX
        foreach (var source in _activeLoopingSources)
            if (source != null && source.isPlaying)
                source.Pause();
    }

    public void ResumeAllSounds()
    {
        if (!_isPaused) return;

        _isPaused = false;

        // Resume music
        _musicSource.UnPause();

        // Resume ambient
        _ambientSource.UnPause();

        // Resume dialogue
        _dialogueSource.UnPause();

        // Resume SFX pool
        foreach (var source in _sfxPool)
            if (source != null)
                source.UnPause();

        // Resume active SFX
        foreach (var source in _activeSFXSources)
            if (source != null)
                source.UnPause();

        // Resume looping SFX
        foreach (var source in _activeLoopingSources)
            if (source != null)
                source.UnPause();
    }
}
