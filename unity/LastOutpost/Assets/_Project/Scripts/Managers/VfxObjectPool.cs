using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class VfxObjectPool : MonoBehaviour
{
    [Foldout("Pool Settings"), SerializeField] private GameObject _prefab;
    [Foldout("Pool Settings"), SerializeField] private int _initialSize = 10;
    [Foldout("Pool Settings"), SerializeField] private bool _canExpand = true;

    private readonly Queue<PooledVfx> _availableObjects = new();

    private void Awake()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

        InitializePool();
    }

    private bool ValidateReferences()
    {
        return ValidatorReferences.Validate(this,
            (_prefab, nameof(_prefab))
        );
    }

    private void InitializePool()
    {
        for (int i = 0; i < _initialSize; i++)
        {
            PooledVfx pooledVfx = CreateNewObject();
            _availableObjects.Enqueue(pooledVfx);
        }
    }

    private PooledVfx CreateNewObject()
    {
        GameObject instance = Instantiate(_prefab, transform);
        instance.SetActive(false);

        PooledVfx pooledVfx = instance.GetComponent<PooledVfx>();

        if (pooledVfx == null)
        {
            pooledVfx = instance.AddComponent<PooledVfx>();
        }

        pooledVfx.Initialize(this);
        return pooledVfx;
    }

    public void Play(Vector3 position, Quaternion rotation, float lifetime)
    {
        PooledVfx pooledVfx = GetAvailableObject();

        if (pooledVfx == null)
        {
            return;
        }

        pooledVfx.Play(position, rotation, lifetime);
    }

    private PooledVfx GetAvailableObject()
    {
        if (_availableObjects.Count > 0)
        {
            return _availableObjects.Dequeue();
        }

        if (!_canExpand)
        {
            Debug.LogWarning($"[{nameof(VfxObjectPool)}] Pool is empty and cannot expand.", this);
            return null;
        }

        return CreateNewObject();
    }

    public void ReturnToPool(PooledVfx pooledVfx)
    {
        if (pooledVfx == null)
        {
            return;
        }

        pooledVfx.gameObject.SetActive(false);
        pooledVfx.transform.SetParent(transform);
        _availableObjects.Enqueue(pooledVfx);
    }
}