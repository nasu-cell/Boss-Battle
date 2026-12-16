using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;
using System.Collections.Generic;
public class SlimeBossAI : MonoBehaviour
{
    private enum SlimeAction {Hop, Stomp, Split, Spit}

    [SerializeField]
    private SlimeBossData slimeBossData;

    [SerializeField]
    private SlimeBossBehavior slimeBossBehavior;

    [SerializeField]
    private SlimeBossHealth health;

    private CancellationTokenSource thinkCts;
    private SlimeAction action;

    void Start()
    {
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
                    await slimeBossBehavior.Hop();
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
            await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.thinkingTime), cancellationToken: thinkCts.Token);
        }
    }

    private SlimeAction DecideAction()
    {
        List<SlimeAction> candidates = new List<SlimeAction> { SlimeAction.Hop, SlimeAction.Stomp, SlimeAction.Spit, SlimeAction.Split};
        int n = UnityEngine.Random.Range(0, candidates.Count);
        return candidates[n];
    }
    private void Defeat()
    {
        thinkCts?.Cancel();
    }

}
