using System.Data.Common;
using UnityEngine;

public class PushObject : InteractionObject
{
    protected PlayerPush playerPush;
    protected Rigidbody rb;
    protected Vector3 startTranform;
    private bool isDrawerPlay;
    private SoundController sound;
    public PullObject pull;
    private Animator animator;
    public Animator targetAnimator;
    public float pushPower;
    public bool isTrigger;
    public bool hasTriggerAnim;
    public string animationTriggerName;
    public float maxMass;
    public float minMass;
    public bool isReset;
    public bool isGrounded;
    public bool canPush;
    public bool hasClimb;
    public bool isInvert;
    public bool isAtLimit;
    public bool canPlay;
    private ClimbObject climbObject;
    void Awake()
    {
        rb = GetComponentInParent<Rigidbody>();
        maxMass = rb.mass;
        startTranform = transform.position;
        if (hasTriggerAnim)
        {
            animator = GetComponentInParent<Animator>();
        }
        sound = GetComponentInParent<SoundController>();
    }
    protected override void Start()
    {
        base.Start();
        
        if (hasClimb)
        {
            climbObject = gameObject.transform.parent.GetComponentInChildren<ClimbObject>();
            if(climbObject != null)
            {
                climbObject.canClimb = false;
            }
        }
    }

    void Update()
    {
        if(playerPush == null || !canPush || !pull.CanPullOnly || pull.IsEndPull) return;

        if(playerPush.isInteract == true && isGrounded && pull.CanPullOnly && playerController.push.PullTime < pull.PullInterval)
        {
            playerController.move.CanMove = false;
            playerController.push.IsPull = true;
            playerController.push.PullInterval = pull.PullInterval;
        }
        else if(!isGrounded || playerPush.isInteract == false || playerController.push.PullTime >= pull.PullInterval)
        {
            if(playerController.push.PullTime >= pull.PullInterval)
            {
                pull.IsEndPull = true;
                //runAnimation
                if (hasTriggerAnim)
                {
                    if (isTrigger)
                    {
                        animator.SetTrigger(animationTriggerName);
                        if(targetAnimator != null) targetAnimator.SetTrigger(animationTriggerName);
                    }
                    else
                    {
                        animator.SetBool(animationTriggerName, true);
                        if(targetAnimator != null) targetAnimator.SetBool(animationTriggerName, true);
                    }
                }
                if(cutscene.HasCutscene)
                {
                    cutsceneManager.PlayerCutScene(cutscene.CutsceneNumber);
                }

                if (pull.CanResetPull)
                {
                    pull.IsEndPull = false;
                }
            }
            playerController.move.MoveDirection = playerController.push.PushDirection;
            playerController.push.PullTime = 0;
            
            getInteract = false;
            playerPush.isInteract = false;
            playerController.push.IsHold = false;
            playerController.move.CanMove = true;
            playerController.push.IsPull = false; 

            playerPush = null;
            playerController = null;
        }
    }
    void FixedUpdate()
    {
        if(!canPush || pull.CanPullOnly) return;

        if(getInteract && isGrounded)
        {
            // rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
            Vector3 direction = playerController.move.MoveDirection;
            direction.y = 0;
            float totalPower = 0;
            if(direction != playerController.push.PushDirection)
            {
                totalPower = pushPower * 5;
            }
            else
            {
                totalPower = pushPower;
            }
            rb.linearVelocity = playerController.move.IsWalking? direction * totalPower : Vector3.zero;

            if (isAtLimit)
            {
                playerController.push.IsAtLimit = true;
                if((!isInvert && playerController.move.MoveDirection != playerController.push.PushDirection) || (isInvert && playerController.move.MoveDirection == playerController.push.PushDirection))
                {
                    rb.linearVelocity = Vector3.zero;
                    return;
                }
            }
            if(sound != null)
            {
                if(rb.linearVelocity != Vector3.zero && !isDrawerPlay)
                {
                    isDrawerPlay = true;
                    sound.sources[0].Play();
                }
                else if(rb.linearVelocity == Vector3.zero)
                {
                    isDrawerPlay = false;
                    sound.sources[0].Stop();
                }
            }
            if (hasClimb)
            {
                if(transform.position != startTranform)
                {
                    climbObject.canClimb = true;
                }
                else
                {
                    climbObject.canClimb = false;
                }
            }
        }
        else if(!isGrounded || (!getInteract && !isReset))
        {
            rb.linearVelocity = Vector3.zero;

            if(transform.position == startTranform && climbObject != null)
            {
                climbObject.canClimb = false;
            }

            playerController.move.MoveDirection = playerController.push.PushDirection;
            playerController.move.CanMove = true;
            playerController.push.IsAtLimit = false;
            playerController.push.IsInvert = false;

            isDrawerPlay = false;
            if(sound != null)
            {
                sound.sources[0].Stop();
            }

            rb.mass = maxMass;
            isReset = true;
        }
    }
    public override void GetInteract(GameObject interactor)
    {
        // if(!isGrounded) return;

        // player = interactor;
        // playerController = interactor.GetComponentInChildren<PlayerController>();
        // playerPush = interactor.GetComponentInChildren<PlayerPush>();
        // getInteract = playerController.push.IsHold;

        // playerPush.isInteract = getInteract;
        // playerController.push.IsInvert = isInvert;
        // isReset = false;

        // if (isInvert)
        // {
        //     Vector3 current = playerController.push.PushDirection;
        //     current = new Vector3(current.z, current.y, current.x);
        //     playerController.push.PushDirection = current;
        // }

        // if(getInteract == false || pull.CanPullOnly) return;
        // rb.mass = minMass;
        if(!isGrounded) return;
        rb.linearVelocity = Vector3.zero;
        player = interactor;
        playerController = interactor.GetComponentInChildren<PlayerController>();
        
        getInteract = playerController.push.IsHold;
        playerController.push.IsInvert = isInvert;
        isReset = false;

        playerController.move.MoveDirection = playerController.climb.WallDirection;

        if (isInvert)
        {
            Vector3 current = playerController.push.PushDirection;
            current = new Vector3(current.z, current.y, current.x);
            playerController.push.PushDirection = current;
        }

        if(getInteract == false || pull.CanPullOnly) return;
        rb.mass = minMass;

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PushInvWall"))
        {
            isAtLimit = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PushInvWall"))
        {
            isAtLimit = false;
            playerController.push.IsAtLimit = false;
            rb.linearVelocity = Vector3.zero;
        }
    }
}
