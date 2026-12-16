using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class PlayerController : MonoBehaviour
{
    public enum State {Normal, Attack, Magic, Dodge, Hurt, Dead}

    public event Action<string> OnPlayAction;
    public event Action OnActionEnd;

    [SerializeField]
    private PlayerData playerData;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private BoxCollider2D swordHitBox;

    [SerializeField]
    private GameObject bullet;

    [SerializeField]
    private Transform magicSpawnPoint;

    [SerializeField]
    private Rigidbody2D rb;
    private State state = State.Normal;
    private float move;
    private bool isGround = true;
    private bool isDodge = false;
    private int facing = 1;
    private CancellationTokenSource actionCts;
    private CancellationTokenSource dodgeCts;
    private CancellationTokenSource hurtCts;
    private bool isInvincible = false;

    public float MoveSpeed => move;
    public bool IsGround => isGround;
    public bool IsDodge => isDodge;
    public bool IsInvincible => isInvincible;
    public bool CanTakeDamage => !isInvincible && (state != State.Dodge) && (state != State.Dead);
    public bool IsDead => (state == State.Dead);

    private void OnEnable()
    {
        playerHealth.OnHurt += HurtEvent;
        playerHealth.OnDefeat += DefeatEvent;
    }
    private void OnDisable()
    {
        playerHealth.OnHurt -= HurtEvent;
        playerHealth.OnDefeat -= DefeatEvent;
    }

    // Update is called once per frame
    void Update()
    {

        if(state == State.Normal)
        {
            rb.linearVelocityX = move * playerData.moveSpeed;
        }
    }
    public void Move(float move, int direction)
    {
        this.move = move;
        if(direction == 0 || state == State.Dead)
        {
            return;
        }
        facing = direction;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * facing;
        transform.localScale = s;
    }
    public void Jump()
    {
        if (!isGround || state == State.Dead)
        {
            return;
        }
        rb.linearVelocityY = playerData.jumpPower;
        isGround = false;
    }
    public async UniTask Attack()
    {
        if(state != State.Normal)
        { 
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Attack;
        OnPlayAction?.Invoke("Player_Attack");
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.attackTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            AttackEndEvent();
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();

    }
    public async UniTask Magic()
    {
        if (state != State.Normal)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Magic;
        OnPlayAction?.Invoke("Player_MagicCharge");
        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.magicChargeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        OnPlayAction?.Invoke("Player_MagicRelease");
        MagicBullet magicBullet = Instantiate(bullet, magicSpawnPoint.position, transform.rotation).GetComponent<MagicBullet>();
        magicBullet.SetMove(playerData, facing);
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.magicReleaseTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();

    }
    public async UniTask Dodge()
    {
        if (state != State.Normal || isDodge)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Dodge;
        isDodge = true;
        OnPlayAction?.Invoke("Player_Dodge");
        rb.linearVelocityX = facing * playerData.dodgeSpeed;

        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.dodgeTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        dodgeCts = CtsReset(dodgeCts);

        state = State.Normal;
        OnActionEnd?.Invoke();
        canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.dodgeCooldown), cancellationToken: dodgeCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        isDodge = false;

    }
    public async UniTask Hurt()
    {
        if (state == State.Dodge || isInvincible)
        {
            return;
        }

        actionCts = CtsReset(actionCts);

        state = State.Hurt;
        OnPlayAction?.Invoke("Player_Hurt");
        isInvincible = true;
        rb.linearVelocityX = -facing * playerData.hurtSpeed;

        bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(playerData.hurtTime), cancellationToken: actionCts.Token).SuppressCancellationThrow();

        if (canceled)
        {
            return;
        }

        state = State.Normal;
        OnActionEnd?.Invoke();

        hurtCts = CtsReset(hurtCts);

        await UniTask.Delay(TimeSpan.FromSeconds(playerData.invincibleTime), cancellationToken: hurtCts.Token).SuppressCancellationThrow();
        
        isInvincible = false;

    }
    public void AttackStartEvent()
    {
        swordHitBox.enabled = true;
    }
    public void AttackEndEvent()
    {
        swordHitBox.enabled = false;
    }

    private void HurtEvent()
    {
        Hurt().Forget();
    }
    private void DefeatEvent()
    {
        actionCts = CtsReset(actionCts);
        state = State.Dead;
        rb.linearVelocityX = 0f;
    }
    private CancellationTokenSource CtsReset(CancellationTokenSource cts)
    {
        cts?.Cancel();
        cts?.Dispose();
        return CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
}
