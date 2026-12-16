using UnityEngine;

public class SpitBullet : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    private float damage;
    public void SetStatus(float speedX, float speedY, float direction, float damage, float lifeSpan)
    {
        transform.localScale = new Vector3(transform.localScale.x * direction, transform.localScale.y, transform.localScale.z);
        rb.linearVelocityX = speedX * direction;
        rb.linearVelocityY = speedY;
        this.damage = damage;
        Destroy(gameObject, lifeSpan);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damage);
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
