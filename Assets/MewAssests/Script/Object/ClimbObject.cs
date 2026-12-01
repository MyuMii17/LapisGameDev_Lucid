using System;
using System.Collections;
using UnityEngine;

public class ClimbObject : InteractionObject
{
    public GameObject parent;
    private Animator animator;
    private PlayerClimb playerClimb;
    private Rigidbody playerRb;
    public bool isSetPosition;
    public bool canSetPos;
    public float rangeX;
    public float rangeY;
    public float rangeZ;
    public bool isUp;
    public bool isReadyUp;
    public bool canClimb;
    public bool hasAnimation;
    public bool isStartAnimation;
    public string animationName;
    void Awake()
    {
        canClimb = true;
        if (hasAnimation)
        {
            animator = parent.GetComponentInParent<Animator>();
        }
    }

    void Update()
    {
        if(!canClimb || !getInteract) return;

        if(getInteract && !playerController.move.IsJumping)
        {
            if (hasAnimation)
            {
                player.transform.position = new Vector3(transform.position.x - rangeX, transform.position.y - rangeY, transform.position.z - rangeZ);
                if (!isStartAnimation)
                {
                    isStartAnimation = true;
                    StartCoroutine(OnAnimation());
                }
            }
            if (!isUp)
            {
                player.transform.position = new Vector3(player.transform.position.x, transform.position.y - rangeY, player.transform.position.z);
            }
            else if(isUp && !isReadyUp)
            {
                isReadyUp = true;
                if(transform.position.y - rangeY < player.transform.position.y)
                {
                    player.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, player.transform.position.z);
                    return;
                }
                else
                {
                    player.transform.position = new Vector3(player.transform.position.x, transform.position.y - rangeY, player.transform.position.z);
                    return;
                }
            }
            playerController.move.IsGrounded = playerController.move.CanJump? false : true;
        }
        else if(!getInteract || playerController.move.IsJumping)
        {
            playerController.move.MoveDirection = playerController.climb.WallDirection;
            playerController.climb.IsHold = false;
            playerController.climb.IsUp = false;
            playerController.move.IsGrounded = false;
            playerRb.useGravity = true;

            isReadyUp = false;
            isSetPosition = false;
        }
    }
    IEnumerator OnAnimation()
    {
        animator.SetTrigger("Start");
        yield return null;
    }
    public override void GetInteract(GameObject interactor)
    {
        player = interactor;
        playerController = interactor.GetComponentInChildren<PlayerController>();
        playerRb = interactor.GetComponent<Rigidbody>();

        if (!canClimb)
        {
            playerController.climb.IsHold = false;
            return;
        }
        
        getInteract = playerController.climb.IsHold;
        playerRb.useGravity = !getInteract;
        playerController.climb.IsUp = isUp;

        if (getInteract)
        {
            playerController.move.IsJumping = false;
            playerController.move.IsWalljump = false;
        }
    }
}
