using System;
using UnityEngine;

public class SlimeBossBehavior : MonoBehaviour
{
    public enum State {Normal, Move, Stomp, Spit, Split, Hurt, Defeat }
    public event Action<string> OnPlayAction;
    public event Action OnActionEnd;

    [SerializeField]
    private SlimeBossData slimeBossData;
    private Rigidbody2D rb;
    private State state = State.Normal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
