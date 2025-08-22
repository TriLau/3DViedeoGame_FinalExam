using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class AimingController : MonoBehaviour
{
    [SerializeField] private MultiAimConstraint aimConstraint;
    [SerializeField] private MultiAimConstraint bodyAimContraint;
    [SerializeField] private LayerMask mouseColliderLayerMask;
    [SerializeField] private Transform aimTarget;

    public Vector3 MouseWolrdPos { get; private set; }

    private PlayerInputHandler input;

    private void Start()
    {
        input = GetComponent<PlayerInputHandler>();
        
    }

    private void Update()
    {
        if (input.AimPressed)
        {
            //aimConstraint.weight = Mathf.Lerp(aimConstraint.weight, 1f, Time.deltaTime * 10f);
            //bodyAimContraint.weight = Mathf.Lerp(bodyAimContraint.weight, 1f, Time.deltaTime * 10f);

            //if (aimConstraint.weight > 0.99f)
            //{
            //    aimConstraint.weight = 1f;
            //    bodyAimContraint.weight = 1f;
            //}

            aimConstraint.weight = 1f;
            bodyAimContraint.weight = 1f;
        }
        else
        {
            //aimConstraint.weight = Mathf.Lerp(aimConstraint.weight, 0f, Time.deltaTime * 10f);
            //bodyAimContraint.weight = Mathf.Lerp(bodyAimContraint.weight, 0f, Time.deltaTime * 10f);

            //if (aimConstraint.weight < 0.01f)
            //{
            //    aimConstraint.weight = 0f;
            //    bodyAimContraint.weight = 0f;
            //}

            aimConstraint.weight = 0f;
            bodyAimContraint.weight = 0f;
        }

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);
        if (Physics.Raycast(ray, out RaycastHit hit, 999f, mouseColliderLayerMask))
        {
            aimTarget.position = hit.point;
            MouseWolrdPos = hit.point;
        }
    }
}
