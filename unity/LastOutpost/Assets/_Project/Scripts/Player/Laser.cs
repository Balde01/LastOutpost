using NaughtyAttributes;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [Foldout("Laser References"), SerializeField] private Transform _laserOrigin;
    [Foldout("Laser References"), SerializeField] private Transform _laserVisual;

    [Foldout("Laser Settings"), SerializeField] private float _laserMaxDistance = 100f;
    [Foldout("Laser Settings"), SerializeField] private float _laserThickness = 0.01f;

    [Foldout("Raycast Settings"), SerializeField] private LayerMask _hitMask;
    [Foldout("Raycast Settings"), SerializeField] private bool _ignoreTriggers = true;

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
            (_laserOrigin, nameof(_laserOrigin)),
            (_laserVisual, nameof(_laserVisual))
        );
    }

    private void Update()
    {
        UpdateLaser();
    }

    private void UpdateLaser()
    {
        QueryTriggerInteraction triggerInteraction = _ignoreTriggers
            ? QueryTriggerInteraction.Ignore
            : QueryTriggerInteraction.Collide;

        bool hasHit = Physics.Raycast(
            _laserOrigin.position,
            _laserOrigin.forward,
            out RaycastHit hit,
            _laserMaxDistance,
            _hitMask,
            triggerInteraction
        );

        float distance = hasHit ? hit.distance : _laserMaxDistance;

        ApplyLaser(distance);

        Debug.DrawRay(
            _laserOrigin.position,
            _laserOrigin.forward * distance,
            hasHit ? Color.green : Color.red
        );
    }

    private void ApplyLaser(float distance)
    {
        if (distance <= 0.01f)
        {
            _laserVisual.gameObject.SetActive(false);
            return;
        }

        _laserVisual.gameObject.SetActive(true);

        Vector3 center = _laserOrigin.position + _laserOrigin.forward * (distance * 0.5f);

        _laserVisual.position = center;


        _laserVisual.rotation = Quaternion.FromToRotation(Vector3.up, _laserOrigin.forward);

        _laserVisual.localScale = new Vector3(
            _laserThickness,
            distance * 0.5f,
            _laserThickness
        );
    }
}