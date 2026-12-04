using System;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamagable
{
    [SerializeField] private int _maxHP;
    [SerializeField] private int _currentHP;
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Transform _startPoint;
    [SerializeField] private int  _maxSearchingTime = 10;

    [Header("Проверяемые маски поиска")]
    [SerializeField] private LayerMask _searchLayerMask;
    [SerializeField] private LayerMask _obstacleLayerMask;

    [Header("Область Overlap поиска")]
    [SerializeField] private Transform _overlapStartPoint;
    [SerializeField] private OverlapType _overlapType;
    [SerializeField] private Vector3 _offset;
    [SerializeField] private Vector3 _boxSize = Vector3.one;
    [SerializeField, Min(0f)] private float _sphereRadius = 15f;
    [SerializeField] private QueryTriggerInteraction _queryTriggerInteraction;

    [Header("Препятствия")]
    [SerializeField] private bool _considerObstacles;

    [Header("Gizmos")]
    [SerializeField] private DrawGizmosType _drawGizmosType;
    [SerializeField] private Color _gizmosColor = Color.cyan;

    private readonly Collider[] _overlapResults = new Collider[32];
    private int _overlapResultsCount;
    [SerializeField] private int _searchingTime;
    private int _tickSearchingTime;
    private void Awake()
    {
        Init();
    }
    void Start()
    {
        TimeTickSystem.OnTick += TimeTickSystem_OnTick;
    }

    private void TimeTickSystem_OnTick(object sender, TimeTickSystem.OnTickEventArgs e)
    {
        if (TryFindEnemies())
        {
            TryMoveToEnemies();
            _searchingTime = 0;
            _tickSearchingTime = 1;
        }
        else 
        {
            _searchingTime += _tickSearchingTime;
            if (_searchingTime >= _maxSearchingTime)
            {
                BackToStartPoint();
                _searchingTime -= _maxSearchingTime;
                _tickSearchingTime = 0;
            }
        }
    }

    void BackToStartPoint()
    {
        Vector3 target = _startPoint.transform.position;
        _agent.SetDestination(target);
    }
    public void ApplyDamage(int damageValue)
    {
        _currentHP -= damageValue;
        if (_currentHP <= 0)
        {
            TimeTickSystem.OnTick -= TimeTickSystem_OnTick;
            Destroy(this.gameObject);
        }    
    }
    private void Init()
    {
        _agent = GetComponent<NavMeshAgent>();
        _currentHP = _maxHP;
        _searchingTime = 0;
    }
    private bool TryFindEnemies()
    {
        var position = _overlapStartPoint.TransformPoint(_offset);

        _overlapResultsCount = _overlapType switch
        {
            OverlapType.Box => OverlapBox(position),
            OverlapType.Sphere => OverlapSphere(position),

            _ => throw new ArgumentOutOfRangeException(nameof(_overlapType))
        };

        return _overlapResultsCount > 0;
        
    }
    private void TryMoveToEnemies()
    {
        for (int i = 0; i < _overlapResultsCount; i++)
        {
            if (_overlapResults[i].TryGetComponent(out CharacterController controller) == false)
                continue;

            if (_considerObstacles)
            {
                var startPointPosition = _overlapStartPoint.position;
                var colliderPosition = _overlapResults[i].transform.position;
                var hasObstacle = Physics.Linecast(startPointPosition, end: colliderPosition, _obstacleLayerMask.value);

                if (hasObstacle)
                    continue;
            }

            _agent.SetDestination(controller.transform.position);
        }    
    }
    private int OverlapBox(Vector3 position)
    {
        return Physics.OverlapBoxNonAlloc(center: position, halfExtents: _boxSize / 2, _overlapResults,
            _overlapStartPoint.rotation, _searchLayerMask.value, _queryTriggerInteraction);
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
        if (_overlapStartPoint == null)
            return;

        Gizmos.matrix = _overlapStartPoint.localToWorldMatrix;
        Gizmos.color = _gizmosColor;

        switch (_overlapType)
        {
            case OverlapType.Box: Gizmos.DrawCube(center: _offset, _boxSize); break;
            case OverlapType.Sphere: Gizmos.DrawSphere(_offset, _sphereRadius / 8.5f); break;

            default: throw new ArgumentOutOfRangeException(nameof(_overlapType));
        }
    }
#endif
}
