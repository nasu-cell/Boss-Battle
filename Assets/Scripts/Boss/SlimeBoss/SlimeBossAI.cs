using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using System.Collections.Generic;
public class SlimeBossAI : MonoBehaviour
{
    private enum SlimeAction {Hop, Stomp, Split, Spit}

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

    void Start()
    {
        hopRequiredCount = UnityEngine.Random.Range(slimeBossData.minHopCount, slimeBossData.maxHopCount + 1);
        Think().Forget();
    }
    private void OnEnable()
    {
        health.OnDefeat += Defeat;
    }
    private void OnDisable()
    {
        health.OnDefeat -= Defeat;
    }
    private void OnDestroy()
    {
        thinkCts?.Cancel();
        thinkCts?.Dispose();
    }
    private async UniTask Think()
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
            await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.thinkingTime), cancellationToken: thinkCts.Token).SuppressCancellationThrow();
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

        List<SlimeAction> candidates = new List<SlimeAction> { SlimeAction.Stomp, SlimeAction.Spit, SlimeAction.Split };

        candidates.RemoveAll(a => a == lastAction);

        lastAction = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        return candidates[UnityEngine.Random.Range(0, candidates.Count)];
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
    private void Defeat()
    {
        thinkCts?.Cancel();
    }

}
