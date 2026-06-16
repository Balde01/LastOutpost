using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public enum GameState
{
    Intro,
    Playing,
    Victory,
    Defeat
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Foldout("Objective"), SerializeField] private int _requiredWavesToSurvive = 5;

    [Foldout("References"), SerializeField] private WaveManager _waveManager;

    [Foldout("Player"), SerializeField] private Health _playerHealth;

    private int _completedWaves;
    private int _currentKills;
    private GameState _currentState = GameState.Intro;

    public event Action<int, int> OnWavesChanged;
    public event Action<int> OnKillsChanged;
    public event Action<float> OnObjectiveProgressChanged;
    public event Action OnVictory;
    public event Action OnDefeat;

    public int CompletedWaves => _completedWaves;
    public int RequiredWavesToSurvive => _requiredWavesToSurvive;
    public int CurrentKills => _currentKills;
    public GameState CurrentState => _currentState;

    public float ObjectiveProgressRate
    {
        get
        {
            if (_requiredWavesToSurvive <= 0)
            {
                return 1f;
            }

            return Mathf.Clamp01((float)_completedWaves / _requiredWavesToSurvive);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("[GameManager] Multiple instances detected. There should only be one GameManager in the scene.", this);
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDied += HandlePlayerDied;
        }

        if (_waveManager != null)
        {
            _waveManager.OnWaveCompleted += HandleWaveCompleted;
            _waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;
        }


    }

    private void OnDisable()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDied -= HandlePlayerDied;
        }

        if (_waveManager != null)
        {
            _waveManager.OnWaveCompleted -= HandleWaveCompleted;
            _waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
        }
        if (IntroManager.Instance != null)
        {
            IntroManager.Instance.UnregisterOnIntroComplete(HandleIntroFinished);
            Debug.Log("[GameManager] Waiting for intro to finish before starting the game.", this);
        }
        
    }

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }
                if (IntroManager.Instance != null)
        {
            IntroManager.Instance.RegisterOnIntroComplete(HandleIntroFinished);
        }


        NotifyObjectiveChanged();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_playerHealth, nameof(_playerHealth)),
            (_waveManager, nameof(_waveManager))
        );
    }

    private void HandleIntroFinished()
    {
        ChangeState(GameState.Playing);
        _waveManager.StartWaves(_requiredWavesToSurvive);
    }


    public void RegisterEnemyKilled()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        _currentKills++;
        OnKillsChanged?.Invoke(_currentKills);
    }

    public void RegisterEnemyReachedGoal()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        LoseGame();
    }

    private void HandleWaveCompleted(int completedWaveNumber)
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        _completedWaves = Mathf.Clamp(completedWaveNumber, 0, _requiredWavesToSurvive);
        NotifyObjectiveChanged();

        if (_completedWaves >= _requiredWavesToSurvive)
        {
            WinGame();
        }
    }

    private void HandleAllWavesCompleted()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        WinGame();
    }

    private void HandlePlayerDied()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        LoseGame();
    }

    private void WinGame()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        ChangeState(GameState.Victory);

        Debug.Log("[GameManager] Victory. Player survived all waves.", this);
        OnVictory?.Invoke();
    }

    private void LoseGame()
    {
        if (_currentState != GameState.Playing)
        {
            return;
        }

        ChangeState(GameState.Defeat);

        Debug.Log("[GameManager] Defeat.", this);
        OnDefeat?.Invoke();
    }

    private void NotifyObjectiveChanged()
    {
        OnWavesChanged?.Invoke(_completedWaves, _requiredWavesToSurvive);
        OnObjectiveProgressChanged?.Invoke(ObjectiveProgressRate);
    }

    public void ChangeState(GameState newState)
    {
        _currentState = newState;
    }
}