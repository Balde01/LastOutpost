using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeProjectile : MonoBehaviour
{
    [Foldout("References"), SerializeField] private Rigidbody _rigidbody;
    [Foldout("References"), SerializeField] private GameObject _grenadeVisual;

    [Foldout("Throw Settings"), SerializeField] private float _throwForce = 12f;
    [Foldout("Throw Settings"), SerializeField] private float _upwardForce = 3f;
    [Foldout("Throw Settings"), SerializeField] private float _explosionDelay = 2f;

    [Foldout("Explosion Settings"), SerializeField] private float _explosionRadius = 4f;
    [Foldout("Explosion Settings"), SerializeField] private int _explosionDamage = 80;
    [Foldout("Explosion Settings"), SerializeField] private LayerMask _damageMask;
    [Foldout("Explosion Settings"), SerializeField] private bool _ignoreTriggers = true;

    [Foldout("VFX"), SerializeField] private VfxObjectPool _explosionVfxPool;
    [Foldout("VFX"), SerializeField] private float _explosionVfxLifetime = 2f;

    [Foldout("Audio"), SerializeField] private AudioManager _audioManager;
    [Foldout("Audio"), SerializeField] private AudioClip _explosionClip;

    private Transform _initialParent;
    private Vector3 _initialLocalPosition;
    private Quaternion _initialLocalRotation;

    private bool _isThrown;
    private Coroutine _explosionRoutine;

    private void Awake()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        _initialParent = transform.parent;
        _initialLocalPosition = transform.localPosition;
        _initialLocalRotation = transform.localRotation;
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        ResetProjectile();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_rigidbody, nameof(_rigidbody)),
            (_grenadeVisual, nameof(_grenadeVisual)),
            (_audioManager, nameof(_audioManager))
        );
    }

    public void Throw(Vector3 direction)
    {
        if (_isThrown)
        {
            return;
        }

        _isThrown = true;

        transform.SetParent(null);

        _grenadeVisual.SetActive(true);

        _rigidbody.isKinematic = false;
        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;

        Vector3 force = direction.normalized * _throwForce + Vector3.up * _upwardForce;
        _rigidbody.AddForce(force, ForceMode.Impulse);

        if (_explosionRoutine != null)
        {
            StopCoroutine(_explosionRoutine);
        }

        _explosionRoutine = StartCoroutine(ExplosionRoutine());
    }

    private IEnumerator ExplosionRoutine()
    {
        yield return new WaitForSeconds(_explosionDelay);

        Explode();

        yield return null;

        ResetProjectile();
    }

    private void Explode()
    {
        Vector3 explosionPosition = transform.position;

        PlayExplosionVfx(explosionPosition);
        PlayExplosionSound();
        ApplyExplosionDamage(explosionPosition);

        _grenadeVisual.SetActive(false);
    }

    private void ApplyExplosionDamage(Vector3 explosionPosition)
    {
        QueryTriggerInteraction triggerInteraction = _ignoreTriggers
            ? QueryTriggerInteraction.Ignore
            : QueryTriggerInteraction.Collide;

        Collider[] hits = Physics.OverlapSphere(
            explosionPosition,
            _explosionRadius,
            _damageMask,
            triggerInteraction
        );

        HashSet<IDamageable> damagedTargets = new();

        for (int i = 0; i < hits.Length; i++)
        {
            IDamageable damageable = hits[i].GetComponentInParent<IDamageable>();

            if (damageable == null)
            {
                continue;
            }

            if (damagedTargets.Contains(damageable))
            {
                continue;
            }

            damagedTargets.Add(damageable);
            damageable.TakeDamage(_explosionDamage);
        }
    }

    private void PlayExplosionVfx(Vector3 position)
    {
        if (_explosionVfxPool == null)
        {
            return;
        }

        _explosionVfxPool.Play(
            position,
            Quaternion.identity,
            _explosionVfxLifetime
        );
    }

    private void PlayExplosionSound()
    {
        if (_audioManager == null || _explosionClip == null)
        {
            return;
        }

        _audioManager.PlayWeaponSound(_explosionClip);
    }

    private void ResetProjectile()
    {
        _isThrown = false;
        _explosionRoutine = null;

        _rigidbody.isKinematic = true;
        _rigidbody.useGravity = false;
        //_rigidbody.linearVelocity = Vector3.zero;
        //_rigidbody.angularVelocity = Vector3.zero;

        transform.SetParent(_initialParent);
        transform.localPosition = _initialLocalPosition;
        transform.localRotation = _initialLocalRotation;

        _grenadeVisual.SetActive(true);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _explosionRadius);
    }
#endif
}