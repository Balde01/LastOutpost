using System;
using NaughtyAttributes;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Foldout("Health Settings"), SerializeField] private int _maxHealth = 100;
    [Foldout("Health Settings"), SerializeField] private int _currentHealth = 100;

    private bool _isDead;

    public event Action<int, int> OnHealthChanged;
    public event Action<float> OnHealthRateChanged;
    public event Action<int> OnDamaged;
    public event Action OnDied;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _isDead;

    public float HealthRate
    {
        get
        {
            if (_maxHealth <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01((float)_currentHealth / _maxHealth);
        }
    }

    private void Start()
    {
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);
        NotifyHealthChanged();
    }

    public void TakeDamage(int amount)
    {
        if (_isDead)
        {
            return;
        }

        if (amount <= 0)
        {
            return;
        }

        _currentHealth -= amount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

        OnDamaged?.Invoke(amount);
        NotifyHealthChanged();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (_isDead || amount <= 0)
        {
            return;
        }

        _currentHealth += amount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

        NotifyHealthChanged();
    }

    public void RestoreFullHealth()
    {
        if (_isDead)
        {
            return;
        }

        _currentHealth = _maxHealth;
        NotifyHealthChanged();
    }

    private void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;

        Debug.Log($"[{name}] died.", this);
        OnDied?.Invoke();
    }

    private void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        OnHealthRateChanged?.Invoke(HealthRate);
    }
}