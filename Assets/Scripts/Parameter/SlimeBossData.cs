using UnityEngine;

[CreateAssetMenu(menuName = "Boss/SlimeBossData")]
public class SlimeBossData : ScriptableObject
{
    [Header("基本情報")]
    public float gravity = 1f;
    public float damage;
    public float maxHP = 100;

    [Header("AI")]
    public float thinkingTime = 1f; //次の行動をするまでの時間
    public float thinkingTime2; //後半戦の行動までの時間
    public int minHopCount;
    public int maxHopCount;
    public float judgeDistance;
    public float judgeHP; //ボスの行動を早める境界線
    public float stompNumNear;
    public float stompNumFar;
    public float spitNumNear;
    public float spitNumFar;
    public float splitNumNear;
    public float splitNumFar;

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

    [Header("分裂")]
    public float splitChargeTime;
    public int splitCount;
    public float splitTime;
    public int miniMaxCount;

    [Header("被ダメージ")]
    public float flashTime = 0.1f;         //色が変わる時間

    [Header("死亡")]
    public float deadTime;
}
