using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Platform : MonoBehaviour
{
    [SerializeField] private Vector2 forward = Vector2.right;
    [SerializeField] private string stopTagName = "Stop";
    private TagHandle stopTag;
    private Vector2 direction;
    private Rigidbody2D body;

    private void Awake()
    {
        stopTag = TagHandle.GetExistingTag(stopTagName);
        body = GetComponent<Rigidbody2D>();
        direction = forward;
    }

    private void FixedUpdate()
    {
        body.linearVelocity = direction;
        body.totalForce = Vector2.zero;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        body.linearVelocity = direction;
        body.totalForce = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(stopTag))
        {
            direction = -direction;
        }
    }
}
