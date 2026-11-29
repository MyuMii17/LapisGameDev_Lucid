using Unity.Cinemachine;
using UnityEngine;

public class ClampCameraRotation : CinemachineExtension
{
    [Header("Rotation Range")]
    public Vector2 pitchRange = new Vector2(-30,30); //ก้ม, เงย
    public Vector2 yawRange = new Vector2(-30,30); //ซ้าย, ขวา
    protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage == CinemachineCore.Stage.Aim)
        {
            Vector3 euler = state.RawOrientation.eulerAngles;
            float x = euler.x > 180f ? euler.x - 360f : euler.x;
            float y = euler.y > 180f ? euler.y - 360f : euler.y;

            x = Mathf.Clamp(x, pitchRange.x, pitchRange.y);
            y = Mathf.Clamp(y, yawRange.x, yawRange.y);

            state.RawOrientation = Quaternion.Euler(x, y, euler.z);
        }
    }
}
