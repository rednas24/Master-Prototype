using UnityEngine;

//gives the player some light even if the flashlight is of, when flashlight of fades in
[RequireComponent(typeof(Light))]
public class DarkVision : MonoBehaviour
{
    [SerializeField] private Headlamp headlamp;

    [Header("Brightness")]
    [SerializeField] private float maxIntensity = 0.5f;
    [SerializeField] private float fadeInSeconds = 3f;
    [SerializeField] private float fadeOutSeconds = 0.3f;

    [Header("When")]
    [SerializeField] private bool onlyWhenBatteryEmpty = false;

    private Light glow;

    private void Awake()
    {
        glow = GetComponent<Light>();
        glow.intensity = 0f;
        glow.enabled = false;

        if (headlamp == null)
        {
            Debug.LogWarning("DarkVision: no Headlamp assigned, the light will not turn on.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        bool needed = onlyWhenBatteryEmpty ? headlamp.Battery <= 0f : !headlamp.IsOn;
        float target = needed ? maxIntensity : 0f;
        float seconds = Mathf.Max(needed ? fadeInSeconds : fadeOutSeconds, 0.01f);

        glow.intensity = Mathf.MoveTowards(glow.intensity, target, maxIntensity / seconds * Time.deltaTime);
        glow.enabled = glow.intensity > 0f;
    }
}
