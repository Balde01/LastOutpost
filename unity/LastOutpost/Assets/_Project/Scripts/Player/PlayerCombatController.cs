using NaughtyAttributes;
using UnityEngine;

public class PlayerCombatController : MonoBehaviour
{
    [Foldout("References"), SerializeField] private WeaponManager _weaponManager;
    [Foldout("References"), SerializeField] private Animator _animator;
    [Foldout("References"), SerializeField] private IntroManager _introManager;
    [Foldout("References"), SerializeField] private FpsCamera _fpsCamera;

    [Foldout("Animator Parameters"), SerializeField] private string _shootTriggerName = "Shoot";
    [Foldout("Animator Parameters"), SerializeField] private string _reloadTriggerName = "Reload";

    private bool _combatEnabled;

    private void OnEnable()
    {
        if (_introManager != null)
        {
            _introManager.RegisterOnIntroComplete(EnableCombat);
        }
    }

    private void OnDisable()
    {
        if (_introManager != null)
        {
            _introManager.UnregisterOnIntroComplete(EnableCombat);
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        DisableCombat();
    }

    private void Update()
    {
        if (!_combatEnabled)
        {
            return;
        }

        if (_fpsCamera != null && _fpsCamera.IsMenuOpen())
        {
            return;
        }

        if(GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
        {
            return;
        }

        HandleCombatInput();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_weaponManager, nameof(_weaponManager)),
            (_animator, nameof(_animator)),
            (_introManager, nameof(_introManager)),
            (_fpsCamera, nameof(_fpsCamera))
        );
    }

    private void HandleCombatInput()
    {
        if (Input.GetMouseButtonDown(0) && !(_weaponManager.CurrentWeapon is RifleGun))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }

        if (_weaponManager.CurrentWeapon is RifleGun)
        {
            if (Input.GetMouseButton(0))
            {
                Shoot();
            }
        }
    }

    private void Shoot()
    {
        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            return;
        }

        currentGun.Shoot();
        _animator.SetTrigger(_shootTriggerName);
    }

    private void Reload()
    {
        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            return;
        }

        currentGun.Reload();
        _animator.SetTrigger(_reloadTriggerName);
    }

    public void EnableCombat()
    {
        _combatEnabled = true;
    }

    public void DisableCombat()
    {
        _combatEnabled = false;
    }
}