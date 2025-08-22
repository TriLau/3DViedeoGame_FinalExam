using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealthPoint;
    [SerializeField] private HealthBar _healthBar;

    public UnityEvent OnDead;
    public int MaxHealthPoint => _maxHealthPoint;
    public int HealthPoint => _healthPoint;

    private int _healthPoint;

    private void Start() => _healthPoint = _maxHealthPoint;

    public bool IsDead => _healthPoint <= 0;

    public void TakeDamage(int damage)
    {
        if (IsDead) { return; }

        _healthPoint -= damage;

        _healthBar?.UpdateHealbar(_maxHealthPoint, _healthPoint);

        if (_healthPoint <= 0)
        {
            Die();
        }
    }

    public void Heal(int healAmount)
    {
        if (IsDead) { return; }

        _healthPoint += healAmount;

        if (_healthPoint > _maxHealthPoint)
        {
            _healthPoint = _maxHealthPoint;
        }

        _healthBar?.UpdateHealbar(_maxHealthPoint, _healthPoint);
    }

    private void Die() => OnDead.Invoke();
}