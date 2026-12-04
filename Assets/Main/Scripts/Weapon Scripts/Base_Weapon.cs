using System.Linq;
using Unity.Entities.UniversalDelegates;
using UnityEngine;


public class Base_Weapon : MonoBehaviour
{
    public static Base_Weapon instant;

    [Header("’арактеристики оружи€")]
    [SerializeField] private Transform _weaponSocket;

    [Header("—тартова€ точка атаки")]
    public Transform _startPoint;

    [Header("ѕровер€емые маски атаки")]
    public LayerMask _searchLayerMask;
    public LayerMask _obstacleLayerMask;
    public QueryTriggerInteraction _queryTriggerInteraction;
    private GameObject _staff;
    private int _index = 0;
    public Transform WeaponSocket { get => _weaponSocket; set => _weaponSocket = value; }

    void Awake()
    {
        ObjectPool.instance.Socket = _weaponSocket.transform;
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            PerformAttack();
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            GetWeapon();
        }

    }
    //здесь мы получаем какое оружие у нас есть в списке и активируем его на сцене
    private void GetWeapon()
    {
        _staff = ObjectPool.instance.GetPooledObject(_index);
        if (_staff != null)
        {
            _staff.transform.position = WeaponSocket.position;
            _staff.SetActive(true);
        }
        if (_index < 3)
        {
            _index++;
            if (_index >= 3)
            {
                _index = 0;
            }
        }
    }
    public Transform GetTransformSocket(Transform weaponSocket)
    {
        weaponSocket = WeaponSocket;
        return weaponSocket;
    }
    public Transform GetTransformStartPoint(Transform startPoint)
    {
        startPoint = _startPoint;
        return startPoint;
    }
    public virtual void PerformAttack() { }
}
