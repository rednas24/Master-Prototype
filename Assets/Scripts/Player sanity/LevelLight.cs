using System.Collections.Generic;
using UnityEngine;

// Collects all lights in level, and changes them when necesary accroding to the sanity level
[RequireComponent(typeof(Light))]
public class LevelLight : MonoBehaviour
{
    public static readonly List<LevelLight> All = new List<LevelLight>();

    [SerializeField, Range(0.1f, 1f)] private float litRange = 0.7f;
    [SerializeField] private LayerMask blocksLight = ~0;
    [SerializeField] private Color hallucinationColor = new Color(0.6f, 0.02f, 0.02f);

    private Light lightSource;
    private Color normalColor;

    private void Awake()
    {
        lightSource = GetComponent<Light>();
        normalColor = lightSource.color;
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
        lightSource.color = Color.Lerp(normalColor, hallucinationColor, amount);
    }
}