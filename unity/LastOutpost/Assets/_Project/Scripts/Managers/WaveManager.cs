using System;
using System.Collections;
using NaughtyAttributes;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Foldout("References"), SerializeField] private GameManager _gameManager;

    [Foldout("Player References"), SerializeField] private Transform _playerTarget;
    [Foldout("Player References"), SerializeField] private Health _playerHealth;

    [Foldout("Enemy Prefabs"), SerializeField] private GameObject[] _enemyPrefabs;

    [Foldout("Boss Wave"), SerializeField] private GameObject _bossPrefab;
    [Foldout("Boss Wave"), SerializeField] private Transform _bossSpawnPoint;
    [Foldout("Boss Wave"), SerializeField] private GameObject _blackScreenPanel;
    [Foldout("Boss Wave"), SerializeField] private AudioManager _audioManager;
    [Foldout("Boss Wave"), SerializeField] private float _bossIntroDuration = 20f;
    [Foldout("Boss Wave"), SerializeField] private bool _bossIsFinalWave = true;
    [Foldout("Boss Wave"), SerializeField] private GameObject _lightObject;

    [Foldout("Spawn Points"), SerializeField] private Transform[] _spawnPoints;

    [Foldout("Wave Settings"), SerializeField] private int _baseEnemiesPerWave = 5;
    [Foldout("Wave Settings"), SerializeField] private int _additionalEnemiesPerWave = 2;
    [Foldout("Wave Settings"), SerializeField] private float _timeBetweenSpawns = 1f;
    [Foldout("Wave Settings"), SerializeField] private float _timeBetweenWaves = 5f;

    private int _totalWavesToSpawn;
    private int _currentWaveNumber;
    private int _aliveEnemiesInCurrentWave;
    private bool _isRunning;

    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveCompleted;
    public event Action OnAllWavesCompleted;

    public int CurrentWaveNumber => _currentWaveNumber;
    public int AliveEnemiesInCurrentWave => _aliveEnemiesInCurrentWave;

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
            (_gameManager, nameof(_gameManager)),
            (_playerTarget, nameof(_playerTarget)),
            (_playerHealth, nameof(_playerHealth)),
            (_bossPrefab, nameof(_bossPrefab)),
            (_bossSpawnPoint, nameof(_bossSpawnPoint)),
            (_blackScreenPanel, nameof(_blackScreenPanel)),
            (_audioManager, nameof(_audioManager)),
            (_lightObject, nameof(_lightObject))                                                                                                    
        )
        && ValidatorReferences.ValidateArray(this, _enemyPrefabs, nameof(_enemyPrefabs))
        && ValidatorReferences.ValidateArray(this, _spawnPoints, nameof(_spawnPoints));
    }

    public void StartWaves(int totalWavesToSpawn)
    {
        if (_isRunning)
        {
            return;
        }

        _totalWavesToSpawn = totalWavesToSpawn;
        StartCoroutine(WaveRoutine());
    }

    private IEnumerator WaveRoutine()
    {
        _isRunning = true;

        for (_currentWaveNumber = 1; _currentWaveNumber <= _totalWavesToSpawn; _currentWaveNumber++)
        {
            if (_gameManager.CurrentState != GameState.Playing)
            {
                _isRunning = false;
                yield break;
            }

            OnWaveStarted?.Invoke(_currentWaveNumber);

            bool isBossWave = _bossIsFinalWave && _currentWaveNumber == _totalWavesToSpawn;

            if (isBossWave)
            {
                yield return PlayBossIntroRoutine();
                SpawnBoss();
            }
            else
            {
                yield return SpawnWave(_currentWaveNumber);
            }

            yield return WaitUntilWaveCleared();

            OnWaveCompleted?.Invoke(_currentWaveNumber);

            if (_currentWaveNumber < _totalWavesToSpawn)
            {
                yield return new WaitForSeconds(_timeBetweenWaves);
            }
        }

        _isRunning = false;
        OnAllWavesCompleted?.Invoke();
    }
    private IEnumerator PlayBossIntroRoutine()
    {
        Time.timeScale = 0f;

        if (_blackScreenPanel != null)
        {
            _blackScreenPanel.SetActive(true);
        }

        if (_audioManager != null)
        {
            _audioManager.PlayBossIntroAudio();
        }

        yield return new WaitForSecondsRealtime(_bossIntroDuration);

        //if (_audioManager != null)
        //{
        //    _audioManager.StopBossIntroAudio();
        //}

        if (_blackScreenPanel != null)
        {
            _blackScreenPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }


    private void SpawnBoss()
    {
        if (_bossPrefab == null || _bossSpawnPoint == null)
        {
            Debug.LogError("[WaveManager] Boss prefab or spawn point is missing.", this);
            return;
        }

        _aliveEnemiesInCurrentWave = 1;

        GameObject boss = Instantiate(
            _bossPrefab,
            _bossSpawnPoint.position,
            _bossSpawnPoint.rotation
        );

        InjectEnemyReferences(boss);

        Debug.Log("[WaveManager] Boss spawned.", this);
    }

    private IEnumerator SpawnWave(int waveNumber)
    {
        int enemyCount = _baseEnemiesPerWave + ((waveNumber - 1) * _additionalEnemiesPerWave);
        _aliveEnemiesInCurrentWave = enemyCount;

        for (int i = 0; i < enemyCount; i++)
        {
            if (_gameManager.CurrentState != GameState.Playing)
            {
                _isRunning = false;
                yield break;
            }

            SpawnEnemy();

            yield return new WaitForSeconds(_timeBetweenSpawns);
        }
    }

    private IEnumerator WaitUntilWaveCleared()
    {
        while (_aliveEnemiesInCurrentWave > 0)
        {
            if (_gameManager.CurrentState != GameState.Playing)
            {
                _isRunning = false;
                yield break;
            }

            yield return null;
        }
    }

    private void SpawnEnemy()
    {
        GameObject prefab = _enemyPrefabs[UnityEngine.Random.Range(0, _enemyPrefabs.Length)];
        Transform spawnPoint = _spawnPoints[UnityEngine.Random.Range(0, _spawnPoints.Length)];

        GameObject enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

       

        InjectEnemyReferences(enemy);
    }

    private void InjectEnemyReferences(GameObject enemy)
    {
        ZombieEnemyBase zombie = enemy.GetComponent<ZombieEnemyBase>();

        if (zombie != null)
        {
            zombie.Initialize(_playerTarget, _playerHealth);
        }
        
        ZombieType3Boss boss = enemy.GetComponent<ZombieType3Boss>();

        if (boss != null)
        {
            boss.InitializeBoss(_lightObject, _audioManager);
        }

        EnemyDeathReporter deathReporter = enemy.GetComponent<EnemyDeathReporter>();

        if (deathReporter != null)
        {
            deathReporter.Initialize(_gameManager, this);
        }
    }

    public void RegisterEnemyDeath()
    {
        if (_aliveEnemiesInCurrentWave <= 0)
        {
            return;
        }

        _aliveEnemiesInCurrentWave--;
    }
}