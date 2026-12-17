using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public class MiniSlimeBehavior : MonoBehaviour
{
    public enum State {Normal, Dead}
    public event Action<string> OnPlayAction;
    public event Action OnActionEnd;
    public event Action<MiniSlimeBehavior> OnMinusCount;

    [SerializeField]
    private MiniSlimeData data;

    [SerializeField]
    private MiniSlimeHealth health;

    [SerializeField]
    private AudioSource seSource;

    [SerializeField]
    private AudioClip seClip;
    
    [SerializeField]
    private Rigidbody2D rb;
    private State state = State.Normal;
    private bool isGround = true;
    private CancellationTokenSource thinkCts;
    private CancellationTokenSource actionCts;
    private Transform player;
    void Start()
    {
        Think().Forget();
    }

    private void OnEnable()
    {
        health.OnDefeat += DefeatAction;
    }
    private void OnDisable()
    {
        health.OnDefeat -= DefeatAction;
    }
    public void SetTarget(Transform target)
    {
        player = target;
    }

    private async UniTask Think()
    {
        thinkCts = CtsReset(thinkCts);

        while (true)
        {
            await Hop();
            await UniTask.Delay(TimeSpan.FromSeconds(data.interval), cancellationToken: thinkCts.Token);
        }
    }
    private async UniTask Hop()
    {
        if(state == State.Dead)
        {
            return;
        }
        actionCts = CtsReset(actionCts);

        int direction = (transform.position.x <= player.position.x) ? 1 : -1;
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * direction, transform.localScale.y, transform.localScale.z);
        OnPlayAction?.Invoke("Mini_Charge");
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(data.chargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();
        
        if (canceled)
        {
            return;
        }

        rb.linearVelocityX = UnityEngine.Random.Range(data.minSpeedX, data.maxSpeedX) * direction;
        rb.linearVelocityY = UnityEngine.Random.Range(data.minSpeedY, data.maxSpeedY);
        isGround = false;
        OnPlayAction?.Invoke("Mini_Rise");
        seSource.PlayOneShot(seClip);
        canceled = await UniTask.WaitUntil(() => isGround, cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        OnActionEnd?.Invoke();
        rb.linearVelocityX = 0;
        state = State.Normal;

    }
    
    public void DefeatAction()
    {
        Defeat().Forget();
    }
    public async UniTask Defeat()
    {
        if(state == State.Dead)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Dead;
        rb.linearVelocityX = 0;
        rb.linearVelocityY = 0;

        OnPlayAction?.Invoke("Mini_Defeat");
        OnMinusCount?.Invoke(this);
        await UniTask.Delay(TimeSpan.FromSeconds(data.deadTime), cancellationToken: actionCts.Token);
        Destroy(gameObject);
    }

    public void StopThinking()
    {
        thinkCts?.Cancel();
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

        if(collision.gameObject.TryGetComponent(out IDamageable damageable) && !(state == State.Dead))
        {
            damageable.TakeDamage(data.damage);
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (state != State.Dead)
        {
            if (collision.gameObject.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(data.damage);
            }
        }
    }
}

