using Unity.Cinemachine;
using UnityEngine;

public class CameraZoneController : MonoBehaviour
{
    private CameraManager cameraManager;
    public CameraComponent _camera{get; private set;}
    public bool isActive;
    void Awake()
    {
        _camera = new CameraComponent();

        _camera.Camera = GetComponentInChildren<CinemachineCamera>();
        _camera.CameraRange = GetComponentInChildren<CinemachineConfiner3D>();
        _camera.CameraFollow = GetComponentInChildren<CinemachineOrbitalFollow>();
        _camera.CameraRotation = GetComponentInChildren<CinemachineRotationComposer>();
        _camera.ClampRotation = GetComponentInChildren<ClampCameraRotation>();
        _camera.CameraNoise = GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();

    }

    void Start()
    {
        cameraManager = CameraManager.GetInstance();
    }
    void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;

        if (!isActive)
        {
            isActive = true;
            cameraManager.nextCamera = _camera;
            cameraManager.OnChangeCamera();
        }
    }

    void Update()
    {
        if(_camera.Camera.Priority == 0) isActive = false;

    }
}
