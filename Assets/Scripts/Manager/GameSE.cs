using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SEEntry
{
    public string name;
    public AudioClip clip;
}
public class GameSE : MonoBehaviour
{
    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    private AudioManager audioManager;

    [SerializeField]
    private List<SEEntry> entries = new List<SEEntry>();

    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private SwordHitBox hitBox;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private SlimeBossBehavior slimeBossBehavior;

    private void OnEnable()
    {
        gameManager.OnGameEnd += TellSE;
        playerController.OnMovement += TellSE;
        hitBox.OnHit += PlayerAttackHit;
        playerHealth.OnHurt += PlayerHurtSE;
        slimeBossBehavior.OnMovement += TellSE;
    }
    private void OnDisable()
    {
        gameManager.OnGameEnd -= TellSE;
        playerController.OnMovement -= TellSE;
        hitBox.OnHit -= PlayerAttackHit;
        playerHealth.OnHurt -= PlayerHurtSE;
        slimeBossBehavior.OnMovement -= TellSE;
    }

    private void TellSE(string movement)
    {
        foreach (var entry in entries)
        {
            if (entry.name == movement)
            {
                audioManager.PlaySE(entry.clip);
                return;
            }
        }
    }

    private void PlayerAttackHit()
    {
        TellSE("AttackHit");
    }
    private void PlayerHurtSE()
    {
        TellSE("Hurt");
    }
}
