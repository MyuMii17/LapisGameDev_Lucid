using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.TextCore;
[Serializable]
public enum ObjectType{
    Interact,
    Push,
    pull,
    Particle,
    Animation    
}
[Serializable]
public class CameraPosition
{
    public Transform Position;
    public float Speed;
    public float Smooth;
    public bool CanMove;
    public Transform NextPosition;
}

[Serializable]
public class CameraComponent
{
    public CinemachineCamera Camera;
    public CinemachineConfiner3D CameraRange;
    public CinemachineOrbitalFollow CameraFollow;
    public CinemachineRotationComposer CameraRotation;
    public ClampCameraRotation ClampRotation;
    public CinemachineBasicMultiChannelPerlin CameraNoise;
}

[Serializable]
public class PushRay
{
    public IInteractable CurrentInteractable;
    public bool IsSetDirection;
    public int HitCount;
    public int PushCount;
    public int PushLayer;
    public bool IsActive;
    public int ObjectLayer;
    public float PushRayRange;
    public Vector3 PushRayDirection;
    public List<Transform> PushRayOrigins;
    public void GetLayer()
    {
        PushLayer = LayerMask.GetMask("Push");
        ObjectLayer = LayerMask.GetMask("Object");
    }

    public void OnInteract(GameObject player)
    {
        CurrentInteractable.GetInteract(player);
    }
}

[Serializable]
public class ClimbRay
{
    public IInteractable CurrentInteractable;
    public int HitCount;
    public int ClimbCount;
    public int ClimbLayer;
    public bool IsActive;
    public int ObjectLayer;
    public float ClimbRayRange;
    public Vector3 ClimbRayDirection;
    public List<Transform> ClimbRayOrigins;
    public void GetLayer()
    {
        ClimbLayer = LayerMask.GetMask("Climb");
        ObjectLayer = LayerMask.GetMask("Object");
    }

    public void OnInteract(GameObject player)
    {
        CurrentInteractable.GetInteract(player);
    }
}

[Serializable]
public class Movement
{
    [Header("Movement Setting")]
    public Vector3 MoveDirection;
    public float MovePower;
    public float WalkSpeed;
    public float RunMultiplier;
    public float SlideMultiplier;
    public float TotalJumpPower;
    public float JumpPower;
    public float WallJumpMultiplier;

    [Header("Rotation Setting")]
    public float RotationSpeed;
    public float RotationSmoothSpeed;

    [Header("Crouch Setting")]
    public float CurruntCrouchSizeY;
    public float CrouchSizeModifier;

    [Header("State Setting")]
    public bool IsWalking;
    public bool CanMove;
    public bool IsRunning;
    public bool IsJumping;
    public bool IsWalljump;
    public bool CanJump;
    public bool IsCrouching;
    public bool OnSlide;
    public bool CanSlide;
    public bool IsSliding;
    public bool IsGrounded;
}

[Serializable]
public class PushInteract
{
    public bool IsHold;
    public bool CanHold;
    public bool IsInvert;
    public bool IsAtLimit;
    public Vector3 PushDirection;
    public float RayRange;
    public float RayHeight;

    public bool IsPull;
    public float PullTime;
    public float PullInterval;
}
[Serializable]
public class PullObject
{
    public bool CanPullOnly;
    public bool IsEndPull;
    public bool CanResetPull;
    public float PullInterval;
}

[Serializable]
public class ClimbInteract
{
    public bool IsHold;
    public bool CanHold;
    public bool IsUp;
    public Vector3 WallDirection;
    public float RayRange;
    public float RayHeight;
}

[Serializable]
public class PickInteract
{
    public bool IsHold;
    public bool CanHold;
}

[Serializable]
public class ObjectInteract
{
    public bool IsHold;
    public bool CanHold;
}

[System.Serializable]
public class ItemSlots
{
    // [SerializeReference]
    // public ItemData item;
    public GameObject self;
    public Sprite sprite;
    public int count;
    public int maxStack;
}

[System.Serializable]
public class ItemCondition
{
    public bool CanIteract;
    public bool HasCondition;
    public bool CanDetect;
    public bool IsAdd;
    // public ItemData Item;
    public int Count;
    public int MaxStack;
    public float CircleRadius;
}

[System.Serializable]
public class CutsceneSetting
{
    public bool HasCutscene;
    public int CutsceneNumber;
}

[Serializable]
public class CheckPointObject
{
    public GameObject _Object;
    public Transform StartPoition;
    public bool isResetPosition;
    public bool isResetPush;

    public void GetStartPosition()
    {
        StartPoition.position = _Object.transform.position;
    }
    public void ResetPushObject()
    {
        PushObject pushObject = _Object.GetComponentInChildren<PushObject>();
        pushObject.pull.IsEndPull = false;
    }
}