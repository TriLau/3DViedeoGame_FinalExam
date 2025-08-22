using Unity.Cinemachine;
using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    private PlayerInputHandler input;
    private PlayerMovement movement;

    public float rotationSpeed = 0.1f;

    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        Vector2 look = input.LookInput;

        transform.rotation *= Quaternion.Euler(0, look.x * rotationSpeed, 0);
    }
}
