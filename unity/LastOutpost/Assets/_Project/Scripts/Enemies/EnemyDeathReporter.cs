using NaughtyAttributes;
using UnityEngine;

public class EnemyDeathReporter : MonoBehaviour
{
    [Foldout("References"), SerializeField] private Health _health;

    private GameManager _gameManager;
    private WaveManager _waveManager;
    private bool _hasReportedDeath;

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.OnDied += ReportDeath;
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.OnDied -= ReportDeath;
        }
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_health, nameof(_health))
        );
    }

    public void Initialize(GameManager gameManager, WaveManager waveManager)
    {
        _gameManager = gameManager;
        _waveManager = waveManager;
    }

    private void ReportDeath()
    {
        if (_hasReportedDeath)
        {
            return;
        }

        _hasReportedDeath = true;

        if (_gameManager != null)
        {
            _gameManager.RegisterEnemyKilled();
        }

        if (_waveManager != null)
        {
            _waveManager.RegisterEnemyDeath();
        }

        //Destroy(gameObject);
    }
}