using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ObjectiveProgressHud : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Foldout("References"), SerializeField] private GameManager _gameManager;

    [Foldout("UI"), SerializeField] private Image _progressFillImage;
    [Foldout("UI"), SerializeField] private TextMeshProUGUI _progressTextInPercent;

    [Foldout("Hover Settings"), SerializeField] private bool _showTextOnStart = false;

    private void OnEnable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnObjectiveProgressChanged += UpdateProgress;
        }
    }

    private void OnDisable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnObjectiveProgressChanged -= UpdateProgress;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        UpdateProgress(_gameManager.ObjectiveProgressRate);
        SetProgressTextVisible(_showTextOnStart);
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_gameManager, nameof(_gameManager)),
            (_progressFillImage, nameof(_progressFillImage)),
            (_progressTextInPercent, nameof(_progressTextInPercent))
        );
    }

    private void UpdateProgress(float progressRate)
    {
        progressRate = Mathf.Clamp01(progressRate);

        _progressFillImage.fillAmount = progressRate;
        UpdateProgressText(progressRate);
    }

    private void UpdateProgressText(float progressRate)
    {
        int progressInPercent = Mathf.RoundToInt(progressRate * 100f);
        _progressTextInPercent.text = $"{progressInPercent}%";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetProgressTextVisible(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetProgressTextVisible(false);
    }

    private void SetProgressTextVisible(bool visible)
    {
        _progressTextInPercent.gameObject.SetActive(visible);
    }
}