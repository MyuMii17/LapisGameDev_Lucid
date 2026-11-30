using UnityEngine;
using UnityEngine.Playables;

public class FogTrigger : MonoBehaviour
{
    public GameObject fog;
    public PlayableDirector fogScene;
    private PlayerInteract playerInteract;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInteract = other.GetComponentInChildren<PlayerInteract>();
            if(playerInteract != null && !playerInteract.questCompleted)
            {
                fog.SetActive(true);
                fogScene.Play();
            }
        }
    }

}
