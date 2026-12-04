using UnityEngine;

public class Raycast_Weapon : Base_Weapon
{
    [SerializeField] private int _damage;

    [Header("Ray")]
    [SerializeField, Min(0)] private float _distance = Mathf.Infinity;
    [SerializeField] private int _shotCount = 1;

    [Header("Spread")]
    [SerializeField] private bool _useSpread;
    [SerializeField, Min(0)] private float _spreadFactor = 1f;
    private void Awake()
    {

        GetTransformStartPoint(_startPoint);
        GetTransformSocket(WeaponSocket);
    }
    public override void PerformAttack()
    {
        var direction = _useSpread ? transform.forward + CalculateSpread() : transform.forward;
        var ray = new Ray(origin: transform.position, direction);

        for (int i = 0; i <= _shotCount; i++)
        {
            if (Physics.Raycast(ray, out RaycastHit hitInfo, _distance, _searchLayerMask, _queryTriggerInteraction))
            {
                var hitCollider = hitInfo.collider;
                if (hitCollider.TryGetComponent(out IDamagable damagable))
                    damagable.ApplyDamage(_damage);
            }
        }
    }

    private Vector3 CalculateSpread()
    {
        return new Vector3
        {
        x = UnityEngine.Random.Range(-_spreadFactor, _spreadFactor),
        y = UnityEngine.Random.Range(-_spreadFactor, _spreadFactor),
        z = UnityEngine.Random.Range(-_spreadFactor, _spreadFactor)
        };

    }
}
