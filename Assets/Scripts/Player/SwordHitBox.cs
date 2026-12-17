using System;
using UnityEngine;

public class SwordHitBox : MonoBehaviour
{
    public event Action OnHit;

    [SerializeField]
    private PlayerData playerData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(playerData.attackDamage);
            OnHit?.Invoke();
        }
    }
}
