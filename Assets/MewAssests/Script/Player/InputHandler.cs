using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    //private ICommand moveCommand; Interesting Idea
    public PullObject pullObject;
    private GameManager gameManager;
    private PlayerController playerController;
    private PlayerPush playerPush;
    private PlayerClimb playerClimb;
    private PlayerPick playerPick;
    private PlayerInteract playerInteract;
    private InputAction moveAction;
    private InputAction pushAction;
    private InputAction runAction;
    private InputAction jumpAction;
    private InputAction interactAction;
    private InputAction crouchAction;
    private InputAction menuAction;
    public Transform crouchRayPosition;

    public PushRay pushRay;
    public ClimbRay climbRay;
    public float rayRange;
    public int objectLayer;
    public bool isCrouchHit;
    // public bool isWallHit;
    // public float wallRayDistance;
    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerPush = GetComponentInChildren<PlayerPush>();
        playerClimb = GetComponentInChildren<PlayerClimb>();
        playerPick = GetComponentInChildren<PlayerPick>();
        playerInteract = GetComponentInChildren<PlayerInteract>();
        objectLayer = LayerMask.GetMask("Object");

        pushRay.GetLayer();
        climbRay.GetLayer();
    }

    void Start()
    {
        // moveCommand = new MoveCommand(playerController); Interesting Idea

        moveAction = InputSystem.actions.FindAction("Move");
        runAction = InputSystem.actions.FindAction("Run");
        jumpAction = InputSystem.actions.FindAction("Jump");
        interactAction = InputSystem.actions.FindAction("Interact");
        crouchAction = InputSystem.actions.FindAction("Crouch");
        menuAction = InputSystem.actions.FindAction("Menu");
        pushAction = InputSystem.actions.FindAction("Push");

        gameManager = GameManager.GetInstace();
    }

    void Update()
    {
        if(gameManager.isOnCheckpoint || gameManager.isGameOver) return;
        // Vector3 position1 = transform.position;
        // position1.y += playerController.push.RayHeight;
        // Debug.DrawRay(position1 , playerController.move.MoveDirection * playerController.climb.RayRange , Color.red);

        //Push Ray
        if (!climbRay.IsActive && !playerPick.isInteract)
        {
            if (!pushRay.IsActive)
            {
                pushRay.PushRayDirection = playerController.move.MoveDirection;
            }
            pushRay.HitCount = 0;
            
            foreach(Transform origin in pushRay.PushRayOrigins)
            {
                if(Physics.Raycast(origin.position, pushRay.PushRayDirection, out RaycastHit pushHit, pushRay.PushRayRange, pushRay.PushLayer))
                {
                    pushRay.HitCount ++;
                    Debug.DrawRay(origin.position, pushRay.PushRayDirection * pushRay.PushRayRange, Color.green);

                    playerController.push.IsHold = pushAction.IsPressed();
                    pushRay.CurrentInteractable = pushHit.collider.gameObject.GetComponent<IInteractable>();

                    if (pushAction.IsPressed() && pushRay.CurrentInteractable != null)
                    {
                        pushRay.IsActive = true;
                        if(Physics.Raycast(origin.position, pushRay.PushRayDirection, out RaycastHit objectHit, pushRay.PushRayRange, pushRay.ObjectLayer))
                        {
                            Vector3 pushDirection = -objectHit.normal;
                            pushDirection.y = 0f;

                            float directionX = Mathf.Abs(pushDirection.x);
                            float directionZ = Mathf.Abs(pushDirection.z);

                            if (directionX > directionZ)
                            {
                                pushDirection = new Vector3(Mathf.Sign(pushDirection.x), 0, 0);
                            }
                            else
                            {
                                pushDirection = new Vector3(0, 0, Mathf.Sign(pushDirection.z));
                            }
                            if (!pushRay.IsSetDirection)
                            {
                                playerController.move.MoveDirection = pushDirection;
                                playerController.push.PushDirection = pushDirection;
                            }
                            pushRay.PushRayDirection = playerController.push.PushDirection;

                            transform.rotation = Quaternion.LookRotation(pushDirection);
                        }
                        pushRay.OnInteract(gameObject);
                    }
                    else if(!pushAction.IsPressed() && pushRay.IsActive)
                    {
                        pushRay.IsActive = false;
                        pushRay.IsSetDirection = false;
                        pushRay.OnInteract(gameObject);
                    }
                }
                else
                {
                    Debug.DrawRay(origin.position, pushRay.PushRayDirection * pushRay.PushRayRange, Color.yellow);
                }
            }
            if(pushRay.HitCount < 1 && pushRay.IsActive)
            {
                pushRay.IsActive = false;
                pushRay.IsSetDirection = false;
                if(pushRay.CurrentInteractable != null)
                {
                    playerController.push.IsHold = false;
                    pushRay.OnInteract(gameObject);
                }

                pushRay.CurrentInteractable = null;
            }
        }

        // climb Ray
        if (!pushRay.IsActive  && !playerPick.isInteract)
        {
            if (!climbRay.IsActive)
            {
                climbRay.ClimbRayDirection = playerController.move.MoveDirection;
            }
            climbRay.HitCount = 0;
            climbRay.ClimbCount = 0;
            foreach(Transform origin in climbRay.ClimbRayOrigins)
            {
                if(Physics.Raycast(origin.position, climbRay.ClimbRayDirection, out RaycastHit climbHit, climbRay.ClimbRayRange, climbRay.ClimbLayer))
                {
                    climbRay.HitCount ++;
                    Debug.DrawRay(origin.position, climbRay.ClimbRayDirection * climbRay.ClimbRayRange, Color.blue);

                    climbRay.CurrentInteractable = climbHit.collider.gameObject.GetComponent<IInteractable>();

                    if (interactAction.triggered && climbRay.CurrentInteractable != null)
                    {
                        climbRay.ClimbCount ++;
                        if(climbRay.ClimbCount == 1)
                        {
                            climbRay.IsActive = !climbRay.IsActive;
                            playerController.climb.IsHold = climbRay.IsActive;

                            if(Physics.Raycast(origin.position, climbRay.ClimbRayDirection, out RaycastHit objectHit, climbRay.ClimbRayRange, climbRay.ObjectLayer))
                            {
                                Vector3 climbDirection = -objectHit.normal;
                                climbDirection.y = 0f;

                                float directionX = Mathf.Abs(climbDirection.x);
                                float directionZ = Mathf.Abs(climbDirection.z);

                                if (directionX > directionZ)
                                {
                                    climbDirection = new Vector3(Mathf.Sign(climbDirection.x), 0, 0);
                                }
                                else
                                {
                                    climbDirection = new Vector3(0, 0, Mathf.Sign(climbDirection.z));
                                }
                                
                                playerController.move.MoveDirection = climbDirection;
                                playerController.climb.WallDirection = climbDirection;
                                climbRay.ClimbRayDirection = climbDirection;

                                transform.rotation = Quaternion.LookRotation(climbDirection);
                            }
                            climbRay.OnInteract(gameObject);
                        }
                    }
                }
                else
                {
                    Debug.DrawRay(origin.position, climbRay.ClimbRayDirection * climbRay.ClimbRayRange, Color.red);
                }
            }
            if((climbRay.HitCount < 1 && climbRay.IsActive) || playerController.move.CanJump)
            {
                climbRay.IsActive = false;
                if(climbRay.CurrentInteractable != null)
                {
                    playerController.climb.IsHold = false;
                    climbRay.OnInteract(gameObject);
                }

                climbRay.CurrentInteractable = null;
            }
        }


        if (playerController.push.IsPull)
        {
            WalkTimeWhilePull();
        }

        if (moveAction.IsPressed())
        {
            playerController.Move();
            playerController.move.IsRunning = runAction.IsPressed() && playerController.move.IsWalking && !playerController.move.IsCrouching;
            // moveCommand.Excute() Interesting Idea
        }
        else
        {
            playerController.move.IsWalking = false;
            playerController.move.IsRunning = false;
        }

        if (jumpAction.triggered && playerController.move.IsGrounded && !playerController.push.IsHold)
        {
            if(playerController.move.IsSliding) playerController.move.IsSliding = false;
            
            playerController.move.IsGrounded = false;
            playerController.move.CanJump = true;
            if (playerController.climb.IsHold)
            {
                playerController.move.IsWalljump = true;
            }
        }

        // playerController.push.IsHold = pushAction.IsPressed();
        // if ( pushAction.IsPressed() && playerPush.currentInteractable != null && playerClimb.currentInteractable == null && playerPick.currentInteractable == null && !playerController.move.IsJumping && !playerPush.target.pull.IsEndPull && !playerController.move.IsJumping && playerPush.target.canPush)
        // {
        //     Vector3 position = transform.position;
        //     position.y += playerController.push.RayHeight;

        //     Debug.DrawRay(position , playerController.move.MoveDirection * playerController.push.RayRange , Color.red);
        //     if (Physics.Raycast(position, playerController.move.MoveDirection, out RaycastHit hit, playerController.push.RayRange, objectLayer) && playerController.push.IsHold)
        //     {
        //         Vector3 pushDirection = -hit.normal;
        //         pushDirection.y = 0f;

        //         float directionX = Mathf.Abs(pushDirection.x);
        //         float directionZ = Mathf.Abs(pushDirection.z);

        //         if (directionX > directionZ)
        //         {
        //             pushDirection = new Vector3(Mathf.Sign(pushDirection.x), 0, 0);
        //         }
        //         else
        //         {
        //             pushDirection = new Vector3(0, 0, Mathf.Sign(pushDirection.z));
        //         }

        //         playerController.move.MoveDirection = pushDirection;
        //         playerController.push.PushDirection = pushDirection;

        //         transform.rotation = Quaternion.LookRotation(pushDirection);
        //     }
        //     playerPush.OnInteract();
        // }

        // if(interactAction.triggered && playerClimb.currentInteractable != null && playerClimb.climbTarget.canClimb && playerPush.currentInteractable == null && playerPick.currentInteractable == null && !playerController.move.IsGrounded)
        // {
        //     playerController.climb.IsHold = !playerController.climb.IsHold;
        //     playerController.ResetVelocity();

        //     if (playerController.climb.IsHold == true)
        //     {
        //         playerController.move.IsGrounded = true;
        //         playerController.move.IsJumping = false;
        //         playerController.move.CanJump = true;
        //         playerController.move.IsWalljump = false;

        //         Vector3 position = transform.position;
        //         position.y += playerController.climb.RayHeight;

        //         Debug.DrawRay(position , playerController.move.MoveDirection * playerController.climb.RayRange , Color.red);
        //         if (Physics.Raycast(position, playerController.move.MoveDirection, out RaycastHit hit, playerController.climb.RayRange, objectLayer) && playerController.climb.IsHold)
        //         {
        //             Vector3 wallDirection = -hit.normal;
        //             wallDirection.y = 0f;

        //             float directionX = Mathf.Abs(wallDirection.x);
        //             float directionZ = Mathf.Abs(wallDirection.z);

        //             if (directionX > directionZ)
        //             {
        //                 wallDirection = new Vector3(Mathf.Sign(wallDirection.x), 0, 0);
        //             }
        //             else
        //             {
        //                 wallDirection = new Vector3(0, 0, Mathf.Sign(wallDirection.z));
        //             }
                    
        //             playerController.move.MoveDirection = wallDirection;
        //             playerController.climb.WallDirection = wallDirection;

        //             transform.rotation = Quaternion.LookRotation(wallDirection);
        //         }
        //     }
        //     playerClimb.OnInteract();
        // }
        
        if (interactAction.triggered && playerPick.currentInteractable != null && CheckAction())
        {
            playerController.pick.IsHold = !playerController.pick.IsHold;

            playerPick.OnInteract();
        }

        if(interactAction.triggered && playerInteract.currentInteractable != null)
        {
            playerInteract.OnInteract();
        }

        if (playerController.move.IsCrouching)
        {
            isCrouchHit = Physics.Raycast(crouchRayPosition.position, Vector3.up, rayRange, objectLayer);
        }

        if (crouchAction.IsPressed())
        {
            playerController.move.IsCrouching = true;
            if(playerController.move.IsRunning && playerController.move.CanSlide) playerController.move.IsSliding = true;
        }
        else if (!crouchAction.IsPressed() && !isCrouchHit && !playerController.move.IsSliding)
        {
            playerController.move.IsCrouching = false;
        }

        if (menuAction.WasPerformedThisFrame())
        {
            gameManager.MenuUiSet();
        }
    }

    public bool CheckAction()
    {
        if(pushRay.IsActive || climbRay.IsActive) return false;
        return true;
    }

    public void WalkTimeWhilePull()
    {
        if(playerController.move.MoveDirection != playerController.push.PushDirection && playerController.move.IsWalking)
        {
            playerController.push.PullTime += Time.deltaTime;
        }
        else if(!playerController.move.IsWalking || playerController.move.MoveDirection == playerController.push.PushDirection || playerController.push.PullTime < playerController.push.PullInterval)
        {
            playerController.push.PullTime = 0f;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = isCrouchHit ? Color.red : Color.green;

        Gizmos.DrawLine(crouchRayPosition.position, crouchRayPosition.position + Vector3.up * rayRange);


    }    
}
