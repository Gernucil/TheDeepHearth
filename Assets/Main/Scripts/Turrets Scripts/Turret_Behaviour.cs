using System.Collections;
using UnityEngine;
public class Turrets_Behaviour : MonoBehaviour, IDamagable
{
    [Header("Базовые характеристики турели")]
    [SerializeField] private float _speedRotation = 1f;
    [SerializeField] private float _attackSpeed = 1f;
    [SerializeField, Min(0)] private int _currentHP;
    [SerializeField] private int _maxHP = 10;

    [Header("Передаваемые координаты объектов")]
    [SerializeField] private Transform _head;
    [SerializeField] private Transform _muzzleTransform;
    [SerializeField] private Transform _playerTransform;

    [Header("Используемый турелью снаряд")]
    [SerializeField] private GameObject _projectilePrefab;

    private bool _PlayerInRadius = false;
    private bool _isShooting = false;

    
    void Awake()
    {
        _head = GetComponent<Transform>();
        _currentHP = _maxHP;
    }
    
    void Update()
    {
        if (_PlayerInRadius == false)
            NoPlayerInArea();
        else
        {
            LookOnPlayer();  
            if (_isShooting == false)
            {
                StartCoroutine(ShotSpeed());
                Invoke(nameof(PerformAttack), 0f);
                _isShooting = true;
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {      
        if (other.gameObject.CompareTag("Player"))
            _PlayerInRadius = true;   
    }
    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            _PlayerInRadius = false;
    }
    void NoPlayerInArea()
    {
        _head.transform.Rotate(0, _speedRotation, 0);
    }
    void LookOnPlayer()
    {
        _head.transform.LookAt(_playerTransform);
    }
    void PerformAttack()
    {
        Instantiate(_projectilePrefab, _muzzleTransform.position, _muzzleTransform.rotation);
    }
    IEnumerator ShotSpeed()
    {
        yield return new WaitForSeconds(_attackSpeed);
        _isShooting = false;
    }
    public void ApplyDamage(int damageValue)
    {
        _currentHP -= damageValue;
        Debug.Log("Турель получила " + damageValue + " урона, у неё осталось " + _currentHP + " здоровья");
    }
}
