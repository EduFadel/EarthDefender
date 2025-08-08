using System;
using UnityEngine;

public class soundFXController : MonoBehaviour
{
    public static soundFXController instance;
    public AudioSource soundFXObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform);

        audioSource.spatialBlend = 1;
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();

        float clipLenght = audioSource.clip.length;
        
        Destroy(audioSource.gameObject, clipLenght);
    }
}