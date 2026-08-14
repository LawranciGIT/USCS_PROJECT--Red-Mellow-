using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    public float MoveInput { get; private set; }

    public bool JumpRequested { get; private set; }

    public void OnMove(InputValue value)
    {
        MoveInput = value.Get<float>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            JumpRequested = true;
        }
    }

    public void ConsumeJump()
    {
        JumpRequested = false;
    }
}
