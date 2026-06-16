using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenuManager : MonoBehaviour
{
    [Foldout("References"), SerializeField] private ResourceManager _resourceManager;
    [Foldout("References"), SerializeField] private WeaponManager _weaponManager;

    [Foldout("Panels"), SerializeField] private GameObject _specsPanel;
    [Foldout("Panels"), SerializeField] private GameObject _selectionPromptPanel;

    [Foldout("Prompt UI"), SerializeField] private TextMeshProUGUI _selectionPromptText;

    [Foldout("Specs UI"), SerializeField] private TextMeshProUGUI _weaponNameText;
    [Foldout("Specs UI"), SerializeField] private TextMeshProUGUI _ammoText;
    [Foldout("Specs UI"), SerializeField] private TextMeshProUGUI _rateOfFireText;
    [Foldout("Specs UI"), SerializeField] private TextMeshProUGUI _rangeText;
    [Foldout("Specs UI"), SerializeField] private TextMeshProUGUI _fireModesText;

    [Foldout("Buy UI"), SerializeField] private Button _buyButton;
    [Foldout("Buy UI"), SerializeField] private TextMeshProUGUI _buyButtonText;

    [Foldout("Feedback UI"), SerializeField] private TextMeshProUGUI _statusText;

    private Gun _selectedWeapon;
    private int _selectedWeaponIndex = -1;
    public event System.Action<int> OnSelectedWeaponChanged;

    private void OnEnable()
    {
        if (_resourceManager != null)
        {
            _resourceManager.OnResourcesChanged += HandleResourcesChanged;
        }

        if (_weaponManager != null)
        {
            _weaponManager.OnWeaponUnlocked += HandleWeaponUnlocked;
        }
    }

    private void OnDisable()
    {
        if (_resourceManager != null)
        {
            _resourceManager.OnResourcesChanged -= HandleResourcesChanged;
        }

        if (_weaponManager != null)
        {
            _weaponManager.OnWeaponUnlocked -= HandleWeaponUnlocked;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        _buyButton.onClick.AddListener(BuySelectedWeapon);
        ShowInitialShopState();
    }

    private void OnDestroy()
    {
        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(BuySelectedWeapon);
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_resourceManager, nameof(_resourceManager)),
            (_weaponManager, nameof(_weaponManager)),
            (_specsPanel, nameof(_specsPanel)),
            (_selectionPromptPanel, nameof(_selectionPromptPanel)),
            (_selectionPromptText, nameof(_selectionPromptText)),
            (_weaponNameText, nameof(_weaponNameText)),
            (_ammoText, nameof(_ammoText)),
            (_rateOfFireText, nameof(_rateOfFireText)),
            (_rangeText, nameof(_rangeText)),
            (_fireModesText, nameof(_fireModesText)),
            (_buyButton, nameof(_buyButton)),
            (_buyButtonText, nameof(_buyButtonText)),
            (_statusText, nameof(_statusText))
        );
    }

    public void ShowInitialShopState()
    {
        _selectedWeapon = null;
        _selectedWeaponIndex = -1;

        _selectionPromptPanel.SetActive(true);
        _specsPanel.SetActive(false);

        _selectionPromptText.text = "SELECT A WEAPON";
        _statusText.text = "Choose a weapon to view specs";

        _buyButton.interactable = false;
        _buyButtonText.text = "BUY";
        OnSelectedWeaponChanged?.Invoke(-1);
    }

    public void SelectWeapon(int weaponIndex)
    {
        Gun weapon = _weaponManager.GetWeapon(weaponIndex);

        if (weapon == null)
        {
            Debug.LogWarning($"[ShopMenuManager] No weapon found at index {weaponIndex}.", this);
            return;
        }

        _selectedWeapon = weapon;
        _selectedWeaponIndex = weaponIndex;

        _selectionPromptPanel.SetActive(false);
        _specsPanel.SetActive(true);

        RefreshSpecs();
        RefreshBuyButton();

        OnSelectedWeaponChanged?.Invoke(_selectedWeaponIndex);
    }

    private void RefreshSpecs()
    {
        if (_selectedWeapon == null)
        {
            return;
        }

        _weaponNameText.text = _selectedWeapon.GunName.ToUpper();
        _ammoText.text = _selectedWeapon.AmmoSpec;
        _rateOfFireText.text = _selectedWeapon.RateOfFireSpec;
        _rangeText.text = _selectedWeapon.RangeSpec;
        _fireModesText.text = _selectedWeapon.FireModesSpec;
    }

    private void RefreshBuyButton()
    {
        if (_selectedWeapon == null)
        {
            _buyButton.interactable = false;
            _buyButtonText.text = "BUY";
            _statusText.text = "Choose a weapon to view specs.";
            return;
        }

        if (_selectedWeapon.IsOwned)
        {
            _buyButton.interactable = false;
            _buyButtonText.text = "OWNED";
            _statusText.text = "ALREADY OWNED";
            return;
        }

        if (!_resourceManager.CanAfford(_selectedWeapon.Price))
        {
            _buyButton.interactable = false;
            _buyButtonText.text = "BUY";
            _statusText.text = $"PRICE: {_selectedWeapon.Price}";
            return;
        }

        _buyButton.interactable = true;
        _buyButtonText.text = "BUY";
        _statusText.text = $"PRICE: {_selectedWeapon.Price}";
    }

    private void BuySelectedWeapon()
    {
        if (_selectedWeapon == null)
        {
            ShowInitialShopState();
            return;
        }

        if (_selectedWeapon.IsOwned)
        {
            RefreshBuyButton();
            return;
        }

        if (!_resourceManager.TrySpend(_selectedWeapon.Price))
        {
            RefreshBuyButton();
            return;
        }

        bool unlocked = _weaponManager.TryUnlockWeapon(_selectedWeapon);

        if (!unlocked)
        {
            _statusText.text = "PURCHASE FAILED";
            RefreshBuyButton();
            return;
        }

        _statusText.text = "PURCHASED";
        RefreshBuyButton();
    }

    private void HandleResourcesChanged(int amount)
    {
        RefreshBuyButton();
    }

    private void HandleWeaponUnlocked(Gun weapon)
    {
        if (_selectedWeapon == weapon)
        {
            RefreshBuyButton();
        }
    }
}