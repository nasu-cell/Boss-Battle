using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action OnHurt;
    public event Action OnDefeat;

    [SerializeField]
    private PlayerData playerData;

    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private float hp;
    private bool isDefeated = false;

    public float HP => hp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        hp = playerData.maxHP;
    }
    public void TakeDamage(float damage)
    {
        if (!playerController.CanTakeDamage || isDefeated)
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
