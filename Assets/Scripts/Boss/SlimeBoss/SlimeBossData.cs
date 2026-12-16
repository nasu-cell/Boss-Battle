using UnityEngine;

[CreateAssetMenu(menuName = "Boss/SlimeBossData")]
public class SlimeBossData : ScriptableObject
{
    [Header("HP")]
    public float maxHP = 100;
    [Header("移動")]
    public float moveSpeed = 5f;
    public float jumpPower = 10f;

    [Header("踏みつけ")]


    [Header("被ダメージ")]
    public float flashTime = 0.1f;         //色が変わる時間
}
