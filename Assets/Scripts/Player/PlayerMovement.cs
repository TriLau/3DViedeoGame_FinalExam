using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private PlayerInputHandler input;

    public Vector3 MoveDirection { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputHandler>();
    }

    void Update()
    {
        Vector2 move = input.MoveInput;
        MoveDirection = new Vector3(move.x, 0f, move.y);
    }
}
