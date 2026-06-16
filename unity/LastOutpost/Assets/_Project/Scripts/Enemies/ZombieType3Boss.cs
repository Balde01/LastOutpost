using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class ZombieType3Boss : ZombieEnemyBase
{
    [Foldout("Boss References"), SerializeField] private GameObject _lightObject;
    [Foldout("Boss References"), SerializeField] private AudioManager _audioManager;

    [Foldout("Boss Stats"), SerializeField] private float _bossMoveSpeed = 2.2f;
    [Foldout("Boss Stats"), SerializeField] private int _bossAttackDamage = 25;
    [Foldout("Boss Stats"), SerializeField] private float _bossAttackCooldown = 2.5f;

    [Foldout("Darkness Ability"), SerializeField] private bool _canUseDarknessAbility = true;
    [Foldout("Darkness Ability"), SerializeField] private float _timeBeforeFirstDarkness = 6f;
    [Foldout("Darkness Ability"), SerializeField] private float _darknessCooldown = 15f;
    [Foldout("Darkness Ability"), SerializeField] private float _darknessDuration = 5f;

    [Foldout("Animator Parameters"), SerializeField] private string _bossAttackTriggerName = "Attack";
    [Foldout("Animator Parameters"), SerializeField] private SkinnedMeshRenderer _skinnedMeshRenderer;

    private bool _isUsingDarkness;
    private float _lastDarknessTime;
    private Coroutine _darknessRoutine;

    protected override void Start()
    {
        base.Start();

        _moveSpeed = _bossMoveSpeed;
        _attackDamage = _bossAttackDamage;
        _attackCooldown = _bossAttackCooldown;

        if (_agent != null)
        {
            _agent.speed = _bossMoveSpeed;
        }

        _lastDarknessTime = Time.time - _darknessCooldown + _timeBeforeFirstDarkness;
    }

    protected override bool ValidateLocalReferences()
    {
        bool baseValid = base.ValidateLocalReferences();

        bool bossValid = ValidatorReferences.Validate(this,
            (_lightObject, nameof(_lightObject)),
            (_audioManager, nameof(_audioManager)),
            (_skinnedMeshRenderer, nameof(_skinnedMeshRenderer))
        );

        return baseValid && bossValid;
    }

    public void InitializeBoss(GameObject lightObject, AudioManager audioManager)
    {
        _lightObject = lightObject;
        _audioManager = audioManager;
    }

    protected override void HandleBehaviour()
    {
        TryUseDarknessAbility();
        base.HandleBehaviour();
    }

    private void TryUseDarknessAbility()
    {
        if (!_canUseDarknessAbility)
        {
            return;
        }

        if (_isDead || _isReactingToHit || _isUsingDarkness)
        {
            return;
        }

        if (Time.time < _lastDarknessTime + _darknessCooldown)
        {
            return;
        }

        _darknessRoutine = StartCoroutine(DarknessRoutine());
    }

    private IEnumerator DarknessRoutine()
    {
        _isUsingDarkness = true;
        _lastDarknessTime = Time.time;

        if (_skinnedMeshRenderer != null)
        {
            _skinnedMeshRenderer.material.SetFloat("_DissolveAmount", 1f);
        }

        //if (_audioManager != null)
        //{
        //    _audioManager.EnterBossAudioMode();
        //}

        if (_lightObject != null)
        {
            _lightObject.SetActive(false);
        }

        yield return new WaitForSeconds(_darknessDuration);

        if (_lightObject != null)
        {
            _lightObject.SetActive(true);
        }

        //if (_audioManager != null)
        //{
        //    _audioManager.ExitBossAudioMode();
        //}

        if (_skinnedMeshRenderer != null)
        {
            _skinnedMeshRenderer.material.SetFloat("_DissolveAmount", 0f);
        }



        _isUsingDarkness = false;
        _darknessRoutine = null;
    }

    protected override void TryAttack()
    {
        if (_isDead || _isReactingToHit)
        {
            return;
        }

        if (Time.time < _lastAttackTime + _attackCooldown)
        {
            return;
        }

        _lastAttackTime = Time.time;

        if (_animator != null)
        {
            _animator.ResetTrigger(_hitTriggerName);

            if (!string.IsNullOrWhiteSpace(_bossAttackTriggerName))
            {
                _animator.SetTrigger(_bossAttackTriggerName);
            }
            else
            {
                _animator.SetTrigger(_attackTriggerName);
            }
        }

        AttackPlayer();
    }

    protected override void AttackPlayer()
    {
        if (_playerHealth == null || _playerHealth.IsDead)
        {
            return;
        }

        _playerHealth.TakeDamage(_attackDamage);

        Debug.Log($"[ZombieType3Boss] Boss attacked player for {_attackDamage} damage.", this);
    }

    protected override void HandleDeath()
    {
        if (_darknessRoutine != null)
        {
            StopCoroutine(_darknessRoutine);
            _darknessRoutine = null;
        }

        _isUsingDarkness = false;

        if (_lightObject != null)
        {
            _lightObject.SetActive(true);
        }

        if (_audioManager != null)
        {
            _audioManager.ExitBossAudioMode();
        }

        base.HandleDeath();
    }

    protected override void OnDeath()
    {
        Debug.Log("[ZombieType3Boss] Boss defeated.", this);
    }
}