using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;


public class SlimeBossAnimation : MonoBehaviour
{
    [SerializeField]
    private SlimeBossBehavior slimeBossBehavior;
    [SerializeField]
    private SlimeBossData slimeBossData;

    [SerializeField]
    private SlimeBossHealth health;

    [SerializeField]
    private Animator animator;
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private CancellationTokenSource flashCts;

    void Start()
    {
        
    }
    private void OnEnable()
    {
        slimeBossBehavior.OnPlayAction += PlayAction;
        slimeBossBehavior.OnActionEnd += BackToNormal;
        health.OnHurt += PlayHurtAction;
        health.OnDefeat += PlayDefeatAction;
    }
    private void OnDisable()
    {
        slimeBossBehavior.OnPlayAction -= PlayAction;
        slimeBossBehavior.OnActionEnd -= BackToNormal;
        health.OnHurt -= PlayHurtAction;
        health.OnDefeat -= PlayDefeatAction;
    }

    void Update()
    {
        
    }
    private void PlayAction(string animation)
    {
        animator.Play(animation, 0, 0f); ;
    }
    private void BackToNormal()
    {

    }
    private void PlayHurtAction()
    {
        BodyColorChange().Forget();
    }
    private async UniTask BodyColorChange()
    {
        flashCts?.Cancel();
        flashCts?.Dispose();
        flashCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

        spriteRenderer.color = Color.red;
        await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.hurtTime), cancellationToken: flashCts.Token);
        spriteRenderer.color = Color.white;
    }
    private void PlayDefeatAction()
    {

    }
}
