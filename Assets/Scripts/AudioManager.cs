using UnityEngine.Audio;
using System;
using UnityEngine;


public class AudioManager : MonoBehaviour
{
    
    public Sound[] sounds;


    public void Awake()
    {



        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.outputAudioMixerGroup = s.group;

        }
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;

        s.source.Play();

    }
    public void StopPlaying(string sound)
    {
        Sound s = Array.Find(sounds, item => item.name == sound);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        s.source.volume = 0;
        s.source.pitch = 0;

        s.source.Stop();
    }
    public void PodGłos(string cos)
    {
        Sound s = Array.Find(sounds, item => item.name == cos);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        Debug.Log("yooyoyoyoyoy");
        s.source.volume = s.source.volume + 0.004f;

    }
    public void NiżGłos(string cos)
    {
        Sound s = Array.Find(sounds, item => item.name == cos);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }
        s.source.volume = s.source.volume - 0.0025f;
    }

}