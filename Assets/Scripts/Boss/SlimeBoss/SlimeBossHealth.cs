using System;
using UnityEngine;

public class SlimeBossHealth : MonoBehaviour, IDamageable
{
    public event Action OnHurt;
    public event Action OnDefeat;

    [SerializeField]
    private SlimeBossData slimeBossData;

    [SerializeField]
    private float bossHP;
    public float BossHP => bossHP;
    private bool isDefeated = false;

    void Awake()
    {
        bossHP = slimeBossData.maxHP;
    }

    public void TakeDamage(float damage)
    {
        if (isDefeated)
        {
            return;
        }
        bossHP -= damage;
        bossHP = Mathf.Max(0, bossHP);
        OnHurt?.Invoke();
        if(bossHP <= 0)
        {
            isDefeated = true;
            OnDefeat?.Invoke();
        }

    }
}
