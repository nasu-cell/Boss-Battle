using System;
using UnityEngine;
using Cysharp.Threading.Tasks;
public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    GameManager gameManager;

    [SerializeField]
    private PlayerController playerController;
    private GameInput input;
    private float move;
    private int direction;
    

    void Awake()
    {
        input = new GameInput();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void OnDestroy()
    {
        input.Dispose();   
    }
    void Update()
    {
        if (!gameManager.IsPlaying)
        {
            playerController.Move(0, 0);
            return;
        }

        move = input.GamePlay.Move.ReadValue<float>();
        direction = (move > 0.1f) ? 1 : (move < -0.1f) ? -1 : 0;

        playerController.Move(move, direction);

        if (input.GamePlay.Jump.WasPressedThisFrame())
        {
            playerController.Jump();
        }

        if (input.GamePlay.Attack.WasPressedThisFrame())
        {
            playerController.Attack().Forget();
        }

        if (input.GamePlay.Magic.WasPressedThisFrame())
        {
            playerController.Magic().Forget();
        }

        if (input.GamePlay.Dodge.WasPressedThisFrame())
        {
            playerController.Dodge().Forget();
        }

    }
}
