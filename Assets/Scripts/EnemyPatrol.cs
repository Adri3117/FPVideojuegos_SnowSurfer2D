
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 2f;

    [Header("Limites del movimiento")]
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private int direction = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (leftPoint == null || rightPoint == null)
            return;

        Vector2 nextPosition = rb.position +
            Vector2.right * direction * speed * Time.fixedDeltaTime;

        if (nextPosition.x >= rightPoint.position.x)
        {
            nextPosition.x = rightPoint.position.x;
            direction = -1;
            UpdateSpriteDirection();
        }
        else if (nextPosition.x <= leftPoint.position.x)
        {
            nextPosition.x = leftPoint.position.x;
            direction = 1;
            UpdateSpriteDirection();
        }

        rb.MovePosition(nextPosition);
    }

    private void UpdateSpriteDirection()
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = direction < 0;
    }
}
