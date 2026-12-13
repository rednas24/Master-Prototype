using UnityEngine;

// Zombie walks from start to end, then disepars
public class ZombieWalkBy : MonoBehaviour
{
    [SerializeField] private Transform endPoint;
    [SerializeField] private float speed = 1f;
    [SerializeField] private bool hideAtEnd = true;

    private bool walking;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Play()
    {
        if (walking)
            return;

        walking = true;
        gameObject.SetActive(true);

        Vector3 direction = endPoint.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    private void Update()
    {
        if (!walking)
            return;

        Vector3 target = endPoint.position;
        target.y = transform.position.y;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if ((transform.position - target).sqrMagnitude < 0.0001f)
        {
            walking = false;
            if (hideAtEnd)
                gameObject.SetActive(false);
        }
    }
}