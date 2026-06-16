using UnityEngine;

public class RifleGun : Gun
{
    [SerializeField] private Animator _playerAnimator;
    [SerializeField] private string _riffleBool = "Rifle";

    protected override void  Start()
    {
        base.Start();
       if (!ValidatorReferences.Validate(this, (_playerAnimator, nameof(_playerAnimator))))
        {
           enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_playerAnimator != null)
        {
            _playerAnimator.SetBool(_riffleBool, true);
        }
    }

    private void OnDisable()
    {
        if (_playerAnimator != null)
        {
            _playerAnimator.SetBool(_riffleBool, false);
        }
    }


    private void Reset()
    {
        _gunName = "Rifle";
        _magazineSize = 30;
        _currentAmmo = 30;
        _reserveAmmo = 120;

        _fireRate = 0.12f;
        _damage = 15;
        _range = 120f;

        _muzzleFlashLifetime = 0.06f;
        _bulletFlashLifetime = 0.04f;
        _impactVfxLifetime = 0.5f;
    }

    protected override void PerformReloadFeedback()
    {
        Debug.Log($"[{_gunName}] Reloaded. Ammo: {_currentAmmo}/{_reserveAmmo}");
    }

}