using UnityEngine;

public class BulletLaucher : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private GameObject firePrefab;
    [SerializeField] private Transform _firingPos;
    [SerializeField] private Transform _firingPos2;
    [SerializeField] private AimingController _aimingController;

    public void LaunchGrenade()
    {
        Vector3 direction = (_aimingController.MouseWolrdPos - _firingPos.position).normalized;
        var bullet = Instantiate(_bulletPrefab, _firingPos.position, Quaternion.LookRotation(direction, Vector3.up));
        Destroy(bullet.gameObject, 10f);

        var fire = Instantiate(firePrefab, _firingPos2.position, _firingPos2.rotation, _firingPos2);
        Destroy(fire, 0.1f);
    }
}
