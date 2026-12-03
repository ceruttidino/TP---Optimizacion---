using UnityEngine;

public class SoundSystem : IUpdatable
{
    private const int EffectVoices = 16;        
    private const float FadeSpeed = 1.5f;       
    private const float MinGap = 0.06f;         

    private SoundSettings settings;
    private AudioSource preparationMusic;
    private AudioSource combatMusic;
    private AudioSource nightAmbience;
    private AudioSource battleAmbience;
    private AudioSource[] voices;               
    private int nextVoice;
    private bool inCombat;

    private float bowTimer;
    private float arrowTimer;
    private float swordTimer;
    private float castleTimer;

    public SoundSystem(SoundSettings settings, Transform parent)
    {
        this.settings = settings;

        GameObject root = new GameObject("Audio");
        root.transform.SetParent(parent, false);

        preparationMusic = CreateLoop(root, settings.PreparationMusic, settings.Volumes.Music);
        combatMusic = CreateLoop(root, settings.CombatMusic, 0f);
        nightAmbience = CreateLoop(root, settings.NightAmbience, settings.Volumes.Ambience);
        battleAmbience = CreateLoop(root, settings.BattleAmbience, 0f);

        voices = new AudioSource[EffectVoices];
        for (int i = 0; i < EffectVoices; i++)
        {
            voices[i] = root.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
    }

    public void OnPhaseChanged(GamePhase phase)
    {
        inCombat = phase == GamePhase.Combat;
    }

    public void OnPausedChanged(bool paused)
    {
        AudioListener.pause = paused;
    }

    public void Tick(float deltaTime)
    {
        float music = settings.Volumes.Music;
        float ambience = settings.Volumes.Ambience;

        preparationMusic.volume = Mathf.MoveTowards(preparationMusic.volume, inCombat ? 0f : music, FadeSpeed * music * deltaTime);
        combatMusic.volume = Mathf.MoveTowards(combatMusic.volume, inCombat ? music : 0f, FadeSpeed * music * deltaTime);
        battleAmbience.volume = Mathf.MoveTowards(battleAmbience.volume, inCombat ? ambience : 0f, FadeSpeed * ambience * deltaTime);
        nightAmbience.volume = ambience;

        bowTimer -= deltaTime;
        arrowTimer -= deltaTime;
        swordTimer -= deltaTime;
        castleTimer -= deltaTime;
    }

    public void PlayBow()
    {
        if (bowTimer > 0f) return;
        bowTimer = MinGap;
        Play(settings.BowShots, 0.5f, 0.9f, 1.1f);
    }

    public void PlayArrowHit()
    {
        if (arrowTimer > 0f) return;
        arrowTimer = MinGap;
        Play(settings.ArrowHits, 0.7f, 0.9f, 1.1f);
    }

    public void PlaySwordHit()
    {
        if (swordTimer > 0f) return;
        swordTimer = MinGap;
        Play(settings.SwordHits, 0.8f, 0.9f, 1.1f);
    }

    public void PlayCastleHit()
    {
        if (castleTimer > 0f) return;
        castleTimer = 0.15f;
        Play(settings.CastleHits, 1f, 0.65f, 0.75f);       
    }

    private void Play(AudioClip[] clips, float volume, float minPitch, float maxPitch)
    {
        if (clips == null || clips.Length == 0)
            return;

        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;        

        voice.clip = clips[Random.Range(0, clips.Length)];
        voice.pitch = Random.Range(minPitch, maxPitch);     
        voice.volume = volume * settings.Volumes.Effects;
        voice.Play();
    }

    private AudioSource CreateLoop(GameObject root, AudioClip clip, float volume)
    {
        AudioSource source = root.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;
        source.ignoreListenerPause = true;                  

        if (clip != null)
            source.Play();

        return source;
    }
}