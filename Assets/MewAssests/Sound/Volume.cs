using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Volume : MonoBehaviour
{
    public Slider audioSlider;
    public List<AudioSource> audioSources = new List<AudioSource>();
    void Awake()
    {
        audioSlider.onValueChanged.AddListener(VolumeChange);
        VolumeChange(0.005f);
    }

    public void VolumeChange(float amount)
    {
        foreach(AudioSource audioSource in audioSources)
        {
            audioSource.volume = amount;
        }
    }
}
