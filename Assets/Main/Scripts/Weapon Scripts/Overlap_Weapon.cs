using System;
using UnityEngine;

public class Overlap_Weapon : Base_Weapon
{
    [Header("Значение урона атаки")]
    [SerializeField, Min(0f)] private int _damage = 10;

    [Header("Область Overlap атаки")]
    [SerializeField] private OverlapType _overlapType;
    [SerializeField] private Vector3 _offset;
    [SerializeField] private Vector3 _boxSize = Vector3.one;
    [SerializeField, Min(0f)] private float _sphereRadius = 1f;

    [Header("Препятствия")]
    [SerializeField] private bool _considerObstacles;

    [Header("Gizmos")]
    [SerializeField] private DrawGizmosType _drawGizmosType;
    [SerializeField] private Color _gizmosColor = Color.cyan;

    private readonly Collider[] _overlapResults = new Collider[32];
    private int _overlapResultsCount;

    private void Awake()
    {
        GetTransformStartPoint(_startPoint);
        GetTransformSocket(WeaponSocket);
    }

    public override void PerformAttack()
    {
        Debug.Log("Атаковал");
        if (TryFindEnemies())
            TryAttackEnemies();
    }
    private bool TryFindEnemies()
    {
        var position = _startPoint.TransformPoint(_offset);

        _overlapResultsCount = _overlapType switch
        {
            OverlapType.Box => OverlapBox(position),
            OverlapType.Sphere => OverlapSphere(position),

            _ => throw new ArgumentOutOfRangeException(nameof(_overlapType))
        };

        return _overlapResultsCount > 0;
    }
    private void TryAttackEnemies()
    {
        for (int i = 0; i < _overlapResultsCount; i++)
        {
            if (_overlapResults[i].TryGetComponent(out IDamagable damagable) == false)
                continue;


            if (_considerObstacles)
            {
                var startPointPosition = _startPoint.position;
                var colliderPosition = _overlapResults[i].transform.position;
                var hasObstacle = Physics.Linecast(startPointPosition, end: colliderPosition, _obstacleLayerMask.value);

                if (hasObstacle)
                    continue;
            }

            Debug.Log("Попал");
            damagable.ApplyDamage(_damage);
        }
    }
    private int OverlapBox(Vector3 position)
    {
        return Physics.OverlapBoxNonAlloc(center: position, halfExtents: _boxSize / 2, _overlapResults,
            _startPoint.rotation, _searchLayerMask.value, _queryTriggerInteraction);
    }
    private int OverlapSphere(Vector3 position)
    {
        return Physics.OverlapSphereNonAlloc(position, radius: _sphereRadius, _overlapResults, _searchLayerMask.value, _queryTriggerInteraction);
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        TryDrawGizmos(DrawGizmosType.Always);
    }
    private void OnDrawGizmosSelected()
    {
        TryDrawGizmos(DrawGizmosType.OnSelected);

    }
    private void TryDrawGizmos(DrawGizmosType requiredType)
    {
        if (_drawGizmosType != requiredType)
            return;
        if (_startPoint == null)
            return;

        Gizmos.matrix = _startPoint.localToWorldMatrix;
        Gizmos.color = _gizmosColor;

        switch (_overlapType)
        {
            case OverlapType.Box: Gizmos.DrawCube(center: _offset, _boxSize); break;
            case OverlapType.Sphere: Gizmos.DrawSphere(_offset, _sphereRadius); break;

            default: throw new ArgumentOutOfRangeException(nameof(_overlapType));
        }
    }
#endif
}
