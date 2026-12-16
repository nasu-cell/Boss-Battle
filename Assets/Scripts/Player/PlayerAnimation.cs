using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField]
    private PlayerController playerController;

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField] 
    private Rigidbody2D rb;
    void Start()
    {
        
    }

    private void OnEnable()
    {
        playerController.OnPlayAction += PlayAction;
        playerController.OnActionEnd += BackToNormal;
    }
    private void OnDisable()
    {
        playerController.OnPlayAction -= PlayAction;
        playerController.OnActionEnd -= BackToNormal;
    }

    void Update()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocityX));
        animator.SetFloat("JumpPower", rb.linearVelocityY);
        animator.SetBool("IsGround", playerController.IsGround);

       Color c = spriteRenderer.color;
       c.a = (Mathf.FloorToInt(Time.time * 15) % 2 == 0 && playerController.IsInvincible) ? 0.3f : 1f;
       spriteRenderer.color = c;
       
    }

    private void PlayAction(string animation)
    {
        animator.Play(animation, 0, 0f);
    }
    private void BackToNormal()
    {
        animator.Play("Player_Idle", 0, 0f);
    }
}
