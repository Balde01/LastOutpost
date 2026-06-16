using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

public class FpsCamera : MonoBehaviour
{
    [Foldout("References"), SerializeField] private Transform _playerRoot;
    [Foldout("References"), SerializeField] private CinemachineCamera _cinemachineCamera;
    [Foldout("References"), SerializeField] private CinemachineThirdPersonFollow _thirdPersonFollow;
    [Foldout("References"), SerializeField] private IntroManager _introManager;
    [Foldout("References"), SerializeField] private GameObject _crosshair;

    [Foldout("Look - Horizontal"), SerializeField] private float _mouseSensitivityX = 120f;

    [Foldout("Normal Camera"), SerializeField] private Vector3 _normalShoulderOffset = new(-1.14f, -0.5f, -0.71f);
    [Foldout("Normal Camera"), SerializeField] private float _normalVerticalArmLength = 1f;
    [Foldout("Normal Camera"), SerializeField] private float _normalCameraDistance = 0.9f;
    [Foldout("Normal Camera"), SerializeField] private float _normalFieldOfView = 60f;

    [Foldout("Aim Camera"), SerializeField] private Vector3 _aimShoulderOffset = new(-1.14f, -0.5f, -0.71f);
    [Foldout("Aim Camera"), SerializeField] private float _aimVerticalArmLength = 1f;
    [Foldout("Aim Camera"), SerializeField] private float _aimCameraDistance = 0.75f;
    [Foldout("Aim Camera"), SerializeField] private float _aimFieldOfView = 38f;

    [Foldout("Tween"), SerializeField] private float _cameraTweenDuration = 0.2f;

    private float _yaw;

    private bool _inputEnabled;
    private bool _isAiming;
    private bool _isMenuOpen;

    private LTDescr _cameraTween;

    private void OnEnable()
    {
        if (_introManager != null)
        {
            _introManager.RegisterOnIntroComplete(EnableInput);
        }
    }

    private void OnDisable()
    {
        if (_introManager != null)
        {
            _introManager.UnregisterOnIntroComplete(EnableInput);
        }

        CancelCameraTween();
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _yaw = _playerRoot.eulerAngles.y;

        ApplyCameraInstant(
            _normalShoulderOffset,
            _normalVerticalArmLength,
            _normalCameraDistance,
            _normalFieldOfView
        );

        SetCrosshairVisible(false);
        DisableInput();
    }

    private void Update()
    {
        if (!CanReceiveGameplayInput())
        {
            return;
        }

        HandleAimInput();
        HandleHorizontalLookInput();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_playerRoot, nameof(_playerRoot)),
            (_cinemachineCamera, nameof(_cinemachineCamera)),
            (_thirdPersonFollow, nameof(_thirdPersonFollow)),
            (_introManager, nameof(_introManager)),
            (_crosshair, nameof(_crosshair))
        );
    }

    private void HandleAimInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            EnterAimMode();
        }

        if (Input.GetMouseButtonUp(1))
        {
            ExitAimMode();
        }
    }

    private void EnterAimMode()
    {
        _isAiming = true;

        TweenCamera(
            _aimShoulderOffset,
            _aimVerticalArmLength,
            _aimCameraDistance,
            _aimFieldOfView
        );

        SetCrosshairVisible(true);
    }

    private void ExitAimMode()
    {
        _isAiming = false;

        TweenCamera(
            _normalShoulderOffset,
            _normalVerticalArmLength,
            _normalCameraDistance,
            _normalFieldOfView
        );

        SetCrosshairVisible(false);
    }

    private void HandleHorizontalLookInput()
    {
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivityX * Time.deltaTime;
        RotatePlayerHorizontally(mouseX);
    }

    private void RotatePlayerHorizontally(float mouseX)
    {
        _yaw += mouseX;
        _playerRoot.rotation = Quaternion.Euler(0f, _yaw, 0f);
    }

    private void TweenCamera(
        Vector3 targetShoulderOffset,
        float targetVerticalArmLength,
        float targetCameraDistance,
        float targetFieldOfView
    )
    {
        CancelCameraTween();

        Vector3 startShoulderOffset = _thirdPersonFollow.ShoulderOffset;
        float startVerticalArmLength = _thirdPersonFollow.VerticalArmLength;
        float startCameraDistance = _thirdPersonFollow.CameraDistance;
        float startFieldOfView = _cinemachineCamera.Lens.FieldOfView;

        _cameraTween = LeanTween.value(gameObject, 0f, 1f, _cameraTweenDuration)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnUpdate((float t) =>
            {
                _thirdPersonFollow.ShoulderOffset =
                    Vector3.Lerp(startShoulderOffset, targetShoulderOffset, t);

                _thirdPersonFollow.VerticalArmLength =
                    Mathf.Lerp(startVerticalArmLength, targetVerticalArmLength, t);

                _thirdPersonFollow.CameraDistance =
                    Mathf.Lerp(startCameraDistance, targetCameraDistance, t);

                _cinemachineCamera.Lens.FieldOfView =
                    Mathf.Lerp(startFieldOfView, targetFieldOfView, t);
            })
            .setOnComplete(() => _cameraTween = null);
    }

    private void ApplyCameraInstant(
        Vector3 shoulderOffset,
        float verticalArmLength,
        float cameraDistance,
        float fieldOfView
    )
    {
        _thirdPersonFollow.ShoulderOffset = shoulderOffset;
        _thirdPersonFollow.VerticalArmLength = verticalArmLength;
        _thirdPersonFollow.CameraDistance = cameraDistance;
        _cinemachineCamera.Lens.FieldOfView = fieldOfView;
    }

    private void CancelCameraTween()
    {
        if (_cameraTween == null)
        {
            return;
        }

        LeanTween.cancel(gameObject);
        _cameraTween = null;
    }

    private void SetCrosshairVisible(bool visible)
    {
        if (_crosshair != null)
        {
            _crosshair.SetActive(visible);
        }
    }

    public void EnableInput()
    {
        _inputEnabled = true;
        LockCursor();
    }

    public void DisableInput()
    {
        _inputEnabled = false;
        _isAiming = false;

        CancelCameraTween();

        ApplyCameraInstant(
            _normalShoulderOffset,
            _normalVerticalArmLength,
            _normalCameraDistance,
            _normalFieldOfView
        );

        SetCrosshairVisible(false);
        UnlockCursor();
    }

    public void OpenMenuMode()
    {
        _isMenuOpen = true;
        UnlockCursor();
    }

    public void CloseMenuMode()
    {
        _isMenuOpen = false;

        if (_inputEnabled)
        {
            LockCursor();
        }
    }

    public void SetMenuOpen(bool isOpen)
    {
        if (isOpen)
        {
            OpenMenuMode();
        }
        else
        {
            CloseMenuMode();
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public bool CanReceiveGameplayInput()
    {
        return _inputEnabled && !_isMenuOpen;
    }

    public bool IsAiming()
    {
        return _isAiming;
    }

    public bool IsMenuOpen()
    {
        return _isMenuOpen;
    }
}