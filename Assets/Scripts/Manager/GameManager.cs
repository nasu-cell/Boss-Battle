using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public event Action<string> OnGameEnd;

    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private SlimeBossAI slimeBossAI;

    [SerializeField]
    private SlimeBossBehavior slimeBossBehavior;
    [SerializeField]
    private SlimeBossHealth bossHealth;

    [SerializeField]
    private UIManager uiManager;

    [SerializeField]
    private AudioManager audioManager;
    private CancellationTokenSource countCts;
    private CancellationTokenSource gameCts;

    [SerializeField]
    private float beforeResultTime;
    private bool isPlaying;
    public bool IsPlaying => isPlaying;
    void Start()
    {
        GameStart().Forget();
    }

    private void OnEnable()
    {
        playerHealth.OnDefeat += GameOverEvent;
        bossHealth.OnDefeat += GameClearEvent;
    }
    private void OnDisable()
    {
        playerHealth.OnDefeat -= GameOverEvent;
        bossHealth.OnDefeat -= GameClearEvent;
    }

    private async UniTask GameStart()
    {
        countCts = CtsReset(countCts);

        audioManager.PlayCount();
        uiManager.ShowCountdown(3);
        await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: countCts.Token);
        uiManager.ShowCountdown(2);
        await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: countCts.Token);
        uiManager.ShowCountdown(1);
        await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: countCts.Token);
        uiManager.ShowCountdown(0);
        audioManager.StopBGM();
        audioManager.PlayBGM();
        isPlaying = true;
        slimeBossAI.Think().Forget();
        await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: countCts.Token);
        uiManager.ShowCountdown(4);
    }

    private void GameClearEvent()
    {
        GameClear().Forget();
    }
    private void GameOverEvent()
    {
        GameOver().Forget();
    }
    private async UniTask GameClear()
    {
        if (!isPlaying)
        {
            return;
        }
        isPlaying = false;
        gameCts = CtsReset(gameCts);
        slimeBossAI.GameClear();
        playerController.Invincible();
        await UniTask.Delay(TimeSpan.FromSeconds(beforeResultTime), cancellationToken: gameCts.Token);
        uiManager.ShowResult(true);
        OnGameEnd?.Invoke("GameClear");
        audioManager.StopBGM();
    }
    private async UniTask GameOver()
    {
        if (!isPlaying)
        {
            return;
        }
        isPlaying = false;
        gameCts = CtsReset(gameCts);
        playerController.Defeat().Forget();
        slimeBossAI.GameOver();
        await UniTask.Delay(TimeSpan.FromSeconds(beforeResultTime), cancellationToken: gameCts.Token);
        uiManager.ShowResult(false);
        OnGameEnd?.Invoke("GameOver");
        audioManager.StopBGM();
    }

    private CancellationTokenSource CtsReset(CancellationTokenSource cts)
    {
        cts?.Cancel();
        cts?.Dispose();
        return CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
    }
}
