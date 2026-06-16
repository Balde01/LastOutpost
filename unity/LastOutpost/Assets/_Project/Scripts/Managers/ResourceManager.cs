using System;
using NaughtyAttributes;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [Foldout("Resources"), SerializeField] private int _currentResources = 2450;

    public event Action<int> OnResourcesChanged;
    public event Action<int> OnNotEnoughResources;

    public int CurrentResources => _currentResources;

    private static ResourceManager _instance;

    public static ResourceManager Instance => _instance;

    private void Start()
    {
        if (_instance != null && _instance != this)
        {
            Debug.LogWarning("[ResourceManager] Multiple instances detected. Destroying duplicate.", this);
            Destroy(gameObject);
            return;
        }
        _instance = this;
        NotifyResourcesChanged();
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && _currentResources >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("[ResourceManager] Cannot spend a negative amount.", this);
            return false;
        }

        if (!CanAfford(amount))
        {
            Debug.Log($"[ResourceManager] Not enough resources. Required: {amount}, Current: {_currentResources}", this);
            OnNotEnoughResources?.Invoke(amount);
            return false;
        }

        _currentResources -= amount;
        NotifyResourcesChanged();
        return true;
    }

    public void AddResources(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _currentResources += amount;
        NotifyResourcesChanged();
    }

    private void NotifyResourcesChanged()
    {
        OnResourcesChanged?.Invoke(_currentResources);
    }
}