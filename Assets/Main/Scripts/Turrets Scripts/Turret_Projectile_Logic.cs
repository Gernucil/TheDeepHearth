using System;
using System.Collections;
using UnityEngine;

public class Turret_Projectile_Logic : MonoBehaviour
{
    [SerializeField] private Transform _muzzleTransform;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _force = 10f;
    [SerializeField] private ForceMode _forceMode = ForceMode.Impulse;
    [SerializeField] private int _damage = 1;
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
        _rigidbody.AddForce(transform.forward * _force, _forceMode);
        StartCoroutine(nameof(Timer));
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player") && collision.collider.TryGetComponent(out IDamagable damagable))
        {
            damagable.ApplyDamage(_damage);
            DestroyProjectile();
        };
    }
    void DestroyProjectile()
    {
        Destroy(this.gameObject);
    }
     IEnumerator Timer()
    {
        yield return new WaitForSeconds(2);
        DestroyProjectile();
    }
}
