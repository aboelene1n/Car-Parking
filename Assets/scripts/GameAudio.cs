using UnityEngine;

// All game sound in one place. Every clip is optional: leave a slot empty and that sound is simply skipped.
// Drag your audio files onto the slots in the Inspector (select the "LevelSystem" object in the scene).
public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }

    [Header("Sound files (drag them here)")]
    public AudioClip engineLoop;      // should loop smoothly
    public AudioClip crashSound;
    public AudioClip winSound;        // keep it under ~2.5 s, the next level loads after that
    public AudioClip loseSound;

    [Header("Volume")]
    [Range(0f, 1f)] public float engineVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    [Header("Engine tuning")]
    public float idlePitch = 0.8f;
    public float maxPitch = 1.8f;
    [Range(0f, 1f)] public float idleVolumeFactor = 0.35f;   // how loud the engine is when standing still
    public float volumeSmoothing = 4f;

    AudioSource engine, sfx;
    Rigidbody carRb;
    CarMovement carMove;
    CrashCounter crashes;

    void Awake()
    {
        Instance = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.spatialBlend = 0f;

        if (engineLoop != null)
        {
            engine = gameObject.AddComponent<AudioSource>();
            engine.clip = engineLoop;
            engine.loop = true;
            engine.playOnAwake = false;
            engine.spatialBlend = 0f;
            engine.volume = 0f;
        }
    }

    void Start()
    {
        carMove = FindFirstObjectByType<CarMovement>();
        if (carMove != null) carRb = carMove.GetComponent<Rigidbody>();
        crashes = FindFirstObjectByType<CrashCounter>();
        if (crashes != null) crashes.OnCrash += HandleCrash;
        if (engine != null) engine.Play();
    }

    void OnDestroy()
    {
        if (crashes != null) crashes.OnCrash -= HandleCrash;
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (engine == null || carMove == null) return;

        float speed01 = 0f;
        if (carRb != null)
        {
            Vector3 v = carRb.linearVelocity; v.y = 0f;
            speed01 = Mathf.Clamp01(v.magnitude / Mathf.Max(0.01f, carMove.speed));
        }
        float throttle = carMove.canDrive ? Mathf.Abs(Input.GetAxis("Vertical")) : 0f;
        float rev = Mathf.Max(speed01, throttle * 0.6f);

        engine.pitch = Mathf.Lerp(idlePitch, maxPitch, rev);
        float target = carMove.canDrive ? engineVolume * Mathf.Lerp(idleVolumeFactor, 1f, rev) : 0f;   // engine cuts out when the level ends
        engine.volume = Mathf.MoveTowards(engine.volume, target, volumeSmoothing * Time.deltaTime);
    }

    void HandleCrash(bool pedestrian) { Play(crashSound); }
    public void PlayWin()  { Play(winSound); }
    public void PlayLose() { Play(loseSound); }

    void Play(AudioClip clip)
    {
        if (clip != null) sfx.PlayOneShot(clip, sfxVolume);
    }
}
