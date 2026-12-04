using Assets.Main.Scripts.Global_Scripts;
using System;
using UnityEngine;

public class Player_Controller : MonoBehaviour, IDamagable
{
    [Header("Характеристики персонажа")]
    [SerializeField] private float _speedWalk = 15f;
    [SerializeField] private float _speedRun = 30f;
    [SerializeField] private float _jumpForce = 1f;
    [SerializeField, Range(0.1f, 2f), Min(0.1f)] private float _rotateSpeed = 1f;
    [SerializeField] private int _currentHP;
    [SerializeField] private int _maxHP = 100;
    [SerializeField] private float _jumpPowerMultiplire = 1;

    [Header("Компоненты")]
    [SerializeField] private CharacterController _ChCtrl;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private Transform _light;
    [SerializeField] private Light _playerLight;

    [Header("UI Компоненты")]
    [SerializeField] private HP_Slider _sliderValue;
    [SerializeField] private Animation _startScreen;

    private readonly float _gravity = -9.81f;

    private Vector3 _velocity;
    private Vector3 _direction;
    private Vector2 _rotation;
    void Start()
    {
        Init();
    }
    
    void Update()
    {
        CtrlCamera();
        CalcVelocity();
        UpdPlayerStats();
        LightOn();
        OnCollide_Event();
        _ChCtrl.Move(_velocity);
    }

    void OnCollide_Event()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            GlobalEventManager.SendCollide(); 
        }
    }
    void UpdPlayerStats()
    {
        _sliderValue.LookAtYourHP(_currentHP);
    }
    void CalcVelocity() 
    {
        if (_ChCtrl.isGrounded && Input.GetKey(KeyCode.Space))
        {
            _velocity.y = 0;
            _velocity.y += (Mathf.Sqrt(_jumpForce * -3.0f * _gravity)) * _jumpPowerMultiplire;
        }
        else
        {
            if (_velocity.y >= _gravity & !_ChCtrl.isGrounded)
            {
                _velocity.y += (_gravity * Time.deltaTime) / 3;
            }
        }
        _direction = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        _direction *= (Input.GetKey(KeyCode.LeftShift) ? _speedRun : _speedWalk) * Time.deltaTime;
        Vector3 move = Quaternion.Euler(0, _mainCamera.transform.eulerAngles.y, 0) * new Vector3(_direction.x, 0, _direction.y);
        _velocity = new Vector3(move.x, _velocity.y, move.z);
        
    }
    void CtrlCamera()
    {
        _ChCtrl.transform.rotation = Quaternion.Euler(0, _mainCamera.transform.eulerAngles.y, 0);
        Vector2 mouseDelta = new(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        mouseDelta *= _rotateSpeed;
        _rotation.y += mouseDelta.x;
        _rotation.x = Mathf.Clamp(_rotation.x - mouseDelta.y, -90, 90);
        _mainCamera.transform.eulerAngles = _rotation;
    }
    void LightOn()
    {
        if (Input.GetKeyDown(KeyCode.F)) 
        {
            _playerLight.enabled = !_playerLight.enabled;
        }
    }

    void Init()
    {      
        Cursor.lockState = CursorLockMode.Locked;
        _currentHP = _maxHP;
        _sliderValue.LookAtYourHP(_maxHP);
        _playerLight.enabled = false;
        AnimationPlay.StartScene(_startScreen);
    }
    public void ApplyDamage(int damageValue)
    {
        _currentHP -= damageValue;
    }
}
/*void CheckGrounded() Оставлю для лучших времён
    {
        RaycastHit hit;
        Vector3 rayStart = _ChCtrl.transform.position;
        Ray ray = new Ray (_ChCtrl.transform.position, Vector3.down);
        _collider.Raycast(ray, out hit, _groundCheckDistance);
        if (hit.collider == CompareTag("Ground"))
        {
            Debug.Log("Пол задели");
            _isGrounded = true;
        }
        else
        {
            Debug.Log("Прыгнулось");
            _isGrounded = false;
        } 
     
        //Визуализация в редакторе
        Debug.DrawRay(rayStart, Vector3.down * (_groundCheckDistance), _isGrounded ? Color.green : Color.red);
    }*/