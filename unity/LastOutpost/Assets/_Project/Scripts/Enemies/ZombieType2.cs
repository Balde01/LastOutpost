using NaughtyAttributes;
using UnityEngine;

public class ZombieType2 : ZombieEnemyBase
{
    [Foldout("Animator Parameters"), SerializeField] private string _isVictimParameterName = "isVictim";
    [Foldout("Deviant Behaviour"), SerializeField] private float _rageDistance = 6f;
    [Foldout("Deviant Behaviour"), SerializeField] private float _normalSpeed = 3.5f;
    [Foldout("Deviant Behaviour"), SerializeField] private float _rageSpeed = 5.5f;
    [Foldout("Deviant Behaviour"), SerializeField] private int _rageDamageBonus = 5;

    private bool _isInRageMode;

    protected override void Awake()
    {
        base.Awake();
        if (_animator != null && !string.IsNullOrEmpty(_isVictimParameterName))
        {
            _animator.SetBool(_isVictimParameterName, false);
        }
    }

    protected override void Start()
    {
        base.Start();

        _moveSpeed = _normalSpeed;
        _attackCooldown = 1.2f;

        if (_agent != null)
        {
            _agent.speed = _normalSpeed;
        }
    }

    protected override void HandleBehaviour()
    {
        UpdateRageMode();
        base.HandleBehaviour();
    }

    private void UpdateRageMode()
    {
        if (_playerTarget == null || _agent == null)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, _playerTarget.position);
        bool shouldRage = distanceToPlayer <= _rageDistance;

        if (_isInRageMode == shouldRage)
        {
            return;
        }

        _isInRageMode = shouldRage;
        _agent.speed = _isInRageMode ? _rageSpeed : _normalSpeed;
    }

    protected override void AttackPlayer()
    {
        if (_playerHealth == null || _playerHealth.IsDead)
        {
            return;
        }

        int damage = _isInRageMode
            ? _attackDamage + _rageDamageBonus
            : _attackDamage;

        _playerHealth.TakeDamage(damage);

        Debug.Log($"[ZombieType2] Deviant attack for {damage} damage.", this);
    }
}