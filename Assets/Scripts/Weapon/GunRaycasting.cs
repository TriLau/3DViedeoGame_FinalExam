using Ilumisoft.HealthSystem;
using UnityEngine;

public class GunRaycasting : MonoBehaviour
{
    [SerializeField] private Camera _aimingCamera;
    [SerializeField] private int _damage = 10;
    [SerializeField] private LayerMask mouseColliderLayerMask;

    public void PerformRaycast()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = _aimingCamera.ScreenPointToRay(screenCenter); 

        if (Physics.Raycast(ray, out RaycastHit hit, 999f, mouseColliderLayerMask))
        {
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red, 1f);

            if (hit.collider.TryGetComponent<Health>(out var health))
            {
                health.TakeDamage(_damage);
            }
        }
    }
}
