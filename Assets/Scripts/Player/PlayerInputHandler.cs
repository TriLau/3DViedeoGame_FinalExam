using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool RunPressed { get; private set; }
    public bool AimPressed { get; private set; }
    public bool PullOutPressed { get; private set; }
    public Vector2 LookInput { get; private set; }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
            RunPressed = true;
        else if (context.canceled)
            RunPressed = false;
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            AimPressed = true;
        }
        else if (context.canceled)
        {
            AimPressed = false;
        }
    }

    public void OnPullOut(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            PullOutPressed = !PullOutPressed;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }
}
