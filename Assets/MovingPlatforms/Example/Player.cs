using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float speed = 5;
    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpForce = 5;
    private List<Rigidbody2D> surfaces = new ();

    private Vector2 direction;

    private void OnEnable()
    {
        move.action.performed += Move;
        move.action.canceled += Move;
        move.action.Enable();
        jump.action.performed += Jump;
        jump.action.Enable();
    }

    private void OnDisable()
    {
        jump.action.Disable();
        jump.action.performed -= Jump;
        move.action.Disable();
        move.action.performed -= Move;
        move.action.canceled -= Move;
    }

    private void Move(InputAction.CallbackContext context)
    {
        direction = context.ReadValue<Vector2>();
    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (surfaces.Count > 0)
        {
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private Vector2 TotalSurfaceVelocity()
    {
        Vector2 velocity = Vector2.zero;
        foreach (Rigidbody2D surface in surfaces)
        {
            velocity += surface.linearVelocity;
        }
        return velocity;
    }

    private void FixedUpdate()
    {
        if (surfaces.Count == 0)
        {
            return;
        }

        Vector2 groundVelocity = TotalSurfaceVelocity();
        Vector2 velocity = groundVelocity + direction * speed;
        Vector2 difference = velocity - body.linearVelocity;
        difference.y = 0;
        body.AddForce(difference * acceleration * body.mass);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Surface"))
        {
            Rigidbody2D surface = collision.rigidbody;
            if (surface != null)
            {
                surfaces.Add(surface);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Surface"))
        {
            Rigidbody2D surface = collision.rigidbody;
            if (surface != null)
            {
                surfaces.Remove(surface);
            }
        }
    }
}
