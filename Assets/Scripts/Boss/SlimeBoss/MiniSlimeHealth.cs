using System;
using UnityEngine;

public class MiniSlimeHealth : MonoBehaviour, IDamageable
{
    public event Action OnHurt;
    public event Action OnDefeat;

    [SerializeField]
    private MiniSlimeData data;
    private float hp;

    private bool isDefeated = false;
    void Awake()
    {
        hp = data.maxHP;
    }
    public void TakeDamage(float damage)
    {
        if (isDefeated)
        {
            return;
        }

        hp -= damage;
        hp = Mathf.Max(0, hp);
        OnHurt?.Invoke();

        if(hp <= 0)
        {
            isDefeated=true;
            OnDefeat?.Invoke();
        }
    }
}
