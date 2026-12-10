using System.Collections.Generic;
using UnityEngine;

// Collects all lights in level, then changes color according to sainity of player
[RequireComponent(typeof(Light))]
public class LevelLight : MonoBehaviour
{
    public static readonly List<LevelLight> All = new List<LevelLight>();

    [SerializeField, Range(0.1f, 1f)] private float litRange = 0.7f;
    [SerializeField] private LayerMask blocksLight = ~0;

    [Header("Hallucination")]
    [SerializeField] private Color hallucinationColor = new Color(0.6f, 0.02f, 0.02f);
    [SerializeField, Range(0f, 1f)] private float keepBrightness = 1f;
    [SerializeField] private float maxIntensityBoost = 4f;
    [SerializeField] private Renderer bulb;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private Light lightSource;
    private Color normalColor;
    private float normalIntensity;
    private Color redColor;
    private float redIntensity;

    private MaterialPropertyBlock bulbBlock;
    private Color normalEmission;
    private Color redEmission;

    private float currentAmount;

    private void Awake()
    {
        lightSource = GetComponent<Light>();
        normalColor = lightSource.color;
        normalIntensity = lightSource.intensity;

        if (bulb != null)
        {
            bulbBlock = new MaterialPropertyBlock();
            normalEmission = bulb.sharedMaterial.GetColor(EmissionColorId);
        }

        CalculateRed();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || lightSource == null)
            return;

        CalculateRed();
        float amount = currentAmount;
        currentAmount = -1f;
        SetHallucination(amount);
    }

    private void CalculateRed()
    {
        redColor = SameBrightnessAsRed(normalColor, false);

        float before = Luminance(FinalLightColor(normalColor));
        float after = Luminance(FinalLightColor(redColor));
        float boost = after > 0f ? Mathf.Min(before / after, maxIntensityBoost) : 1f;
        redIntensity = normalIntensity * Mathf.Lerp(1f, Mathf.Max(boost, 1f), keepBrightness);

        if (bulbBlock != null)
            redEmission = SameBrightnessAsRed(normalEmission, true);
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    public bool IsLighting(Vector3 point)
    {
        if (!lightSource.enabled)
            return false;

        Vector3 toPoint = point - transform.position;
        float distance = toPoint.magnitude;
        if (distance > lightSource.range * litRange)
            return false;

        if (lightSource.type == LightType.Spot && Vector3.Angle(transform.forward, toPoint) > lightSource.spotAngle * 0.5f)
            return false;

        if (Physics.Raycast(point, -toPoint / distance, out RaycastHit hit, distance, blocksLight, QueryTriggerInteraction.Ignore)
            && hit.distance < distance - 0.5f)
            return false;

        return true;
    }

    public void SetHallucination(float amount)
    {
        if (Mathf.Approximately(amount, currentAmount))
            return;
        currentAmount = amount;

        lightSource.color = Color.Lerp(normalColor, redColor, amount);
        lightSource.intensity = Mathf.Lerp(normalIntensity, redIntensity, amount);

        if (bulb != null)
        {
            bulb.GetPropertyBlock(bulbBlock);
            bulbBlock.SetColor(EmissionColorId, Color.Lerp(normalEmission, redEmission, amount));
            bulb.SetPropertyBlock(bulbBlock);
        }
    }

    private Color SameBrightnessAsRed(Color original, bool hdr)
    {
        Color.RGBToHSV(original, out _, out _, out float brightness);
        Color.RGBToHSV(hallucinationColor, out float hue, out float saturation, out _);
        return Color.HSVToRGB(hue, saturation, brightness, hdr);
    }

    private Color FinalLightColor(Color color)
    {
        Color linear = color.linear;
        if (lightSource.useColorTemperature)
            linear *= Mathf.CorrelatedColorTemperatureToRGB(lightSource.colorTemperature);
        return linear;
    }

    private static float Luminance(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
}
