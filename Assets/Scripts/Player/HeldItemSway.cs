using UnityEngine;

// Makes a Flashlight sway as the player walks
public class HeldItemSway : MonoBehaviour
{
    [Header("Look sway")]
    [SerializeField] private float swaySmoothing = 10f; 
    [SerializeField] private float maxSwayAngle = 5f; 

    [Header("Walk bob")]
    [SerializeField] private float stepDistance = 1.2f;
    [SerializeField] private float walkSpeed = 4f;      
    [SerializeField] private Vector2 bobAmount = new Vector2(0.015f, 0.008f);
    [SerializeField] private float bobTilt = 1.5f;    

    [Header("Idle breathing")]
    [SerializeField] private float breatheAmount = 0.003f;
    [SerializeField] private float breatheSpeed = 1.5f;

    private CharacterController controller;
    private Vector3 restPosition;
    private Quaternion restRotation;
    private Quaternion laggedRotation;
    private float bobPhase;
    private float bobWeight;

    private void Awake()
    {
        controller = GetComponentInParent<CharacterController>();
        restPosition = transform.localPosition;
        restRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        laggedRotation = transform.parent.rotation * restRotation;
    }

    // Runs FirstPersonController first
    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        Quaternion target = transform.parent.rotation * restRotation;
        laggedRotation = Quaternion.Slerp(laggedRotation, target, 1f - Mathf.Exp(-swaySmoothing * dt));
        if (Quaternion.Angle(laggedRotation, target) > maxSwayAngle)
            laggedRotation = Quaternion.RotateTowards(target, laggedRotation, maxSwayAngle);

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;
        bool walking = controller.isGrounded && speed > 0.1f;

        bobWeight = Mathf.MoveTowards(bobWeight, walking ? Mathf.Clamp01(speed / walkSpeed) : 0f, dt * 4f);
        bobPhase += speed * dt / stepDistance * Mathf.PI;

        Vector3 offset = new Vector3(
            Mathf.Sin(bobPhase) * bobAmount.x,
            -Mathf.Cos(bobPhase * 2f) * bobAmount.y,
            0f) * bobWeight;

        offset.y += Mathf.Sin(Time.time * breatheSpeed) * breatheAmount * (1f - bobWeight);

        transform.localPosition = restPosition + offset;
        transform.rotation = laggedRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(bobPhase) * bobTilt * bobWeight);
    }
}