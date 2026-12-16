using UnityEngine;

[CreateAssetMenu(menuName = "Player/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("HP")]
    public float maxHP = 100;

    [Header("移動")]
    public float moveSpeed = 5f;
    public float jumpPower = 10f;

    [Header("剣")]
    public float attackTime = 0.5f;       // 剣を振っている間（動けない時間）

    [Header("魔法")]
    public float magicChargeTime = 0.4f;  // ため
    public float magicReleaseTime = 0.25f;   // 放ったあとの硬直
    public float bulletSpeed = 8f;

    [Header("回避")]
    public float dodgeTime = 0.3f;        // ダッシュしている時間
    public float dodgeSpeed = 12f;
    public float dodgeCooldown = 0.5f;    // 次に回避できるまで

    [Header("被ダメージ")]
    public float hurtSpeed = 3f; //攻撃を受けた時ののけぞり速度
    public float hurtTime = 0.4f;         // のけぞって動けない時間
    public float invincibleTime = 1.0f;   // そのあと無敵の時間
}
