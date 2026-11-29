using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private static CameraManager Instance = null;
    public CameraComponent currentCamera;
    public CameraComponent nextCamera;

    public static CameraManager GetInstance()
    {
        return Instance;
    }

    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }
    public void OnChangeCamera()
    {
        if(currentCamera.Camera != null) currentCamera.Camera.Priority = 0;
        nextCamera.Camera.Priority = 10;

        currentCamera = nextCamera;
        nextCamera = null;
    }
}
