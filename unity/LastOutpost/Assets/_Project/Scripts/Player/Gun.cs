using System;
using NaughtyAttributes;
using UnityEngine;

public abstract class Gun : MonoBehaviour
{
    [Foldout("Gun Settings"), SerializeField] protected string _gunName = "Gun";
    [Foldout("Gun Settings"), SerializeField] protected Sprite _gunIcon;

    [Foldout("Ammo"), SerializeField] protected int _magazineSize = 12;
    [Foldout("Ammo"), SerializeField] protected int _currentAmmo = 12;
    [Foldout("Ammo"), SerializeField] protected int _reserveAmmo = 120;

    [Foldout("Combat"), SerializeField] protected float _fireRate = 0.5f;
    [Foldout("Combat"), SerializeField] protected int _damage = 25;
    [Foldout("Combat"), SerializeField] protected float _range = 100f;

    [Foldout("Shop"), SerializeField] protected bool _isOwned;
    [Foldout("Shop"), SerializeField] protected int _price = 1000;

    [Foldout("Specs"), SerializeField] protected string _ammoSpec = "12 / 120";
    [Foldout("Specs"), SerializeField] protected string _rateOfFireSpec = "MEDIUM";
    [Foldout("Specs"), SerializeField] protected string _rangeSpec = "MEDIUM";
    [Foldout("Specs"), SerializeField] protected string _fireModesSpec = "...";

    [Foldout("Raycast References"), SerializeField] protected FpsCamera _fpsCamera;
    [Foldout("Raycast References"), SerializeField] protected Camera _raycastCamera;
    [Foldout("Raycast References"), SerializeField] protected Canvas _crosshairCanvas;
    [Foldout("Raycast References"), SerializeField] protected RectTransform _crosshairRectTransform;
    [Foldout("Raycast References"), SerializeField] protected Transform _muzzlePoint;

    [Foldout("Aim"), SerializeField] protected Transform _laserAimPivot;

    [Foldout("Raycast Settings"), SerializeField] protected LayerMask _hitMask;
    [Foldout("Raycast Settings"), SerializeField] protected bool _ignoreTriggers = true;

    [Foldout("VFX Pools"), SerializeField] protected VfxObjectPool _muzzleFlashPool;
    [Foldout("VFX Pools"), SerializeField] protected VfxObjectPool _bulletFlashPool;
    [Foldout("VFX Pools"), SerializeField] protected VfxObjectPool _impactVfxPool;

    [Foldout("VFX Timing"), SerializeField] protected float _muzzleFlashLifetime = 0.08f;
    [Foldout("VFX Timing"), SerializeField] protected float _bulletFlashLifetime = 0.08f;
    [Foldout("VFX Timing"), SerializeField] protected float _impactVfxLifetime = 0.5f;

    [Foldout("Audio"), SerializeField] protected AudioManager _audioManager;
    [Foldout("Audio"), SerializeField] protected AudioClip _shootClip;
    [Foldout("Audio"), SerializeField] protected AudioClip _reloadClip;
    [Foldout("Audio"), SerializeField] protected AudioClip _emptyClip;

    private float _lastShootTime;

    public event Action<Gun> OnGunStateChanged;
    public event Action OnShotFired;
    public event Action OnReloaded;
    public event Action OnEmptyMagazine;

