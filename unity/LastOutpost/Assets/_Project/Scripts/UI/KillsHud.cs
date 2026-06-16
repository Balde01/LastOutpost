using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class KillsHud : MonoBehaviour
{
    [Foldout("References"), SerializeField] private GameManager _gameManager;

    [Foldout("Kills UI"), SerializeField] private TextMeshProUGUI _killsText;

    [Foldout("Waves UI"), SerializeField] private TextMeshProUGUI _wavesText;

    private void OnEnable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnKillsChanged += UpdateKillsText;
            _gameManager.OnWavesChanged += UpdateWavesText;
        }
    }

    private void OnDisable()
    {
        if (_gameManager != null)
        {
            _gameManager.OnKillsChanged -= UpdateKillsText;
            _gameManager.OnWavesChanged -= UpdateWavesText;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        UpdateKillsText(_gameManager.CurrentKills);
        UpdateWavesText(
            _gameManager.CompletedWaves,
            _gameManager.RequiredWavesToSurvive
        );
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_gameManager, nameof(_gameManager)),
            (_killsText, nameof(_killsText)),
            (_wavesText, nameof(_wavesText))
        );
    }

    private void UpdateKillsText(int currentKills)
    {
        _killsText.text = currentKills.ToString();
    }

    private void UpdateWavesText(int completedWaves, int requiredWaves)
    {
        _wavesText.text = $"{completedWaves} / {requiredWaves}";
    }
}