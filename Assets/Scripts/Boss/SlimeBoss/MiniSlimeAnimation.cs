using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class MiniSlimeAnimation : MonoBehaviour
{

    [SerializeField]
    private MiniSlimeBehavior miniSlimeBehavior;

    [SerializeField]
    private MiniSlimeData data;

    [SerializeField]
    private MiniSlimeHealth health;

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private CancellationTokenSource flashCts;

    private void OnEnable()
    {
        miniSlimeBehavior.OnPlayAction += PlayAction;
        miniSlimeBehavior.OnActionEnd += BackToNormal;
        health.OnHurt += PlayHurtAction;
    }
    private void OnDisable()
    {
        miniSlimeBehavior.OnPlayAction -= PlayAction;
        miniSlimeBehavior.OnActionEnd -= BackToNormal;
        health.OnHurt -= PlayHurtAction;
    }

    private void PlayAction(string animation)
    {
        animator.Play(animation, 0, 0f);
    }

    private void BackToNormal()
    {
        animator.Play("MiniSlime_Idle", 0, 0f);
    }
    public void PlayHurtAction()
    {
        BodyColorChange().Forget();
    }
    private async UniTask BodyColorChange()
    {
        flashCts?.Cancel();
        flashCts?.Dispose();
        flashCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

        spriteRenderer.color = Color.red;
        await UniTask.Delay(TimeSpan.FromSeconds(data.flashTime), cancellationToken: flashCts.Token);
        spriteRenderer.color = Color.white;

    }

}
