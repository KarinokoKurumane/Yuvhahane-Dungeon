using UnityEngine;
using static RegisterData.KeysDepartment;
using static RegisterData.SoundsDepartment;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource uiSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SubscribeEvents();
    }

    public bool IsMusicPlaying => musicSource.isPlaying;
    public bool IsSFXPlaying => sfxSource.isPlaying;
    public bool IsUIPlaying => uiSource.isPlaying;

    public void PlaySFX(string name)
    {
        if (Clips.TryGetValue(name, out var clip))
        {
            sfxSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning($"Audio clip '{name}' not found.");
        }
    }

    public void PlayUI(string name)
    {
        if (Clips.TryGetValue(name, out var clip))
        {
            uiSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning($"Audio clip '{name}' not found.");
        }
    }

    public void PlayMusic(string name)
    {
        if (Clips.TryGetValue(name, out var clip))
        {
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning($"Audio clip '{name}' not found.");
        }
    }

    private void HandleOnMoneyCollected(int value)
    {
        PlaySFX("moneyCollected");
    }

    private void HandleOnXPCollected(int value)
    {
        PlaySFX("xpCollected");
    }

    private void HandleOnButtonClicked()
    {
        PlayUI("click");
    }

    private void HandleOnWeaponAttack(WeaponEffectKeys waponEffectKeys)
    {
        switch (waponEffectKeys)
        {
            case WeaponEffectKeys.TestWeaponEffect:
                break;
            case WeaponEffectKeys.swordSlash:
                PlaySFX("sword");
                break;
            case WeaponEffectKeys.arrow:
                PlaySFX("bow");
                break;
            default:
                break;
        }
    }

    private void HandleOnPauseToggled(bool isPaused)
    {
        if (isPaused)
        {
            sfxSource.Pause();
        }
        else
        {
            sfxSource.UnPause();
        }
    }

    private void SubscribeEvents()
    {
        GameEventsManager.OnButtonClicked += HandleOnButtonClicked;
        GameEventsManager.OnWeaponAttack += HandleOnWeaponAttack;
        GameEventsManager.OnMoneyCollected += HandleOnMoneyCollected;
        GameEventsManager.OnXPCollected += HandleOnXPCollected;
        GameEventsManager.OnPauseToggled += HandleOnPauseToggled;
    }

    private void UnsubscribeEvents()
    {
        GameEventsManager.OnButtonClicked -= HandleOnButtonClicked;
        GameEventsManager.OnWeaponAttack -= HandleOnWeaponAttack;
        GameEventsManager.OnMoneyCollected -= HandleOnMoneyCollected;
        GameEventsManager.OnXPCollected -= HandleOnXPCollected;
        GameEventsManager.OnPauseToggled -= HandleOnPauseToggled;
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
