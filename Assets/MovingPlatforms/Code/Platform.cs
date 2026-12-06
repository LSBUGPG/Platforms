using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Platform : MonoBehaviour
{
    [SerializeField] private Vector2 forward = Vector2.right;
    [SerializeField] private string stopTag = "Stop";
    private Vector2 direction;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        direction = forward;
    }

    private void FixedUpdate()
    {
        body.linearVelocity = direction;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(stopTag))
        {
            direction = -direction;
        }
    }
}
