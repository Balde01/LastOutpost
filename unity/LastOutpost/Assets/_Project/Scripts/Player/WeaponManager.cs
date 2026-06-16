using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Foldout("Weapons"), SerializeField] private Gun[] _weapons;
    [Foldout("Weapons"), SerializeField] private int _startingWeaponIndex = 0;

    [Foldout("References"), SerializeField] private Animator _playerAnimator;

    [Foldout("Animator"), SerializeField] private string _weaponSwitchTriggerName = "WeaponSwitch";
    [Foldout("Animator"), SerializeField] private float _weaponSwitchAnimationDuration = 0.5f;

    private int _currentWeaponIndex = -1;
    private Gun _currentWeapon;
    private bool _isSwitchingWeapon;

    public event Action<Gun> OnWeaponChanged;
    public event Action<Gun> OnWeaponUnlocked;
    public event Action<Gun> OnWeaponEquipFailed;

    public Gun CurrentWeapon => _currentWeapon;
    public bool IsSwitchingWeapon => _isSwitchingWeapon;

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        EnsureStartingWeaponOwned();
        EquipWeaponInstant(_startingWeaponIndex);
    }

    private void Update()
    {
        HandleWeaponSwitchInput();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.ValidateArray(this, _weapons, nameof(_weapons))
               && ValidatorReferences.Validate(this,
                   (_playerAnimator, nameof(_playerAnimator))
               );
    }

    private void EnsureStartingWeaponOwned()
    {
        if (_startingWeaponIndex < 0 || _startingWeaponIndex >= _weapons.Length)
        {
            return;
        }

        if (!_weapons[_startingWeaponIndex].IsOwned)
        {
            _weapons[_startingWeaponIndex].Unlock();
        }
    }

    private void HandleWeaponSwitchInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipWeapon(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipWeapon(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            EquipWeapon(2);
        }
    }

    public void EquipWeapon(int index)
    {
        if (!CanEquipWeapon(index))
        {
            return;
        }

        StartCoroutine(EquipWeaponRoutine(index));
    }

    private IEnumerator EquipWeaponRoutine(int index)
    {
        _isSwitchingWeapon = true;

        _playerAnimator.SetTrigger(_weaponSwitchTriggerName);

        yield return new WaitForSeconds(_weaponSwitchAnimationDuration);

        ApplyWeapon(index);

        _isSwitchingWeapon = false;
    }

    private void EquipWeaponInstant(int index)
    {
        if (index < 0 || index >= _weapons.Length)
        {
            Debug.LogError($"[WeaponManager] Invalid starting weapon index: {index}", this);
            return;
        }

        if (!_weapons[index].IsOwned)
        {
            Debug.LogWarning($"[WeaponManager] Cannot equip {_weapons[index].GunName} because it is not owned.", this);
            return;
        }

        ApplyWeapon(index);
    }

    private void ApplyWeapon(int index)
    {
        for (int i = 0; i < _weapons.Length; i++)
        {
            _weapons[i].gameObject.SetActive(i == index);
        }

        _currentWeaponIndex = index;
        _currentWeapon = _weapons[index];

        OnWeaponChanged?.Invoke(_currentWeapon);
    }

    private bool CanEquipWeapon(int index)
    {
        if (_isSwitchingWeapon)
        {
            return false;
        }

        if (index < 0 || index >= _weapons.Length)
        {
            return false;
        }

        Gun weapon = _weapons[index];

        if (!weapon.IsOwned)
        {
            Debug.Log($"[WeaponManager] Weapon locked: {weapon.GunName}", this);
            OnWeaponEquipFailed?.Invoke(weapon);
            return false;
        }

        if (_currentWeaponIndex == index && _currentWeapon != null)
        {
            return false;
        }

        return true;
    }

    public Gun GetWeapon(int index)
    {
        if (index < 0 || index >= _weapons.Length)
        {
            return null;
        }

        return _weapons[index];
    }

    public bool TryUnlockWeapon(Gun weapon)
    {
        if (weapon == null)
        {
            return false;
        }

        if (weapon.IsOwned)
        {
            return false;
        }

        weapon.Unlock();
        OnWeaponUnlocked?.Invoke(weapon);

        Debug.Log($"[WeaponManager] Weapon unlocked: {weapon.GunName}", this);
        return true;
    }

    public bool TryUnlockWeaponByIndex(int index)
    {
        Gun weapon = GetWeapon(index);

        if (weapon == null)
        {
            return false;
        }

        return TryUnlockWeapon(weapon);
    }
}