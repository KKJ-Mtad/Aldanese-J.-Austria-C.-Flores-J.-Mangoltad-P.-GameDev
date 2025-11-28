using UnityEngine;

public class CarEngineSound : MonoBehaviour
{
    public CarMovement car;

    [Header("Idle")]
    public AudioSource idleSource;

    [Header("Low RPM")]
    public AudioSource lowOnSource;
    public AudioSource lowOffSource;

    [Header("Mid RPM")]
    public AudioSource midOnSource;
    public AudioSource midOffSource;

    [Header("High RPM")]
    public AudioSource highOnSource;
    public AudioSource highOffSource;

    public float maxRPM = 6000f;
    private float rpm;
    private float targetRPM;

    [Header("Smoothing Settings")]
    public float rpmSmoothSpeed = 5f;
    public float volumeSmoothSpeed = 3f;
    public float pitchSmoothSpeed = 3f;

    void Start()
    {
        AudioSource[] sources = { idleSource, lowOnSource, lowOffSource, midOnSource, midOffSource, highOnSource, highOffSource };
        foreach (AudioSource s in sources)
        {
            if (!s.isPlaying)
                s.Play();
        }
    }

    void Update()
    {
        if (car == null) return;

        bool accelerating = Input.GetKey(KeyCode.W);
        bool braking = Input.GetKey(KeyCode.S);
        bool nosActive = car.CurrentSpeed > 0 && Input.GetKey(KeyCode.LeftShift);

        // Determine target RPM based on input
        if (accelerating)
            targetRPM = Mathf.Lerp(900f, maxRPM, 0.8f);
        else if (braking)
            targetRPM = Mathf.Lerp(900f, maxRPM * 0.5f, 0.5f);
        else
            targetRPM = 900f;

        if (nosActive)
            targetRPM = Mathf.Lerp(targetRPM, maxRPM, 0.5f);

        rpm = Mathf.Lerp(rpm, targetRPM, Time.deltaTime * rpmSmoothSpeed);
        float rpm01 = rpm / maxRPM;

        // ------------------- PITCH -------------------
        idleSource.pitch = Mathf.Lerp(idleSource.pitch, Mathf.Lerp(1f, 1.2f, rpm01), Time.deltaTime * pitchSmoothSpeed);

        lowOnSource.pitch = Mathf.Lerp(lowOnSource.pitch, Mathf.Lerp(1f, 1.4f, rpm01), Time.deltaTime * pitchSmoothSpeed);
        lowOffSource.pitch = Mathf.Lerp(lowOffSource.pitch, Mathf.Lerp(0.8f, 1.0f, rpm01), Time.deltaTime * pitchSmoothSpeed);

        midOnSource.pitch = Mathf.Lerp(midOnSource.pitch, Mathf.Lerp(1f, 1.8f, rpm01), Time.deltaTime * pitchSmoothSpeed);
        midOffSource.pitch = Mathf.Lerp(midOffSource.pitch, Mathf.Lerp(0.8f, 1.0f, rpm01), Time.deltaTime * pitchSmoothSpeed);

        highOnSource.pitch = Mathf.Lerp(highOnSource.pitch, Mathf.Lerp(1.2f, 2.3f, rpm01), Time.deltaTime * pitchSmoothSpeed);
        highOffSource.pitch = Mathf.Lerp(highOffSource.pitch, Mathf.Lerp(0.8f, 1.0f, rpm01), Time.deltaTime * pitchSmoothSpeed);

        // ------------------- VOLUME (EXTENDED RANGES) -------------------
        idleSource.volume = Mathf.Lerp(idleSource.volume, Mathf.Lerp(0.7f, 0.15f, rpm01), Time.deltaTime * volumeSmoothSpeed);

        // LOW RPM extended (0% → 60%)
        float lowVol = Mathf.Clamp01(rpm01 / 0.60f);
        lowOnSource.volume = Mathf.Lerp(lowOnSource.volume, lowVol, Time.deltaTime * volumeSmoothSpeed);
        lowOffSource.volume = Mathf.Lerp(lowOffSource.volume, 1f - lowVol, Time.deltaTime * volumeSmoothSpeed);

        // MID RPM extended (35% → 85%)
        float midVol = Mathf.Clamp01((rpm01 - 0.35f) / 0.50f);
        midOnSource.volume = Mathf.Lerp(midOnSource.volume, midVol, Time.deltaTime * volumeSmoothSpeed);
        midOffSource.volume = Mathf.Lerp(midOffSource.volume, 1f - midVol, Time.deltaTime * volumeSmoothSpeed);

        // HIGH RPM extended (70% → 100%)
        float highVol = Mathf.Clamp01((rpm01 - 0.70f) / 0.30f);
        highOnSource.volume = Mathf.Lerp(highOnSource.volume, highVol, Time.deltaTime * volumeSmoothSpeed);
        highOffSource.volume = Mathf.Lerp(highOffSource.volume, 1f - highVol, Time.deltaTime * volumeSmoothSpeed);
    }
}
