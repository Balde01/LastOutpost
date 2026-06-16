using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class ShopWeaponButton : MonoBehaviour
{
    [Foldout("References"), SerializeField] private ShopMenuManager _shopMenuManager;
    [Foldout("References"), SerializeField] private Button _button;
    [Foldout("References"), SerializeField] private Image _buttonImage;

    [Foldout("Weapon"), SerializeField] private int _weaponIndex;

    [Foldout("Visual State"), SerializeField] private Color _normalColor = Color.white;
    [Foldout("Visual State"), SerializeField] private Color _selectedColor = Color.red;

    [Foldout("Visual State"), SerializeField] private GameObject _selectedFrame;

    private void OnEnable()
    {
        if (_shopMenuManager != null)
        {
            _shopMenuManager.OnSelectedWeaponChanged += HandleSelectedWeaponChanged;
        }
    }

    private void OnDisable()
    {
        if (_shopMenuManager != null)
        {
            _shopMenuManager.OnSelectedWeaponChanged -= HandleSelectedWeaponChanged;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _button.onClick.AddListener(SelectWeapon);
        SetSelected(false);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(SelectWeapon);
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_shopMenuManager, nameof(_shopMenuManager)),
            (_button, nameof(_button)),
            (_buttonImage, nameof(_buttonImage))
        );
    }

    private void SelectWeapon()
    {
        _shopMenuManager.SelectWeapon(_weaponIndex);
    }

    private void HandleSelectedWeaponChanged(int selectedWeaponIndex)
    {
        bool isSelected = selectedWeaponIndex == _weaponIndex;
        SetSelected(isSelected);
    }

    private void SetSelected(bool isSelected)
    {
        if (_buttonImage != null)
        {
            _buttonImage.color = isSelected ? _selectedColor : _normalColor;
        }

        if (_selectedFrame != null)
        {
            _selectedFrame.SetActive(isSelected);
        }
    }
}