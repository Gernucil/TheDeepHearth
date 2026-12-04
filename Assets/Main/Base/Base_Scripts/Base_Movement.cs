using UnityEngine;
using UnityEngine.InputSystem;

public class Base_Movement : MonoBehaviour
{
    public float mouseX, mouseY;
    public float mouseSensivity;
    public float PlayerSpeed;
    public float SprintSpeed;
    public Camera mainCamera;
    public Rigidbody rb;
    private Mouse Mouse;
    private Transform cameraTransform;
    private float cameraYaw;
    private float cameraPitch;
    private void Start()
    {
        InitializeComponent();
        CameraAnglesInitialize();

    }
    private void Update()
    {
        
    }
    private void FixedUpdate()
    {
        
    }
    private void CameraAnglesInitialize()
    {
        // Инициализируем углы камеры
        cameraYaw = cameraTransform.eulerAngles.y;
        cameraPitch = cameraTransform.eulerAngles.x;
    }
    //Инициализируем компоненты 
    private void InitializeComponent()
    {
        mainCamera = GetComponentInChildren<Camera>();
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
        mainCamera = Camera.main;
        cameraTransform = mainCamera.transform;
        
    }
}