    public string GunName => _gunName;
    public Sprite GunIcon => _gunIcon;
    public int CurrentAmmo => _currentAmmo;
    public int MagazineSize => _magazineSize;
    public int ReserveAmmo => _reserveAmmo;
    public Transform LaserAimPivot => _laserAimPivot;
    public bool IsOwned => _isOwned;
    public int Price => _price;
    public string AmmoSpec => _ammoSpec;
    public string RateOfFireSpec => _rateOfFireSpec;
    public string RangeSpec => _rangeSpec;
    public string FireModesSpec => _fireModesSpec;
    protected virtual void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _currentAmmo = Mathf.Clamp(_currentAmmo, 0, _magazineSize);
        NotifyGunStateChanged();
    }

    protected virtual bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_fpsCamera, nameof(_fpsCamera)),
            (_raycastCamera, nameof(_raycastCamera)),
            (_crosshairCanvas, nameof(_crosshairCanvas)),
            (_crosshairRectTransform, nameof(_crosshairRectTransform)),
            (_muzzlePoint, nameof(_muzzlePoint)),
            (_audioManager, nameof(_audioManager)),
            (_shootClip, nameof(_shootClip)),
            (_reloadClip, nameof(_reloadClip)),
            (_emptyClip, nameof(_emptyClip)),
            (_muzzleFlashPool, nameof(_muzzleFlashPool)),
            (_bulletFlashPool, nameof(_bulletFlashPool)),
            (_impactVfxPool, nameof(_impactVfxPool)),
            (_laserAimPivot, nameof(_laserAimPivot))
        );
    }

    public void Unlock()
    {
        _isOwned = true;
        NotifyGunStateChanged();
    }

    public virtual void Shoot()
    {
        if (!CanShoot())
        {
            return;
        }

        if (_currentAmmo <= 0)
        {
            _audioManager.PlayWeaponSound(_emptyClip);
            OnEmptyMagazine?.Invoke();
            Debug.Log($"[{_gunName}] Empty magazine.");
            return;
        }

        _lastShootTime = Time.time;
        _currentAmmo--;

        if (_fpsCamera.IsAiming())
        {
            ShootRaycastFromCrosshair();
        }
        else
        {
            ShootRaycastFromMuzzle();
        }

        PlayMuzzleVfx();
        _audioManager.PlayWeaponSound(_shootClip);

        OnShotFired?.Invoke();
        NotifyGunStateChanged();
    }

    public virtual void Reload()
    {
        if (_currentAmmo >= _magazineSize)
        {
            return;
        }

        if (_reserveAmmo <= 0)
        {
            Debug.Log($"[{_gunName}] No reserve ammo.");
            _audioManager.PlayWeaponSound(_emptyClip);
            return;
        }

        int missingAmmo = _magazineSize - _currentAmmo;
        int ammoToLoad = Mathf.Min(missingAmmo, _reserveAmmo);

        _currentAmmo += ammoToLoad;
        _reserveAmmo -= ammoToLoad;

        PerformReloadFeedback();
        _audioManager.PlayWeaponSound(_reloadClip);

        OnReloaded?.Invoke();
        NotifyGunStateChanged();
    }

    private bool CanShoot()
    {
        return Time.time >= _lastShootTime + _fireRate;
    }

    private QueryTriggerInteraction GetTriggerInteraction()
    {
        return _ignoreTriggers
            ? QueryTriggerInteraction.Ignore
            : QueryTriggerInteraction.Collide;
    }

    private void ShootRaycastFromMuzzle()
    {
        Vector3 origin = _muzzlePoint.position;
        Vector3 direction = _muzzlePoint.forward;

        bool hasHit = Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            _range,
            _hitMask,
            GetTriggerInteraction()
        );

        Vector3 endPoint = hasHit
            ? hit.point
            : origin + direction * _range;

        Debug.DrawLine(origin, endPoint, hasHit ? Color.green : Color.red, 1f);

        PlayBulletFlashVfx(endPoint);

        if (!hasHit)
        {
            return;
        }

        PlayImpactVfx(hit);
        ApplyDamage(hit);
    }

    private void ShootRaycastFromCrosshair()
    {
        Vector2 crosshairScreenCenter = GetCrosshairScreenCenter();
        Ray ray = _raycastCamera.ScreenPointToRay(crosshairScreenCenter);

        bool hasHit = Physics.Raycast(
            ray,
            out RaycastHit hit,
            _range,
            _hitMask,
            GetTriggerInteraction()
        );

        Vector3 endPoint = hasHit
            ? hit.point
            : ray.origin + ray.direction * _range;

        Debug.DrawLine(ray.origin, endPoint, hasHit ? Color.cyan : Color.yellow, 1f);

        PlayBulletFlashVfx(endPoint);

        if (!hasHit)
        {
            return;
        }

        PlayImpactVfx(hit);
        ApplyDamage(hit);
    }

    private Vector2 GetCrosshairScreenCenter()
    {
        Vector3[] corners = new Vector3[4];
        _crosshairRectTransform.GetWorldCorners(corners);

        Vector3 worldCenter = (corners[0] + corners[2]) * 0.5f;

        Camera uiCamera = null;

        if (_crosshairCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = _crosshairCanvas.worldCamera;
        }

        return RectTransformUtility.WorldToScreenPoint(uiCamera, worldCenter);
    }

    private void ApplyDamage(RaycastHit hit)
    {
        IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();

        if (damageable == null)
        {
            Debug.Log($"[{_gunName}] Hit {hit.collider.name}, but it is not damageable.");
            return;
        }

        damageable.TakeDamage(_damage);
        Debug.Log($"[{_gunName}] Hit {hit.collider.name} for {_damage} damage.");
    }

    private void PlayMuzzleVfx()
    {
        if (_muzzleFlashPool == null)
        {
            return;
        }

        _muzzleFlashPool.Play(
            _muzzlePoint.position,
            _muzzlePoint.rotation,
            _muzzleFlashLifetime
        );
    }

    private void PlayBulletFlashVfx(Vector3 targetPoint)
    {
        if (_bulletFlashPool == null)
        {
            return;
        }

        Vector3 direction = targetPoint - _muzzlePoint.position;

        if (direction.sqrMagnitude <= 0.001f)
        {
            direction = _muzzlePoint.forward;
        }

        Quaternion rotation = Quaternion.LookRotation(direction.normalized);

        _bulletFlashPool.Play(
            _muzzlePoint.position,
            rotation,
            _bulletFlashLifetime
        );
    }

    private void PlayImpactVfx(RaycastHit hit)
    {
        if (_impactVfxPool == null)
        {
            return;
        }



        Quaternion impactRotation = Quaternion.LookRotation(hit.normal);

        _impactVfxPool.Play(
            hit.point,
            impactRotation,
            _impactVfxLifetime
        );
    }

    protected void NotifyGunStateChanged()
    {
        OnGunStateChanged?.Invoke(this);
    }

    protected abstract void PerformReloadFeedback();
    protected void NotifyShotFired()
    {
        OnShotFired?.Invoke();
    }

    protected void NotifyReloaded()
    {
        OnReloaded?.Invoke();
    }

    protected void NotifyEmptyMagazine()
    {
        OnEmptyMagazine?.Invoke();
    }
}