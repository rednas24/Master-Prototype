using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Invisible collider check if player is therre and runs given event
[RequireComponent(typeof(BoxCollider))]
public class EventZone : MonoBehaviour
{
    [SerializeField] private bool onlyOnce = true;
    [SerializeField] private float enterDelay = 0f;
    [SerializeField] private UnityEvent onEnter;
    [SerializeField] private UnityEvent onExit;

    private bool entered;
    private bool exited;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other) || (onlyOnce && entered))
            return;

        entered = true;
        StartCoroutine(Enter());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other) || (onlyOnce && exited))
            return;

        exited = true;
        onExit.Invoke();
    }

    private IEnumerator Enter()
    {
        if (enterDelay > 0f)
            yield return new WaitForSeconds(enterDelay);

        onEnter.Invoke();
    }

    private bool IsPlayer(Collider other)
    {
        return other is CharacterController && other.GetComponent<FirstPersonController>() != null;
    }

    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0f, 1f, 0.4f, 0.2f);
        Gizmos.DrawCube(box.center, box.size);
    }
}