using NaughtyAttributes;
using UnityEngine;

public class ZombieType1 : ZombieEnemyBase
{
    [Foldout("Animator Parameters") ,SerializeField] private string _isBitingParameterName = "isBiting";

    protected override void Awake()
    {
        base.Awake();
        _animator.SetBool(_isBitingParameterName, false);
    }
    protected override void Start()
    {
        
        base.Start();

        if (_agent != null)
        {
            _agent.speed = _moveSpeed;
        }
    }

    protected override void AttackPlayer()
    {
        base.AttackPlayer();
        Debug.Log("[ZombieType1] Basic bite attack.", this);
    }
}