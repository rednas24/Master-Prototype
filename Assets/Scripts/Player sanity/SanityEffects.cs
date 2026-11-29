using UnityEngine;
using UnityEngine.Rendering;

// Effects darken edges and gives phantom steps
[RequireComponent(typeof(PlayerSanity))]
public class SanityEffects : MonoBehaviour
{
    [Header("Dark edges")]
    [SerializeField] private Volume darkEdgesVolume;

    [Header("Phantom footsteps")]
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private float stepDistance = 1.2f;
    [SerializeField] private float distanceBehind = 3f;
    [SerializeField] private Vector2Int stepsAfterYouStop = new Vector2Int(1, 3);

    private PlayerSanity sanity;
    private CharacterController controller;
    private AudioSource phantom;
    private float stepProgress;
    private float lastSpeed;
    private int stepsLeft;
    private bool wasMoving;

    private void Awake()
    {
        sanity = GetComponent<PlayerSanity>();
        controller = GetComponent<CharacterController>();

        if (darkEdgesVolume != null)
            darkEdgesVolume.weight = 0f;

        var go = new GameObject("PhantomFootsteps");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(1f, 0f, -distanceBehind);
        phantom = go.AddComponent<AudioSource>();
        phantom.playOnAwake = false;
        phantom.spatialBlend = 1f;
        phantom.minDistance = distanceBehind;
    }

    private void Update()
    {
        if (darkEdgesVolume != null)
            darkEdgesVolume.weight = sanity.Strength(HallucinationType.DarkEdges);

        PhantomSteps(sanity.Strength(HallucinationType.PhantomFootsteps));
    }

    private void PhantomSteps(float h)
    {
        if (h <= 0.01f || footstepSound == null)
        {
            stepProgress = stepDistance * 0.5f;
            stepsLeft = 0;
            wasMoving = false;
            return;
        }

        Vector3 v = controller.velocity;
        v.y = 0f;
        float speed = v.magnitude;
        bool moving = speed > 0.1f && controller.isGrounded;

        if (moving)
            lastSpeed = speed;
        else if (wasMoving)
            stepsLeft = Random.Range(stepsAfterYouStop.x, stepsAfterYouStop.y + 1);
        wasMoving = moving;

        if (!moving && stepsLeft <= 0)
            return;

        stepProgress += (moving ? speed : lastSpeed) * Time.deltaTime;
        if (stepProgress < stepDistance)
            return;

        stepProgress = 0f;
        if (!moving)
            stepsLeft--;

        phantom.pitch = Random.Range(0.85f, 0.95f);
        phantom.PlayOneShot(footstepSound, Random.Range(0.6f, 0.9f) * h);
    }
}