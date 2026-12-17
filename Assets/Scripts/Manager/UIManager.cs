using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private PlayerData playerData;

    [SerializeField]
    private SlimeBossHealth slimeBossHealth;

    [SerializeField]
    private SlimeBossData slimeBossData;

    [SerializeField]
    private Image hpFillPlayer;

    [SerializeField]
    private Image hpFillBoss;

    [SerializeField]
    private GameObject gameClearImage;
    [SerializeField]
    private GameObject gameOverImage;

    [SerializeField]
    private GameObject buttons;

    [SerializeField]
    private List<GameObject> countDown = new List<GameObject>();

    private void OnEnable()
    {
        playerHealth.OnHurt += PlayerHPUpdate;
        slimeBossHealth.OnHurt += BossHPUpdate;
    }
    private void OnDisable()
    {
        playerHealth.OnHurt -= PlayerHPUpdate;
        slimeBossHealth.OnHurt -= BossHPUpdate;
    }
    public void PlayerHPUpdate()
    {
        float amount = playerHealth.HP / playerData.maxHP;
        hpFillPlayer.fillAmount = amount;
    }
    public void BossHPUpdate()
    {
        float amount = slimeBossHealth.BossHP / slimeBossData.maxHP;
        hpFillBoss.fillAmount = amount;
    }

    public void ShowCountdown(int n)
    {
        if(n == countDown.Count -1)
        {
            countDown[n].SetActive(true);
        }
        else if(n == countDown.Count)
        {
            countDown[0].SetActive(false);
        }
        else
        {
            countDown[n+1].SetActive(false);
            countDown[n].SetActive(true);
        }
    }
    public void ShowResult(bool isClear)
    {
        if (isClear)
        {
            gameClearImage.SetActive(true);
        }
        else
        {
            gameOverImage.SetActive(true);
        }
        
        buttons.SetActive(true);
    }

}
