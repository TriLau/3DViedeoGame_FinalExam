using UnityEngine;
using Unity.Cinemachine;

public class PlayerCameraController : MonoBehaviour
{
    [Header("Cinemachine Cameras")]
    public GameObject freeLookCam;
    public GameObject aimCam;
    public GameObject camTarget;
    public float rotationSpeed = 0.1f;

    private PlayerInputHandler input;
    
    void Start()
    {
        input = GetComponent<PlayerInputHandler>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SetAimMode(false);
    }

    void Update()
    {
        camTarget.transform.position = transform.position;

        Vector2 look = input.LookInput;

        look.y = Mathf.Clamp(look.y, -45f, 45f);

        camTarget.transform.rotation *= Quaternion.Euler(-look.y * rotationSpeed, look.x * rotationSpeed, 0);

        SetAimMode(input.AimPressed);
    }

    void SetAimMode(bool isAiming)
    {
        freeLookCam.SetActive(!isAiming);
        aimCam.SetActive(isAiming);
    }
}
