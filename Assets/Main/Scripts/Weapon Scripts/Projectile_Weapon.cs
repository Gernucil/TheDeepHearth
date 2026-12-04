using UnityEngine;

public class Projectile_Weapon : Base_Weapon
{     
    [SerializeField] private GameObject _prefab;

    private void Awake()
    {
        GetTransformStartPoint(_startPoint);
        GetTransformSocket(WeaponSocket);
    }
    public override void PerformAttack()
    {
        if (_prefab != null & _startPoint != null) 
            { Instantiate(_prefab, _startPoint); }
    }
}
