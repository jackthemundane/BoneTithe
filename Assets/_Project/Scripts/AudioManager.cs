using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Pickups")]
    [SerializeField] private AudioClip[] bonePickup;
    [SerializeField] private AudioClip auraActivate;
    [SerializeField] private AudioClip auraWarning;
    [SerializeField] private AudioClip auraEnd;

    [Header("Kegs")]
    [SerializeField] private AudioClip kegExplode;
    [SerializeField, Range(0f, 1f)] private float kegExplodeVolume = 1f;

    [Header("Enemies")]
    [SerializeField] private AudioClip cryptSpawn;
    [SerializeField] private AudioClip[] enemyDeath;

    [Header("Level")]
    [SerializeField] private AudioClip gateUnlock;
    [SerializeField] private AudioClip playerDeath;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip levelComplete;

    [Header("Mix")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float bonePickupVolume = 0.4f;
    [SerializeField] private AudioSource musicSource;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.3f;

    private AudioSource source;

    void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();

        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public void PlayBonePickup() => PlayRandom(bonePickup, bonePickupVolume);
    public void PlayAuraActivate() => Play(auraActivate);
    public void PlayAuraWarning() => Play(auraWarning);
    public void PlayAuraEnd() => Play(auraEnd);
    //public void PlayCryptSpawn() => Play(cryptSpawn);
    public void PlayEnemyDeath() => PlayRandom(enemyDeath);
    public void PlayKegExplode() => Play(kegExplode, kegExplodeVolume);
    public void PlayGateUnlock() => Play(gateUnlock);
    public void PlayLevelComplete() => Play(levelComplete);
    public void PlayPlayerDeath() => Play(playerDeath);
    public void PlayGameOver() => Play(gameOver);

    private void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
            return;

        source.PlayOneShot(clip, sfxVolume * volume);
    }

    public void PlayCryptSpawnAt(Vector3 position)
    {
        if (cryptSpawn == null)
            return;

        AudioSource.PlayClipAtPoint(cryptSpawn, position, sfxVolume);
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void StopSfx()
    {
        source.Stop();
    }

    private void PlayRandom(AudioClip[] clips, float volume = 1f)
    {
        if (clips == null || clips.Length == 0)
            return;

        Play(clips[Random.Range(0, clips.Length)], volume);
    }
}