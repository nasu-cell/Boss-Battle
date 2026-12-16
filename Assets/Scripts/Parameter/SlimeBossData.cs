using UnityEngine;

[CreateAssetMenu(menuName = "Boss/SlimeBossData")]
public class SlimeBossData : ScriptableObject
{
    [Header("基本情報")]
    public float gravity = 1f;
    public float damage;

    [Header("AI")]
    public float thinkingTime = 1f; //次の行動をするまでの時間

    [Header("HP")]
    public float maxHP = 100;
    [Header("移動")]
    public float chargeTime = 0.2f; //ジャンプ前の溜め時間
    public float moveSpeed = 5f; //横移動の速度
    public float jumpPower = 10f; //ジャンプ力
    public float landTime = 0.5f; //着地隙

    [Header("踏みつけ")]
    public float stompChargeTime;
    public float stompStopTime;
    public float stompUpSpeed;
    public float stompDownSpeed;
    public float stompLandTime;
    public float shockwaveSpeed;
    public float shockwaveDamage;
    public float shockwaveLifeSpan;
    
    [Header("スライム弾")]
    public float spitChargeTime;
    public int spitCount;
    public float spitTime;
    public float spitMinSpeedX;
    public float spitMaxSpeedX;
    public float spitMinSpeedY;
    public float spitMaxSpeedY;
    public float spitWaitTime;
    public float spitDamage;
    public float spitLifeSpan;

    [Header("被ダメージ")]
    public float flashTime = 0.1f;         //色が変わる時間

    [Header("撃墜")]
    public float firstTime;
    public float lastTime;
}
