using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySound : MonoBehaviour
{

    AudioSource randomSound;

    public AudioClip deathSound;
    public AudioClip[] audioSources;

    public bool isFirst = false;


    // Use this for initialization
    void Start()
    {

        randomSound = gameObject.GetComponent<AudioSource>();
    }


    public void PlayRandomSound()
    {
        if (isFirst == true)
        {
            Debug.Log("dzwiwkeikekeae");
            randomSound.clip = audioSources[Random.Range(0, audioSources.Length)];
            randomSound.Play();
            //CallAudio();
        }
    }

    public void PlayDeathSound()
    {
        randomSound.clip = deathSound;
        randomSound.Play();
    }

}
