using UnityEngine;

public class MagicBullet : MonoBehaviour
{
    private PlayerData playerData;
    private Rigidbody2D rb;
    private float moveSpeed;
    private int direction;

    [SerializeField]
    private GameObject magicEffect;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetMove(PlayerData data, int facing)
    {
        playerData = data;
        moveSpeed = playerData.bulletSpeed * facing;
        direction = facing;
        transform.localScale = new Vector3(transform.localScale.x * facing, transform.localScale.y, transform.localScale.z);
        rb.linearVelocityX = moveSpeed;
        Destroy(gameObject, playerData.lifeSpan);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(playerData.bulletDamage);
            Instantiate(magicEffect, transform.position + playerData.effectOffset * direction, transform.rotation);
            Destroy(gameObject);
        }
    }
}
