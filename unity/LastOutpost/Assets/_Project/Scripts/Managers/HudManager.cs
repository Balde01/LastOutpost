using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    [Foldout("References"), SerializeField] private WeaponManager _weaponManager;

    [Foldout("Ammo UI"), SerializeField] private TextMeshProUGUI _currentAmmoText;
    [Foldout("Ammo UI"), SerializeField] private TextMeshProUGUI _reserveAmmoText;

    [Foldout("Weapon UI"), SerializeField] private TextMeshProUGUI _weaponNameText;
    [Foldout("Weapon UI"), SerializeField] private Image _weaponIconImage;

    private Gun _currentGun;

    private void OnEnable()
    {
        if (_weaponManager != null)
        {
            _weaponManager.OnWeaponChanged += HandleWeaponChanged;
        }
    }

    private void OnDisable()
    {
        if (_weaponManager != null)
        {
            _weaponManager.OnWeaponChanged -= HandleWeaponChanged;
        }

        UnsubscribeFromCurrentGun();
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        HandleWeaponChanged(_weaponManager.CurrentWeapon);
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_weaponManager, nameof(_weaponManager)),
            (_currentAmmoText, nameof(_currentAmmoText)),
            (_reserveAmmoText, nameof(_reserveAmmoText)),
            (_weaponNameText, nameof(_weaponNameText)),
            (_weaponIconImage, nameof(_weaponIconImage))
        );
    }

    private void HandleWeaponChanged(Gun newGun)
    {
        if (_currentGun == newGun)
        {
            RefreshWeaponHud();
            return;
        }

        UnsubscribeFromCurrentGun();

        _currentGun = newGun;

        SubscribeToCurrentGun();
        RefreshWeaponHud();
    }

    private void SubscribeToCurrentGun()
    {
        if (_currentGun == null)
        {
            return;
        }

        _currentGun.OnGunStateChanged += HandleGunStateChanged;
    }

    private void UnsubscribeFromCurrentGun()
    {
        if (_currentGun == null)
        {
            return;
        }

        _currentGun.OnGunStateChanged -= HandleGunStateChanged;
    }

    private void HandleGunStateChanged(Gun gun)
    {
        RefreshWeaponHud();
    }

    private void RefreshWeaponHud()
    {
        if (_currentGun == null)
        {
            return;
        }

        _currentAmmoText.text = _currentGun.CurrentAmmo.ToString();
        _reserveAmmoText.text = $"/{_currentGun.ReserveAmmo}";
        _weaponNameText.text = _currentGun.GunName.ToUpper();

        if (_currentGun.GunIcon != null)
        {
            _weaponIconImage.sprite = _currentGun.GunIcon;
            _weaponIconImage.enabled = true;
        }
        else
        {
            _weaponIconImage.enabled = false;
        }
    }
}