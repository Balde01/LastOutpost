using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class ResourcesHud : MonoBehaviour
{
    [Foldout("References"), SerializeField] private ResourceManager _resourceManager;
    [Foldout("UI"), SerializeField] private TextMeshProUGUI _resourcesAmountText;

    private void OnEnable()
    {
        if (_resourceManager != null)
        {
            _resourceManager.OnResourcesChanged += UpdateResourcesText;
        }
    }

    private void OnDisable()
    {
        if (_resourceManager != null)
        {
            _resourceManager.OnResourcesChanged -= UpdateResourcesText;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        UpdateResourcesText(_resourceManager.CurrentResources);
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_resourceManager, nameof(_resourceManager)),
            (_resourcesAmountText, nameof(_resourcesAmountText))
        );
    }

    private void UpdateResourcesText(int amount)
    {
        _resourcesAmountText.text = amount.ToString();
    }
}