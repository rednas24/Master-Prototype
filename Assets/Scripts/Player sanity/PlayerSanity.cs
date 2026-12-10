using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum HallucinationType { RedLights, PhantomFootsteps, DarkEdges }

// controls sanity of the player
public class PlayerSanity : MonoBehaviour
{
    [Header("Sanity")]
    [SerializeField, Range(0f, 1f)] private float sanity = 1f;
    [SerializeField] private TMP_Text sanityText;

    [Header("Drain (seconds from full to empty)")]
    [SerializeField] private float darkSeconds = 120f;
    [SerializeField] private float flashlightSeconds = 400f;
    [SerializeField] private float lowBatterySeconds = 150f;
    [SerializeField, Range(0f, 1f)] private float lowBatteryBelow = 0.3f;
    [SerializeField] private float recoverInLightSeconds = 0f;

    [Header("Hallucinations")]
    [SerializeField, Range(0f, 1f)] private float hallucinateBelow = 0.4f;
    [SerializeField, Range(0f, 1f)] private float twoEffectsBelow = 0.2f;  
    [SerializeField] private Vector2 episodeSeconds = new Vector2(15f, 30f);
    [SerializeField] private float fadeSeconds = 2f;
    [SerializeField] private Vector2 cooldownSeconds = new Vector2(20f, 60f);

    private readonly List<HallucinationType> activeEffects = new List<HallucinationType>();
    private Headlamp headlamp;
    private Transform head;
    private bool inEpisode;
    private float nextEpisodeTime;
    private float episodeFade; 

    public float Sanity => sanity;

    public float Strength(HallucinationType type) => activeEffects.Contains(type) ? episodeFade : 0f;

    private void Awake()
    {
        headlamp = GetComponentInChildren<Headlamp>();
        head = GetComponentInChildren<Camera>().transform;
    }

    private void Update()
    {
        sanity = Mathf.Clamp01(sanity - DrainPerSecond() * Time.deltaTime);

        if (!inEpisode && sanity <= hallucinateBelow && Time.time >= nextEpisodeTime)
            StartCoroutine(Episode());

        float red = Strength(HallucinationType.RedLights);
        foreach (LevelLight l in LevelLight.All)
            l.SetHallucination(red);

        if (sanityText != null)
            sanityText.text = $"Sanity {Mathf.RoundToInt(sanity * 100)}%";
    }

    private float DrainPerSecond()
    {
        float drain = DarkDrainPerSecond();
        if (!InLight())
        return drain;

        float recover = recoverInLightSeconds > 0f ? -1f / recoverInLightSeconds : 0f;

        float red = Strength(HallucinationType.RedLights);
        return Mathf.Lerp(recover, drain, red);
    }

    private float DarkDrainPerSecond()
    {
        if (headlamp == null || !headlamp.IsOn)
            return 1f / darkSeconds;

        float low = 1f - Mathf.Clamp01(headlamp.Battery / lowBatteryBelow);
        return Mathf.Lerp(1f / flashlightSeconds, 1f / lowBatterySeconds, low);
    }

    private bool InLight()
    {
        foreach (LevelLight l in LevelLight.All)
            if (l.IsLighting(head.position))
                return true;
        return false;
    }

    private IEnumerator Episode()
    {
        inEpisode = true;
        PickEffects();
        float duration = Random.Range(episodeSeconds.x, episodeSeconds.y);

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float fadeIn = t / fadeSeconds;
            float fadeOut = (duration - t) / fadeSeconds;
            episodeFade = Mathf.Clamp01(Mathf.Min(fadeIn, fadeOut));
            yield return null;
        }

        episodeFade = 0f;
        inEpisode = false;

        nextEpisodeTime = Time.time + Mathf.Lerp(cooldownSeconds.x, cooldownSeconds.y, sanity / hallucinateBelow);
    }

    private void PickEffects()
    {
        int count = sanity <= twoEffectsBelow ? 2 : 1;
        var pool = new List<HallucinationType>((HallucinationType[])System.Enum.GetValues(typeof(HallucinationType)));

        if (count == 1 && activeEffects.Count == 1)
            pool.Remove(activeEffects[0]);

        activeEffects.Clear();
        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);
            activeEffects.Add(pool[index]);
            pool.RemoveAt(index);
        }

        Debug.Log($"Hallucination: {string.Join(" + ", activeEffects)}");
    }
}