using UnityEngine;
public class Bullet : MonoBehaviour 
{ 
    [SerializeField] private GameObject _explosionPrefab; 
    [SerializeField] private float _bulletSpeed;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>(); 
        _rigidbody.linearVelocity = transform.forward * _bulletSpeed; 
    }

    private void OnCollisionEnter(Collision collision)
    { 
        Instantiate(_explosionPrefab, transform.position, transform.rotation); 
        Destroy(gameObject); 
    } 
}