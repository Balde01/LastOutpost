using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class GrenadeGun : Gun
{
    [Foldout("Grenade References"), SerializeField] private GrenadeProjectile _grenadeProjectile;
    [Foldout("Grenade References"), SerializeField] private Transform _throwDirectionSource;
    [Foldout("Grenade References"), SerializeField] private Animator _playerAnimator;

    [Foldout("Grenade Animation"), SerializeField] private string _throwTriggerName = "ThrowGrenade";
    [Foldout("Grenade Animation"), SerializeField] private float _releaseDelay = 0.25f;

    private bool _isThrowing;

    protected override bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            //(_grenadeProjectile, nameof(_grenadeProjectile)),
            (_throwDirectionSource, nameof(_throwDirectionSource)),
            (_playerAnimator, nameof(_playerAnimator)),
            (_audioManager, nameof(_audioManager)),
            (_shootClip, nameof(_shootClip)),
            (_emptyClip, nameof(_emptyClip))
        );
    }

    public override void Shoot()
    {
        if (_isThrowing)
        {
            return;
        }

        if (_currentAmmo <= 0)
        {
            _audioManager.PlayWeaponSound(_emptyClip);
            NotifyEmptyMagazine();
            Debug.Log($"[{_gunName}] No grenade left.");
            return;
        }

        _isThrowing = true;
        _currentAmmo--;

        _playerAnimator.SetTrigger(_throwTriggerName);
        //_audioManager.PlayWeaponSound(_shootClip);

        StartCoroutine(ReleaseGrenadeRoutine());
        NotifyShotFired();
        NotifyGunStateChanged();
    }

    private IEnumerator ReleaseGrenadeRoutine()
    {
        yield return new WaitForSeconds(_releaseDelay);

        Vector3 direction = _throwDirectionSource.forward;

        _grenadeProjectile.Throw(direction);

        _isThrowing = false;
    }

    public override void Reload()
    {
        Debug.Log($"[{_gunName}] Grenade does not reload.");
    }

    protected override void PerformReloadFeedback()
    {
        //// No reload for grenades, so no feedback needed.
    }
}