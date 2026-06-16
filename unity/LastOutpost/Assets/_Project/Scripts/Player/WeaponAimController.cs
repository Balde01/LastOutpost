using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

public class WeaponAimController : MonoBehaviour
{
    [Foldout("References"), SerializeField] private WeaponManager _weaponManager;
    [Foldout("References"), SerializeField] private FpsCamera _fpsCamera;
    [Foldout("References"), SerializeField] private Animator _playerAnimator;
    [Foldout("References"), SerializeField] private CinemachineThirdPersonFollow _thirdPersonFollow;

    [Foldout("Pistol Animator"), SerializeField] private string _pistolGunName = "Pistol";
    [Foldout("Pistol Animator"), SerializeField] private string _upDownRatioParameterName = "UpDownRatio";
    [Foldout("Pistol Animator"), SerializeField] private float _neutralUpDownRatio = 0.4f;
    [Foldout("Pistol Animator"), SerializeField] private float _minUpDownRatio = 0f;
    [Foldout("Pistol Animator"), SerializeField] private float _maxUpDownRatio = 1f;
    [Foldout("Pistol Animator"), SerializeField] private float _upDownSmoothSpeed = 8f;

    [Foldout("Laser Aim Rotation"), SerializeField] private float _neutralLocalZRotation = 0f;
    [Foldout("Laser Aim Rotation"), SerializeField] private float _minLocalZRotation = -12f;
    [Foldout("Laser Aim Rotation"), SerializeField] private float _maxLocalZRotation = 12f;
    [Foldout("Laser Aim Rotation"), SerializeField] private float _laserRotationSmoothSpeed = 8f;

    [Foldout("Aim Camera Y"), SerializeField] private bool _moveCameraYWhenAiming = true;
    [Foldout("Aim Camera Y"), SerializeField] private float _cameraYScrollSensitivity = 0.03f;
    [Foldout("Aim Camera Y"), SerializeField] private float _minAimCameraY = -0.8f;
    [Foldout("Aim Camera Y"), SerializeField] private float _maxAimCameraY = -0.2f;
    [Foldout("Aim Camera Y"), SerializeField] private float _cameraYSmoothSpeed = 8f;

    [Foldout("Input"), SerializeField] private float _scrollSensitivity = 0.08f;
    [Foldout("Input"), SerializeField] private float _laserRotationSensitivity = 60f;
    [Foldout("Input"), SerializeField] private float _scrollDeadZone = 0.01f;

    [Foldout("Laser Visibility"), SerializeField] private bool _hideLaserWhenAiming = true;

    private float _currentUpDownRatio;
    private float _targetUpDownRatio;

    private float _currentLocalZRotation;
    private float _targetLocalZRotation;

    private float _currentAimCameraY;
    private float _targetAimCameraY;

    private Gun _cachedGun;
    private Laser _currentLaser;
    private Transform _currentLaserAimPivot;

    private bool _lastAimingState;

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

        ShowCurrentLaser();
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _currentUpDownRatio = _neutralUpDownRatio;
        _targetUpDownRatio = _neutralUpDownRatio;

        _currentLocalZRotation = _neutralLocalZRotation;
        _targetLocalZRotation = _neutralLocalZRotation;

        _currentAimCameraY = _thirdPersonFollow.ShoulderOffset.y;
        _targetAimCameraY = _currentAimCameraY;

        ApplyPistolAnimatorRatio();

        CacheCurrentWeaponReferences();
        ApplyLaserPivotRotation();

