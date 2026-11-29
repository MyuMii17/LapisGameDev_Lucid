using System;
using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : Controller
{
    public Rigidbody rb{get; set;}
    public SoundController sound;
    private bool isWalkPlay;
    private bool isRunPlay;
    private GameManager gameManager;
    private InputAction moveAction;
    private Vector3 currentRotation;
    private CapsuleCollider collider;
    private Animator animator;
    private RaycastHit hit;
    public Movement move;
    public PushInteract push;
    public ClimbInteract climb;
    public PickInteract pick;
    public ObjectInteract interact;
    private Coroutine slideCoroutine;
    public float slideInterval;
    public float slideTime;
    private static PlayerController Instance = null;
    public static PlayerController GetInstance()
    {
        return Instance;
    }

    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);

        animator = GetComponent<Animator>();
        collider = GetComponent<CapsuleCollider>();
        move.CanMove = true;
        sound = GetComponentInChildren<SoundController>();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        move.CurruntCrouchSizeY = transform.localScale.y;

        gameManager = GameManager.GetInstace();
    }

    // Update is called once per frame
    void Update()
    {
        if(gameManager.isGameOver || gameManager.isOnCheckpoint)
        {
            sound.sources[0].Stop();
            return;
        }

        Animation();

        if (move.MoveDirection.sqrMagnitude > 0.01f && !push.IsHold && !climb.IsHold && !move.IsSliding)
        {
            Vector3 movementDirection = new Vector3(move.MoveDirection.x, 0, move.MoveDirection.z);

            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, move.RotationSpeed * move.RotationSmoothSpeed * Time.deltaTime);
        }

        if (push.IsHold)
        {
            collider.radius = 0.7f;
        }
        else if (move.IsCrouching)
        {
            collider.height = 2.7f;
            collider.radius = 1f;
            collider.center = new Vector3(collider.center.x, 1.35f, collider.center.z);
        }
        else
        {
            collider.radius = 0.75f;
            collider.height = 3.5f;
            collider.center = new Vector3(collider.center.x, 1.6f, collider.center.z);
        }

        if (move.IsSliding)
        {
            if(slideCoroutine != null) return;
            
            slideCoroutine = StartCoroutine(OnSliding());
        }
    }
    void FixedUpdate()
    {
        if(gameManager.isGameOver || gameManager.isOnCheckpoint)
        {
            sound.sources[0].Stop();
            return;
        }

        if(move.IsSliding && !move.OnSlide && move.CanMove)
        {
            move.OnSlide = true;
            move.MovePower = move.WalkSpeed * move.SlideMultiplier;

            Vector3 velocity = rb.linearVelocity;
            velocity.x = move.MovePower * move.MoveDirection.x;
            velocity.z = move.MovePower * move.MoveDirection.z;
            
            rb.linearVelocity = velocity;
        }
        if (move.IsWalking && !move.IsSliding && move.CanMove)
        {   
            if (!isWalkPlay && move.IsGrounded && !move.IsSliding)
            {
                isWalkPlay = true;
                sound.sources[0].Play();
            }
            if (move.IsRunning)
            {
                sound.sources[0].pitch = 1.25f;
            }
            else
            {
                sound.sources[0].pitch = 1;
            }
            move.MovePower = move.WalkSpeed * (push.IsHold || climb.IsHold || (move.IsCrouching && !move.IsSliding)? 0.5f : 
            (move.IsRunning? move.RunMultiplier : 1));
            Vector3 velocity = rb.linearVelocity;

            if (climb.IsHold && climb.IsUp)
            {
                velocity.x = 0;
                velocity.z = 0;
                if(move.MoveDirection.z != 0)
                {
                    velocity.y = move.MovePower * move.MoveDirection.z;
                }

                rb.linearVelocity = velocity;
            }
            else
            {
                velocity.x = move.MovePower * move.MoveDirection.x;
                velocity.z = move.MovePower * move.MoveDirection.z;
                
                rb.linearVelocity = velocity;
            }
        }
        else if(!move.IsWalking && !move.IsSliding || !move.CanMove)
        {
            isWalkPlay = false;
            sound.sources[0].Stop();
            if (climb.IsUp)
            {
                rb.linearVelocity = Vector3.zero;
            }

            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
        if (!move.IsGrounded || climb.IsHold)
        {
            isWalkPlay = false;
            sound.sources[0].Stop();
        }
        if (!move.IsJumping && !move.IsGrounded && move.CanJump && !push.IsHold)
        {
            move.IsGrounded = true;
            move.CanJump = false;
            move.IsJumping = true;
            rb.linearVelocity = Vector3.zero;
            move.TotalJumpPower =  move.JumpPower * (move.IsWalljump? move.WallJumpMultiplier : 1);
            rb.AddForce(move.TotalJumpPower * Vector3.up, ForceMode.Impulse);
        }
    }
    public void Move()
    {
        move.MoveDirection = moveAction.ReadValue<Vector3>();

        if (push.IsHold)
        {
            if(push.PushDirection.x == 1 || push.PushDirection.x == -1)
            {
                move.MoveDirection.z = 0;
                move.MoveDirection.x = Mathf.Sign(move.MoveDirection.x);
                if (push.IsPull)
                {
                    if (move.MoveDirection.x != push.PushDirection.x && move.MoveDirection.x != 0)
                    {
                        move.IsWalking = true;
                    }
                    return;
                }
                else
                {
                    if(push.IsAtLimit && ((!push.IsInvert && move.MoveDirection.x != push.PushDirection.x) || (push.IsInvert && move.MoveDirection.x == push.PushDirection.x)))
                    {
                        move.CanMove = false;
                    }
                    else if (push.IsAtLimit && ((!push.IsInvert && move.MoveDirection.x == push.PushDirection.x) || (push.IsInvert && move.MoveDirection.x != push.PushDirection.x)))
                    {
                        move.CanMove = true;
                    }

                    if (move.MoveDirection.x != 0)
                    {
                        move.IsWalking = true;
                    }
                    return;
                }
            }
            else if (push.PushDirection.z == 1 || push.PushDirection.z == -1)
            {
                move.MoveDirection.x = 0;
                move.MoveDirection.z = Mathf.Sign(move.MoveDirection.z);
                if (push.IsPull)
                {
                    if (move.MoveDirection.z != push.PushDirection.z && move.MoveDirection.z != 0)
                    {
                        move.IsWalking = true;
                    }
                    return;
                }
                else
                {
                    if(push.IsAtLimit && move.MoveDirection.z != push.PushDirection.z)
                    {
                        move.CanMove = false;
                    }
                    else if (push.IsAtLimit && move.MoveDirection.z == push.PushDirection.z)
                    {
                        move.CanMove = true;
                    }

                    if (move.MoveDirection.z != 0)
                    {
                        move.IsWalking = true;
                    }
                    return;
                }
            }
        }

        if (climb.IsHold && !climb.IsUp)
        {

            if(climb.WallDirection.x == 1 || climb.WallDirection.x == -1)
            {
                move.MoveDirection.x = 0f;
                if (move.MoveDirection.z != 0)
                {
                    move.IsWalking = true;
                }
                return;
            }
            else if(climb.WallDirection.z == 1 || climb.WallDirection.z == -1)
            {
                move.MoveDirection.z = 0f;
                if (move.MoveDirection.x != 0)
                {
                    move.IsWalking = true;
                }
                return;
            }
        }
        else if (climb.IsHold && climb.IsUp)
        {
            move.MoveDirection.x = 0f;
            if (move.MoveDirection.z != 0)
            {
                move.IsWalking = true;
            }
            return;
        }
        
        if(push.IsHold || climb.CanHold) return;
        if(move.CanMove && move.MoveDirection != Vector3.zero)
        {
            move.IsWalking = true;
        }
    }
    IEnumerator OnSliding()
    {
        move.CanSlide = false;
        
        yield return new WaitForSeconds(slideTime);
        move.IsSliding = false;
        move.OnSlide = false;

        yield return new WaitForSeconds(slideInterval);
        move.CanSlide = true;
        slideCoroutine = null;
    }

    public void StopSound()
    {
        isWalkPlay = false;
        isRunPlay = false;
        sound.sources[0].Stop();
    }
    public void ResetVelocity()
    { 
        rb.linearVelocity = Vector3.zero;
    }
    public void Animation()
    {
        animator.SetBool("IsMoving", move.IsWalking? true : false);
        animator.SetBool("IsWalking", move.IsWalking && !move.IsJumping && !push.IsHold && !climb.IsHold? true : false);
        animator.SetBool("IsRunning",  move.IsRunning && !move.IsJumping && !push.IsHold && !climb.IsHold? true : false);
        animator.SetBool("IsJumping",  move.IsJumping && !push.IsHold || !move.IsGrounded? true : false);
        animator.SetBool("IsPush",  push.IsHold? true : false);
        animator.SetBool("IsClimbing",  climb.IsHold? true : false);
        animator.SetBool("IsCrouch",  move.IsCrouching? true : false);
        animator.SetBool("IsSliding",  move.IsSliding? true : false);
    }

}
