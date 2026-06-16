using UnityEngine;

public class PistolGun : Gun
{
    private void Reset()
    {
        _gunName = "Pistol";
        _magazineSize = 12;
        _currentAmmo = 12;
        _reserveAmmo = 120;

        _fireRate = 0.5f;
        _damage = 25;
        _range = 80f;

        _muzzleFlashLifetime = 0.08f;
        _bulletFlashLifetime = 0.08f;
        _impactVfxLifetime = 0.5f;
    }

    protected override void PerformReloadFeedback()
    {
        Debug.Log($"[{_gunName}] Reloaded. Ammo: {_currentAmmo}/{_reserveAmmo}");
    }
}