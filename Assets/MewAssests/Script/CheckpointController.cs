using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class CheckpointController : MonoBehaviour
{
    public GameObject player;
    public Vector3 playerPosition;
    public List<PlayableDirector> scenes;
    public List<CheckPointObject> objects;
    public List<ParticleSystem> particles;
    public List<Animator> animators;
    private GameManager gameManager;
    void Awake()
    {
        if(objects.Count != 0 )
        {
            foreach(CheckPointObject checkPointObject in objects)
            {
                if(!checkPointObject.isResetPosition) continue;
                checkPointObject.GetStartPosition();
            }
        }
    }
    void Start()
    {
        gameManager = GameManager.GetInstace();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            playerPosition = player.transform.position;
            gameManager.checkpointController = this;
        }
    }

    public void OnReset()
    {
        if(player != null)
        {
            player.transform.position = playerPosition;
        }

        if(objects.Count != 0)
        {
            foreach(CheckPointObject checkPointObject in objects)
            {
                if (checkPointObject.isResetPosition)
                {
                    checkPointObject._Object.transform.position = checkPointObject.StartPoition.position;
                }
                if (checkPointObject.isResetPush)
                {
                    checkPointObject.ResetPushObject();
                }
            }
        }
        if(particles.Count != 0)
        {
            foreach(ParticleSystem particle in particles)
            {
                particle.Pause();
                particle.Clear();
            }
        }

        if(scenes.Count != 0)
        {
            foreach(PlayableDirector playableDirector in scenes)
            {
                playableDirector.Stop();
            }
        }
        if(animators.Count != 0)
        {
            foreach(Animator animator in animators)
            {
                animator.SetTrigger("Reset");
            }
        }
    }
}
