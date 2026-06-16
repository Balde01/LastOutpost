using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HealthHud : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Foldout("References"), SerializeField] private Health _playerHealth;

    [Foldout("Health UI"), SerializeField] private Image _healthFillImage;
    [Foldout("Health UI"), SerializeField] private TextMeshProUGUI _currentHealthText;
    [Foldout("Health UI"), SerializeField] private TextMeshProUGUI _maxHealthText;

    [Foldout("Hover Settings"), SerializeField] private bool _showTextOnStart = false;

    private void OnEnable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged += UpdateHealthTexts;
            _playerHealth.OnHealthRateChanged += UpdateHealthBar;
        }
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= UpdateHealthTexts;
            _playerHealth.OnHealthRateChanged -= UpdateHealthBar;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        UpdateHealthTexts(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
        UpdateHealthBar(_playerHealth.HealthRate);

        SetHealthTextVisible(_showTextOnStart);
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_playerHealth, nameof(_playerHealth)),
            (_healthFillImage, nameof(_healthFillImage)),
            (_currentHealthText, nameof(_currentHealthText)),
            (_maxHealthText, nameof(_maxHealthText))
        );
    }

    private void UpdateHealthTexts(int currentHealth, int maxHealth)
    {
        _currentHealthText.text = currentHealth.ToString();
        _maxHealthText.text = $"/{maxHealth}";
    }

    private void UpdateHealthBar(float healthRate)
    {
        _healthFillImage.fillAmount = Mathf.Clamp01(healthRate);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHealthTextVisible(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHealthTextVisible(false);
    }

    private void SetHealthTextVisible(bool visible)
    {
        _currentHealthText.gameObject.SetActive(visible);
        _maxHealthText.gameObject.SetActive(visible);
    }
}