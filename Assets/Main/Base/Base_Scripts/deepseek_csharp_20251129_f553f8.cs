using UnityEngine;
using System.Collections;

public class SmoothPlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpForce = 7f;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundMask = 1;
    
    [Header("Camera Settings")]
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    public float mouseSensitivity = 2f;
    public float cameraSmoothness = 5f;
    public Vector2 pitchMinMax = new Vector2(-80f, 80f);
    
    [Header("First Person Settings")]
    public Vector3 fpCameraOffset = new Vector3(0f, 1.6f, 0f);
    
    [Header("Third Person Settings")]
    public Vector3 tpCameraOffset = new Vector3(0f, 1.5f, -3f);
    public float tpCameraCollisionOffset = 0.3f;
    
    // Private variables
    private Rigidbody rb;
    private Vector3 movement;
    private bool isGrounded;
    private bool isSprinting;
    private bool jumpPressed;
    
    // Camera variables
    private float cameraPitch;
    private float cameraYaw;
    private bool isFirstPerson = true;
    private Camera currentCamera;
    
    // Smooth movement
    private Vector3 targetVelocity;
    private Vector3 currentVelocity;
    private float velocitySmoothTime = 0.1f;
    
    void Start()
    {
        InitializeComponents();
        SetupCameras();
        LockCursor();
    }
    
    void InitializeComponents()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        // Настройка Rigidbody для плавного движения
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }
    
    void SetupCameras()
    {
        // Создаем камеры если они не назначены
        if (firstPersonCamera == null || thirdPersonCamera == null)
        {
            CreateCameras();
        }
        
        // Начальная настройка камер
        SwitchCamera(isFirstPerson);
        
        // Инициализируем углы камеры
        cameraYaw = transform.eulerAngles.y;
        cameraPitch = firstPersonCamera.transform.localEulerAngles.x;
    }
    
    void CreateCameras()
    {
        // Создаем камеру первого лица
        if (firstPersonCamera == null)
        {
            GameObject fpCameraGO = new GameObject("FirstPersonCamera");
            fpCameraGO.transform.SetParent(transform);
            fpCameraGO.transform.localPosition = fpCameraOffset;
            firstPersonCamera = fpCameraGO.AddComponent<Camera>();
            firstPersonCamera.nearClipPlane = 0.01f;
        }
        
        // Создаем камеру третьего лица
        if (thirdPersonCamera == null)
        {
            GameObject tpCameraGO = new GameObject("ThirdPersonCamera");
            tpCameraGO.transform.SetParent(transform);
            tpCameraGO.transform.localPosition = tpCameraOffset;
            thirdPersonCamera = tpCameraGO.AddComponent<Camera>();
            
            // Добавляем SpringArm для избежания коллизий
            SetupSpringArm(tpCameraGO.transform);
        }
    }
    
    void SetupSpringArm(Transform cameraTransform)
    {
        // Простой SpringArm для избежания коллизий
        StartCoroutine(CameraCollisionCheck(cameraTransform));
    }
    
    void Update()
    {
        GetInput();
        HandleCameraRotation();
        HandleCameraSwitch();
        HandleJump();
    }
    
    void FixedUpdate()
    {
        CheckGrounded();
        HandleMovement();
        UpdateCameraPosition();
    }
    
    void GetInput()
    {
        // Движение (старая система Input Manager)
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        movement = new Vector3(horizontal, 0f, vertical).normalized;
        
        // Мышь
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        // Обновляем углы камеры
        cameraYaw += mouseX;
        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, pitchMinMax.x, pitchMinMax.y);
        
        // Прыжок и спринт
        jumpPressed = Input.GetButtonDown("Jump");
        isSprinting = Input.GetKey(KeyCode.LeftShift);
    }
    
    void HandleMovement()
    {
        if (movement.magnitude >= 0.1f)
        {
            // Преобразуем ввод в направление относительно камеры
            Vector3 moveDirection = Vector3.zero;
            
            if (isFirstPerson)
            {
                // От первого лица - относительно взгляда камеры
                moveDirection = currentCamera.transform.forward * movement.z + 
                               currentCamera.transform.right * movement.x;
            }
            else
            {
                // От третьего лица - относительно направления игрока
                moveDirection = transform.forward * movement.z + 
                               transform.right * movement.x;
            }
            
            moveDirection.y = 0;
            moveDirection.Normalize();
            
            // Определяем скорость
            float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
            
            // Плавное изменение скорости
            targetVelocity = moveDirection * currentSpeed;
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, velocitySmoothTime * 10f * Time.fixedDeltaTime);
            
            // Применяем движение
            rb.linearVelocity = new Vector3(currentVelocity.x, rb.linearVelocity.y, currentVelocity.z);
            
            // Плавный поворот игрока в третьем лице
            if (!isFirstPerson && movement.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.fixedDeltaTime);
            }
        }
        else
        {
            // Плавная остановка
            targetVelocity = Vector3.zero;
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, velocitySmoothTime * 10f * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(currentVelocity.x, rb.linearVelocity.y, currentVelocity.z);
        }
    }
    
    void HandleCameraRotation()
    {
        if (isFirstPerson)
        {
            // Первое лицо: игрок поворачивается с камерой
            transform.rotation = Quaternion.Euler(0f, cameraYaw, 0f);
            firstPersonCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
        else
        {
            // Третье лицо: камера вращается вокруг игрока
            Quaternion targetRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
            thirdPersonCamera.transform.rotation = Quaternion.Lerp(
                thirdPersonCamera.transform.rotation, 
                targetRotation, 
                cameraSmoothness * Time.deltaTime
            );
            
            // Позиция камеры третьего лица
            Vector3 desiredPosition = transform.position + 
                                    transform.TransformVector(tpCameraOffset);
            thirdPersonCamera.transform.position = Vector3.Lerp(
                thirdPersonCamera.transform.position,
                desiredPosition,
                cameraSmoothness * Time.deltaTime
            );
        }
    }
    
    void UpdateCameraPosition()
    {
        if (!isFirstPerson)
        {
            HandleThirdPersonCameraCollision();
        }
    }
    
    void HandleThirdPersonCameraCollision()
    {
        Vector3 desiredCameraPos = transform.TransformPoint(tpCameraOffset);
        Vector3 direction = desiredCameraPos - transform.position;
        float distance = direction.magnitude;
        
        RaycastHit hit;
        if (Physics.Raycast(transform.position + Vector3.up * 1f, direction.normalized, out hit, distance, groundMask))
        {
            thirdPersonCamera.transform.position = hit.point - direction.normalized * tpCameraCollisionOffset;
        }
        else
        {
            thirdPersonCamera.transform.localPosition = Vector3.Lerp(
                thirdPersonCamera.transform.localPosition,
                tpCameraOffset,
                cameraSmoothness * Time.deltaTime
            );
        }
    }
    
    void HandleCameraSwitch()
    {
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.V))
        {
            SwitchCamera(!isFirstPerson);
        }
    }
    
    public void SwitchCamera(bool firstPerson)
    {
        isFirstPerson = firstPerson;
        
        if (firstPerson)
        {
            // Переключаемся на первое лицо
            firstPersonCamera.gameObject.SetActive(true);
            thirdPersonCamera.gameObject.SetActive(false);
            currentCamera = firstPersonCamera;
            
            // Сбрасываем позицию камеры первого лица
            firstPersonCamera.transform.localPosition = fpCameraOffset;
            firstPersonCamera.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
        else
        {
            // Переключаемся на третье лицо
            firstPersonCamera.gameObject.SetActive(false);
            thirdPersonCamera.gameObject.SetActive(true);
            currentCamera = thirdPersonCamera;
            
            // Обновляем позицию камеры третьего лица
            UpdateThirdPersonCameraPosition();
        }
    }
    
    void UpdateThirdPersonCameraPosition()
    {
        thirdPersonCamera.transform.position = transform.position + transform.TransformVector(tpCameraOffset);
        thirdPersonCamera.transform.rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
    }
    
    void HandleJump()
    {
        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        }
    }
    
    void CheckGrounded()
    {
        RaycastHit hit;
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(rayStart, Vector3.down, out hit, groundCheckDistance + 0.1f, groundMask);
        
        // Визуализация в редакторе
        Debug.DrawRay(rayStart, Vector3.down * (groundCheckDistance + 0.1f), isGrounded ? Color.green : Color.red);
    }
    
    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    IEnumerator CameraCollisionCheck(Transform cameraTransform)
    {
        while (true)
        {
            if (!isFirstPerson)
            {
                HandleThirdPersonCameraCollision();
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    // Методы для внешнего доступа
    public bool IsFirstPerson() => isFirstPerson;
    public bool IsGrounded() => isGrounded;
    public bool IsSprinting() => isSprinting;
    
    void OnDrawGizmosSelected()
    {
        // Визуализация в редакторе
        if (Application.isPlaying)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDistance, 0.1f);
        }
    }
}