using UnityEngine;

// objects that can be picked up sparkle
public class LightGlint : MonoBehaviour
{
    [SerializeField] private ParticleSystem glint;
    [SerializeField] private float repeatSeconds = 2f;

    private Headlamp headlamp;
    private Light lamp;
    private float nextGlintTime;

    private void Start()
    {
        headlamp = FindFirstObjectByType<Headlamp>();
        if (headlamp == null)
        {
            Debug.LogWarning("LightGlint: no Headlamp in the scene.", this);
            enabled = false;
            return;
        }

        lamp = headlamp.GetComponent<Light>();
    }

    private void Update()
    {
        if (Time.time < nextGlintTime || !IsInBeam())
            return;

        glint.Play();
        nextGlintTime = Time.time + repeatSeconds;
    }

    private bool IsInBeam()
    {
        if (!headlamp.IsOn)
            return false;

        Vector3 from = lamp.transform.position;
        Vector3 to = glint.transform.position;

        if (Vector3.Distance(from, to) > lamp.range)
            return false;

        if (Vector3.Angle(lamp.transform.forward, to - from) > lamp.innerSpotAngle * 0.5f)
            return false;

        if (Physics.Linecast(from, to, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return hit.collider.transform.IsChildOf(transform);

        return true;
    }
}