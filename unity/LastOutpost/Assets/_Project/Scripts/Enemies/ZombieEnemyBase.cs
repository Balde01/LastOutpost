using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public abstract class ZombieEnemyBase : MonoBehaviour
{

    [Foldout("Enemy Info"), SerializeField] protected int _enemyValue = 10;

    [Foldout("Runtime References"), SerializeField, ReadOnly] protected Transform _playerTarget;
    [Foldout("Runtime References"), SerializeField, ReadOnly] protected Health _playerHealth;

    [Foldout("References"), SerializeField] protected Animator _animator;

    [Foldout("Movement"), SerializeField] protected float _moveSpeed = 0.15f;
    [Foldout("Movement"), SerializeField] protected float _stoppingDistance = 1.6f;
    [Foldout("Movement"), SerializeField] protected float _rotationSpeed = 8f;

    [Foldout("Combat"), SerializeField] protected int _attackDamage = 1;
    [Foldout("Combat"), SerializeField] protected float _attackCooldown = 1.5f;
    [Foldout("Combat"), SerializeField] protected float _attackRange = 1.8f;

    [Foldout("Hit Reaction"), SerializeField] protected bool _canReactToHit = true;
    [Foldout("Hit Reaction"), SerializeField] protected float _hitStunDuration = 0.15f;

    [Foldout("Animator Parameters"), SerializeField] protected string _speedParameterName = "Speed";
    [Foldout("Animator Parameters"), SerializeField] protected string _attackTriggerName = "Attack";
    [Foldout("Animator Parameters"), SerializeField] protected string _hitTriggerName = "Hit";
    [Foldout("Animator Parameters"), SerializeField] protected string _deathTriggerName = "Death";

    protected NavMeshAgent _agent;
    protected Health _health;



    protected bool _isDead;
    protected bool _isInitialized;
    protected bool _isReactingToHit;

    private Coroutine _hitReactionRoutine;
    protected float _lastAttackTime;

    protected virtual void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<Health>();
    }

    protected virtual void OnEnable()
    {
        if (_health != null)
        {
            _health.OnDied += HandleDeath;
            _health.OnDamaged += HandleDamaged;
        }
    }

    protected virtual void OnDisable()
    {
        if (_health != null)
        {
            _health.OnDied -= HandleDeath;
            _health.OnDamaged -= HandleDamaged;
        }
    }

    protected virtual void Start()
    {
        if (!ValidateLocalReferences())
        {
            enabled = false;
            return;
        }

        ConfigureAgent();
    }

    protected virtual void Update()
    {
        if (_isDead)
        {
            return;
        }

        if (!_isInitialized)
        {
            return;
        }

        if (_isReactingToHit)
        {
            UpdateAnimatorSpeed();
            return;
        }

        if (_playerTarget == null || _playerHealth == null || _playerHealth.IsDead)
        {
            StopMoving();
            UpdateAnimatorSpeed();
            return;
        }

        HandleBehaviour();
        UpdateAnimatorSpeed();
    }

    protected virtual bool ValidateLocalReferences()
    {
        return ValidatorReferences.Validate(this,
            (_animator, nameof(_animator)),
            (_agent, nameof(_agent)),
            (_health, nameof(_health))
        );
    }

    public virtual void Initialize(Transform playerTarget, Health playerHealth)
    {
        _playerTarget = playerTarget;
        _playerHealth = playerHealth;
        _isInitialized = true;
    }

    protected virtual void ConfigureAgent()
    {
        _agent.speed = _moveSpeed;
        _agent.stoppingDistance = _stoppingDistance;
    }

    protected virtual void HandleBehaviour()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTarget.position);

        if (distanceToPlayer <= _attackRange)
        {
            StopMoving();
            RotateTowardPlayer();
            TryAttack();
        }
        else
        {
            MoveTowardPlayer();
        }
    }

    protected virtual void MoveTowardPlayer()
    {
        if (!_agent.enabled || !_agent.isOnNavMesh)
        {
            return;
        }

        _agent.isStopped = false;
        _agent.SetDestination(_playerTarget.position);
    }

    protected virtual void StopMoving()
    {
        if (!_agent.enabled || !_agent.isOnNavMesh)
        {
            return;
        }

        _agent.isStopped = true;
        _agent.ResetPath();
    }

    protected virtual void RotateTowardPlayer()
    {
        Vector3 direction = _playerTarget.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.01f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            _rotationSpeed * Time.deltaTime
        );
    }

    protected virtual void TryAttack()
    {
        if (Time.time < _lastAttackTime + _attackCooldown)
        {
            return;
        }

        _lastAttackTime = Time.time;

        if (_animator != null)
        {
            _animator.SetTrigger(_attackTriggerName);
        }

        AttackPlayer();
    }

    protected virtual void AttackPlayer()
    {
        if (_playerHealth == null || _playerHealth.IsDead)
        {
            return;
        }

        _playerHealth.TakeDamage(_attackDamage);
        Debug.Log($"[{name}] attacked player for {_attackDamage} damage.", this);
    }

    protected virtual void HandleDamaged(int damageAmount)
    {
        if (_isDead || !_canReactToHit)
        {
            return;
        }

        if (_animator != null)
        {
            _animator.ResetTrigger(_attackTriggerName);
            _animator.ResetTrigger(_deathTriggerName);
            _animator.ResetTrigger(_hitTriggerName);

            _animator.SetTrigger(_hitTriggerName);
        }

        if (_hitReactionRoutine != null)
        {
            StopCoroutine(_hitReactionRoutine);
        }

        _hitReactionRoutine = StartCoroutine(HitReactionRoutine());
    }

    private IEnumerator HitReactionRoutine()
    {
        _isReactingToHit = true;

        if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.ResetPath();
        }

        yield return new WaitForSeconds(_hitStunDuration);

        _isReactingToHit = false;
        _hitReactionRoutine = null;
    }

    protected virtual void UpdateAnimatorSpeed()
    {
        if (_isDead)
        {
            return;
        }

        if (_animator == null || _agent == null || !_agent.enabled)
        {
            return;
        }

        float speed = _agent.velocity.magnitude;
        _animator.SetFloat(_speedParameterName, speed);
    }

    protected virtual void HandleDeath()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        _isReactingToHit = false;

        if (_hitReactionRoutine != null)
        {
            StopCoroutine(_hitReactionRoutine);
            _hitReactionRoutine = null;
        }

        if (_agent != null && _agent.enabled)
        {
            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }

            _agent.enabled = false;
        }

        if (_animator != null)
        {
            _animator.applyRootMotion = true;

            _animator.ResetTrigger(_attackTriggerName);
            _animator.ResetTrigger(_hitTriggerName);
            _animator.ResetTrigger(_deathTriggerName);

            _animator.SetFloat(_speedParameterName, 0f);
            _animator.SetBool(_deathTriggerName,true);
        }

        OnDeath();
    }

    protected virtual void OnDeath()
    {
        ResourceManager.Instance.AddResources(_enemyValue);
    }
}