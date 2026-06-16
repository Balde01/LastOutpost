using NaughtyAttributes;
using UnityEngine;

public class EnemyGoalZone : MonoBehaviour
{
    [Foldout("References"), SerializeField] private GameManager _gameManager;

    [Foldout("Detection"), SerializeField] private string _enemyTag = "Enemy";

    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_gameManager, nameof(_gameManager))
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(_enemyTag))
        {
            return;
        }

        _gameManager.RegisterEnemyReachedGoal();
    }
}