        _lastAimingState = !_fpsCamera.IsAiming();
        UpdateLaserVisibility(force: true);
    }

    private void Update()
    {
        if (_fpsCamera == null)
        {
            return;
        }

        UpdateLaserVisibility();
        HandleAimingStateChange();

        if (!_fpsCamera.CanReceiveGameplayInput())
        {
            return;
        }

        HandleScrollInput();
        UpdateWeaponAimSmoothly();
    }

    private void LateUpdate()
    {
        if (_fpsCamera == null)
        {
            return;
        }

        UpdateAimCameraYSmoothly();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_weaponManager, nameof(_weaponManager)),
            (_fpsCamera, nameof(_fpsCamera)),
            (_playerAnimator, nameof(_playerAnimator)),
            (_thirdPersonFollow, nameof(_thirdPersonFollow))
        );
    }

    private void HandleWeaponChanged(Gun newGun)
    {
        _cachedGun = newGun;

        CacheCurrentWeaponReferences();

        _currentLocalZRotation = _neutralLocalZRotation;
        _targetLocalZRotation = _neutralLocalZRotation;
        ApplyLaserPivotRotation();

        _lastAimingState = !_fpsCamera.IsAiming();
        UpdateLaserVisibility(force: true);
    }

    private void CacheCurrentWeaponReferences()
    {
        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            _cachedGun = null;
            _currentLaser = null;
            _currentLaserAimPivot = null;
            return;
        }

        _cachedGun = currentGun;
        _currentLaser = currentGun.GetComponentInChildren<Laser>(true);
        _currentLaserAimPivot = currentGun.LaserAimPivot;
    }

    private void HandleAimingStateChange()
    {
        bool isAiming = _fpsCamera.IsAiming();

        if (isAiming == _lastAimingState)
        {
            return;
        }

        _lastAimingState = isAiming;

        _currentAimCameraY = _thirdPersonFollow.ShoulderOffset.y;
        _targetAimCameraY = _currentAimCameraY;
    }

    private void HandleScrollInput()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) <= _scrollDeadZone)
        {
            return;
        }

        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            return;
        }

        if (IsPistol(currentGun))
        {
            UpdatePistolTarget(scroll);
        }
        else
        {
            UpdateLaserTarget(scroll);
        }

        UpdateAimCameraYTarget(scroll);
    }

    private bool IsPistol(Gun gun)
    {
        return gun.GunName.Equals(
            _pistolGunName,
            System.StringComparison.OrdinalIgnoreCase
        );
    }

    private void UpdatePistolTarget(float scroll)
    {
        _targetUpDownRatio += scroll * _scrollSensitivity;

        _targetUpDownRatio = Mathf.Clamp(
            _targetUpDownRatio,
            _minUpDownRatio,
            _maxUpDownRatio
        );
    }

    private void UpdateLaserTarget(float scroll)
    {
        _targetLocalZRotation += scroll * _scrollSensitivity * _laserRotationSensitivity;

        _targetLocalZRotation = Mathf.Clamp(
            _targetLocalZRotation,
            _minLocalZRotation,
            _maxLocalZRotation
        );
    }

    private void UpdateAimCameraYTarget(float scroll)
    {
        if (!_moveCameraYWhenAiming)
        {
            return;
        }

        if (!_fpsCamera.IsAiming())
        {
            return;
        }

        _targetAimCameraY += scroll * _cameraYScrollSensitivity;

        _targetAimCameraY = Mathf.Clamp(
            _targetAimCameraY,
            _minAimCameraY,
            _maxAimCameraY
        );
    }

    private void UpdateWeaponAimSmoothly()
    {
        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            return;
        }

        if (IsPistol(currentGun))
        {
            _currentUpDownRatio = Mathf.Lerp(
                _currentUpDownRatio,
                _targetUpDownRatio,
                _upDownSmoothSpeed * Time.deltaTime
            );

            ApplyPistolAnimatorRatio();
        }
        else
        {
            _currentLocalZRotation = Mathf.Lerp(
                _currentLocalZRotation,
                _targetLocalZRotation,
                _laserRotationSmoothSpeed * Time.deltaTime
            );

            ApplyLaserPivotRotation();
        }
    }

    private void UpdateAimCameraYSmoothly()
    {
        if (!_moveCameraYWhenAiming || _thirdPersonFollow == null)
        {
            return;
        }

        if (!_fpsCamera.IsAiming())
        {
            return;
        }

        _currentAimCameraY = Mathf.Lerp(
            _currentAimCameraY,
            _targetAimCameraY,
            _cameraYSmoothSpeed * Time.deltaTime
        );

        ApplyAimCameraY();
    }

    private void ApplyPistolAnimatorRatio()
    {
        _playerAnimator.SetFloat(
            _upDownRatioParameterName,
            _currentUpDownRatio
        );
    }

    private void ApplyLaserPivotRotation()
    {
        if (_currentLaserAimPivot == null)
        {
            return;
        }

        _currentLaserAimPivot.localRotation = Quaternion.Euler(
            0f,
            0f,
            _currentLocalZRotation
        );
    }

    private void ApplyAimCameraY()
    {
        Vector3 shoulderOffset = _thirdPersonFollow.ShoulderOffset;
        shoulderOffset.y = _currentAimCameraY;
        _thirdPersonFollow.ShoulderOffset = shoulderOffset;
    }

    private void UpdateLaserVisibility(bool force = false)
    {
        if (!_hideLaserWhenAiming)
        {
            return;
        }

        Gun currentGun = _weaponManager.CurrentWeapon;

        if (currentGun == null)
        {
            return;
        }

        if (_cachedGun != currentGun || _currentLaser == null)
        {
            CacheCurrentWeaponReferences();
        }

        if (_currentLaser == null)
        {
            return;
        }

        bool isAiming = _fpsCamera.IsAiming();

        if (!force && isAiming == _lastAimingState)
        {
            return;
        }

        _currentLaser.gameObject.SetActive(!isAiming);
    }

    private void ShowCurrentLaser()
    {
        if (_currentLaser != null)
        {
            _currentLaser.gameObject.SetActive(true);
        }
    }

    public void ResetAim()
    {
        _currentUpDownRatio = _neutralUpDownRatio;
        _targetUpDownRatio = _neutralUpDownRatio;

        _currentLocalZRotation = _neutralLocalZRotation;
        _targetLocalZRotation = _neutralLocalZRotation;

        _currentAimCameraY = _thirdPersonFollow.ShoulderOffset.y;
        _targetAimCameraY = _currentAimCameraY;

        ApplyPistolAnimatorRatio();
        ApplyLaserPivotRotation();
    }
}