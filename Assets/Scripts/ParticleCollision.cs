using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleCollision : MonoBehaviour
{
    ParticleSystem particle;
    public GameObject splatPrefab;
    public Transform splatHolder;
    private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    public float SoundCapResetSpeed = 0.55f;
    public int MaxSounds = 3;
    float TimePassed;
    int soundsPlayed;

    private void Start()
    {
        particle = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        TimePassed += Time.deltaTime;
        if (TimePassed > SoundCapResetSpeed)
        {
            soundsPlayed = 0;
            TimePassed = 0;
        }
    }
    private void OnParticleCollision(GameObject other)
    {
        ParticlePhysicsExtensions.GetCollisionEvents(particle, other, collisionEvents);

        int count = collisionEvents.Count;

        for (int i = 0; i < count; i++)
        {
            GameObject bloodSplat = Instantiate(splatPrefab, collisionEvents[i].intersection + collisionEvents[i].normal * 0.001f, Quaternion.identity  , splatHolder) as GameObject;
            bloodSplat.transform.LookAt(collisionEvents[i].intersection + collisionEvents[i].normal);
            bloodSplat.transform.Rotate(new Vector3(90f, 0f, 0f));
            Destroy(bloodSplat, 5f);           

            if (soundsPlayed < MaxSounds)
            {
                FindObjectOfType<AudioManager>().Play("blood");
                soundsPlayed += 1;
            }
        }
    }
}