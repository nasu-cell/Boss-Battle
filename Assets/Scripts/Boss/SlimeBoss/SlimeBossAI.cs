using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using System.Collections.Generic;
public class SlimeBossAI : MonoBehaviour
{
    private enum SlimeAction {Hop, Stomp, Split, Spit}

    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    private Transform player;

    [SerializeField]
    private Transform leftLimit;
    [SerializeField]
    private Transform rightLimit;

    [SerializeField]
    private SlimeBossData slimeBossData;

    [SerializeField]
    private SlimeBossBehavior slimeBossBehavior;

    [SerializeField]
    private SlimeBossHealth health;

    private CancellationTokenSource thinkCts;
    private int hopCount = 0;
    private int hopRequiredCount;
    private SlimeAction lastAction;
    private SlimeAction action;
    private bool isNear;

    void Start()
    {
        hopRequiredCount = UnityEngine.Random.Range(slimeBossData.minHopCount, slimeBossData.maxHopCount + 1);
    }
    private void OnDestroy()
    {
        thinkCts?.Cancel();
        thinkCts?.Dispose();
    }
    public async UniTask Think()
    {
        thinkCts?.Cancel();
        thinkCts?.Dispose();
        thinkCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

        while (true)
        {
            action = DecideAction();
            switch (action)
            {
                case SlimeAction.Hop:
                    int direction = DecideDirection();
                    await slimeBossBehavior.Hop(direction);
                    break;
                case SlimeAction.Stomp:
                    await slimeBossBehavior.Stomp();
                    break;
                case SlimeAction.Spit:
                    await slimeBossBehavior.Spit();
                    break;
                case SlimeAction.Split:
                    await slimeBossBehavior.Split();
                    break;
            }
            float interval = (health.BossHP > slimeBossData.judgeHP) ? slimeBossData.thinkingTime : slimeBossData.thinkingTime2;
            await UniTask.Delay(TimeSpan.FromSeconds(interval), cancellationToken: thinkCts.Token);
        }
    }

    private SlimeAction DecideAction()
    {
        if (hopCount < hopRequiredCount)
        {
            hopCount++;
            return SlimeAction.Hop;
        }

        hopCount = 0;
        hopRequiredCount = UnityEngine.Random.Range(slimeBossData.minHopCount, slimeBossData.maxHopCount + 1);

        isNear = Mathf.Abs(transform.position.x - player.position.x) <= slimeBossData.judgeDistance;
        float stompNum = isNear ? slimeBossData.stompNumNear : slimeBossData.stompNumFar;
        float spitNum = isNear ? slimeBossData.spitNumNear : slimeBossData.spitNumFar;
        float splitNum = isNear ? slimeBossData.splitNumNear : slimeBossData.splitNumFar;

        switch (lastAction)
        {
            case SlimeAction.Stomp:
                stompNum = 0f;
                break;

            case SlimeAction.Spit:
                spitNum = 0f;
                break;
            case SlimeAction.Split:
                splitNum = 0f;
                break;
        }

        if(slimeBossBehavior.MiniSlimeCount >= slimeBossData.miniMaxCount)
        {
            splitNum = 0f;
        }

        float actionNum = stompNum + spitNum + splitNum;
        float n = UnityEngine.Random.Range(0f, actionNum);

        if(n < stompNum)
        {
            lastAction = SlimeAction.Stomp;
            return SlimeAction.Stomp;
        }
        else if(n - stompNum < spitNum)
        {
            lastAction = SlimeAction.Spit;
            return SlimeAction.Spit;
        }
        else
        {
            lastAction = SlimeAction.Split;
            return SlimeAction.Split;
        }
    }
    private int DecideDirection()
    {
        if(transform.position.x <= leftLimit.position.x)
        {
            return 1;
        }
        else if(transform.position.x >= rightLimit.position.x)
        {
            return -1;
        }
        else
        {
            return (transform.position.x <= player.position.x) ? 1 : -1;
        }
    }
    public void GameClear()
    {
        thinkCts?.Cancel();
        slimeBossBehavior.Defeat().Forget();
    }
    public void GameOver()
    {
        thinkCts?.Cancel();
        slimeBossBehavior.StopMiniSlimes();
    }

}
