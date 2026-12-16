using UnityEngine;

[CreateAssetMenu(menuName = "Boss/MiniSlimeData")]
public class MiniSlimeData : ScriptableObject
{
    [Header("基本情報")]
    public float damage;
    public float maxHP;
    public float interval;

    [Header("移動")]
    public float minSpeedX;
    public float maxSpeedX;
    public float minSpeedY;
    public float maxSpeedY;
    public float chargeTime;
    
    [Header("被ダメージ")]
    public float flashTime = 0.1f;         //色が変わる時間

    [Header("死亡")]
    public float deadTime;

}