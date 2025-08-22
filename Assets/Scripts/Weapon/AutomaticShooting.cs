using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class AutomaticShooting : Shooting
{
    [SerializeField] private InputActionReference _shootAction;
    [SerializeField] private float _cooldown = 0.2f;
    [SerializeField] private float _firstShotDelay = 0.1f;
    [SerializeField] private NumberOfBullets _numberOfBullets;

    private float _lastShotTime;
    private bool _firstShot = true;

    public UnityEvent OnShoot;

    private void Update()
    {
        if (_numberOfBullets.numberOfBullets <= 0)
        {
            return; 
        }

        if (_shootAction.action.IsPressed() && FinishCooldown())
        {
            if (_firstShot)
            {
                StartCoroutine(FirstShotDelay());
            }
            else
            {
                Shoot();
                _lastShotTime = Time.time;
            }
        }
    }

    private bool FinishCooldown() => Time.time - _lastShotTime >= _cooldown;

    private void Shoot()
    {
        OnShoot.Invoke();
    }

    private System.Collections.IEnumerator FirstShotDelay()
    {
        _firstShot = false;
        yield return new WaitForSeconds(_firstShotDelay);

        if (_shootAction.action.IsPressed())
        {
            Shoot();
            _lastShotTime = Time.time;
        }
    }
}
