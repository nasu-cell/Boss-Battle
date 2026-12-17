using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


public class SlimeBossBehavior : MonoBehaviour
{
    public enum State { Normal, Move, Stomp, Spit, Split, Hurt, Defeat }
    public event Action<string> OnPlayAction;
    public event Action<string> OnMovement;
    public event Action OnActionEnd;

    [SerializeField]
    private Transform player;

    [SerializeField]
    private SlimeBossData slimeBossData;
    [SerializeField]
    private SlimeBossHealth health;
    [SerializeField]
    private GameObject shockwaveObject;

    [SerializeField]
    private Transform leftShockwavePoint;
    [SerializeField]
    private Transform rightShockwavePoint;

    [SerializeField]
    private GameObject spitBulletObject;

    [SerializeField]
    private Transform spitPoint;

    [SerializeField]
    private GameObject miniSlime;

    [SerializeField]
    private Transform splitPoint1;

    [SerializeField]
    private Transform splitPoint2;

    [SerializeField]
    private Rigidbody2D rb;
    private State state = State.Normal;
    private bool isGround = true;
    private CancellationTokenSource actionCts;
    private List<MiniSlimeBehavior> miniSlimes = new List<MiniSlimeBehavior>();
    public int MiniSlimeCount => miniSlimes.Count;
    public async UniTask Hop(int direction)
    {
        if (state != State.Normal || !isGround)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Move;
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * direction, transform.localScale.y, transform.localScale.z);

        OnPlayAction?.Invoke("Boss_Hop");
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.chargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        rb.linearVelocityX = slimeBossData.moveSpeed * direction;
        rb.linearVelocityY = slimeBossData.jumpPower;
        isGround = false;
        OnPlayAction?.Invoke("Boss_Rise");
        OnMovement?.Invoke("Rise");
        canceled = await UniTask.WaitUntil(() => rb.linearVelocityY <= 0, cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        OnPlayAction?.Invoke("Boss_Fall");
        canceled = await UniTask.WaitUntil(() => isGround, cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        OnPlayAction?.Invoke("Boss_Land");
        rb.linearVelocityX = 0;
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.landTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();

    }

    public async UniTask Stomp()
    {
        if (state != State.Normal || !isGround)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Stomp;
        OnPlayAction?.Invoke("Boss_StompCharge");
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.stompChargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        rb.linearVelocityY = slimeBossData.stompUpSpeed;
        isGround = false;
        OnPlayAction?.Invoke("Boss_Rise");
        OnMovement?.Invoke("Rise");
        canceled = await UniTask.WaitUntil(() => rb.linearVelocityY <= 0, cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }
        rb.gravityScale = 0;
        float chaseSpeed = (player.position.x - transform.position.x) / slimeBossData.stompStopTime;
        rb.linearVelocityX = chaseSpeed;
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.stompStopTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            rb.gravityScale = slimeBossData.gravity;
            return;
        }

        rb.gravityScale = slimeBossData.gravity;
        rb.linearVelocityX = 0;
        rb.linearVelocityY = slimeBossData.stompDownSpeed;
        OnPlayAction?.Invoke("Boss_StompFall");
        canceled = await UniTask.WaitUntil(() => isGround, cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        rb.linearVelocityY = 0;
        OnPlayAction?.Invoke("Boss_StompLand");
        OnMovement?.Invoke("Land");
        Shockwave leftShockwave = Instantiate(shockwaveObject, leftShockwavePoint.position, shockwaveObject.transform.rotation).GetComponent<Shockwave>();
        Shockwave rightShockwave = Instantiate(shockwaveObject, rightShockwavePoint.position, shockwaveObject.transform.rotation).GetComponent<Shockwave>();
        leftShockwave.SetStatus(slimeBossData.shockwaveSpeed, -transform.localScale.x, slimeBossData.shockwaveDamage, slimeBossData.shockwaveLifeSpan);
        rightShockwave.SetStatus(slimeBossData.shockwaveSpeed, transform.localScale.x, slimeBossData.shockwaveDamage, slimeBossData.shockwaveLifeSpan);
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.stompLandTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();

    }
    public async UniTask Spit()
    {
        if (state != State.Normal || !isGround)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Spit;
        bool canceled;
        for (int i = 0; i < slimeBossData.spitCount; i++)
        {
            int direction = transform.position.x <= player.transform.position.x ? 1 : -1;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * direction, transform.localScale.y, transform.localScale.z);
            OnPlayAction?.Invoke("Boss_SpitCharge");
            canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.spitChargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

            if (canceled)
            {
                return;
            }

            OnPlayAction?.Invoke("Boss_SpitShot");
            OnMovement?.Invoke("Spit");
            float speedX = UnityEngine.Random.Range(slimeBossData.spitMinSpeedX, slimeBossData.spitMaxSpeedX);
            float speedY = UnityEngine.Random.Range(slimeBossData.spitMinSpeedY, slimeBossData.spitMaxSpeedY);
            SpitBullet spitBullet = Instantiate(spitBulletObject, spitPoint.position, spitBulletObject.transform.rotation).GetComponent<SpitBullet>();
            spitBullet.SetStatus(speedX, speedY, direction, slimeBossData.spitDamage, slimeBossData.spitLifeSpan);
            canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.spitTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();
            if (canceled)
            {
                return;
            }
        }

        canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.spitWaitTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();
    }
    public async UniTask Split()
    {
        if(state != State.Normal || !isGround)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        OnPlayAction?.Invoke("Boss_SplitCharge");
        state = State.Split;
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.splitChargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        OnPlayAction?.Invoke("Boss_SplitRelease");
        OnMovement?.Invoke("Split");
        MiniSlimeBehavior miniSlime1 = Instantiate(miniSlime, splitPoint1.position, miniSlime.transform.rotation).GetComponent<MiniSlimeBehavior>();
        MiniSlimeBehavior miniSlime2 = Instantiate(miniSlime, splitPoint2.position, miniSlime.transform.rotation).GetComponent<MiniSlimeBehavior>();
        miniSlime1.OnMinusCount += MiniMinusCount;
        miniSlime2.OnMinusCount += MiniMinusCount;
        miniSlime1.SetTarget(player);
        miniSlime2.SetTarget(player);
        miniSlimes.Add(miniSlime1);
        miniSlimes.Add(miniSlime2);
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.splitTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();
    }
    private void MiniMinusCount(MiniSlimeBehavior miniSlime)
    {
        miniSlimes.Remove(miniSlime);
    }
    public async UniTask Defeat()
    {
        if (state == State.Defeat)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Defeat;
        rb.linearVelocityX = 0;
        rb.gravityScale = slimeBossData.gravity;

        foreach(var miniSlime in miniSlimes)
        {
            Destroy(miniSlime.gameObject);
        }
        miniSlimes.Clear();

        OnPlayAction?.Invoke("Boss_Defeat0");
        await UniTask.Delay(TimeSpan.FromSeconds(slimeBossData.deadTime), cancellationToken: actionCts.Token);
        OnPlayAction?.Invoke("Boss_Defeat1");
    }

    public void StopMiniSlimes()
    {
        foreach(var miniSlime in miniSlimes)
        {
            miniSlime.StopThinking();
        }
    }
    private CancellationTokenSource CtsReset(CancellationTokenSource cts)
    {
        cts?.Cancel();
        cts?.Dispose();
        return CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }

        if (collision.gameObject.TryGetComponent(out IDamageable damageable) && state != State.Defeat)
        {
            damageable.TakeDamage(slimeBossData.damage);
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if(state != State.Defeat)
        {
            if (collision.gameObject.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(slimeBossData.damage);
            }
        }
    }
}
