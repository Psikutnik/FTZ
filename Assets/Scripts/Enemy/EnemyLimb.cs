using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLimb : MonoBehaviour
{
    public float health = 1f;
    public float damageMultiplayer = 1f;
    public EnemyRagdoll EnemyRagdoll;
    public bool isDead = false;
    EnemySound OnLimbAudio;
    public EnemySound OnEntityAudio;

    private ParticleSystem particle;


    public void Start()
    {
        OnLimbAudio = GetComponent<EnemySound>();
        particle = GetComponent<ParticleSystem>();
    }
    public void TakeDamage(float amount)
    {

        //All limbs hit
        PlayParticle();

        if (OnLimbAudio != null && isDead == true)
        {
            //audio.Play();
            OnLimbAudio.PlayRandomSound();
        }
        if(OnEntityAudio != null && isDead == false)
        {
            
            OnEntityAudio.PlayRandomSound();
        }

        if (gameObject.GetComponent<ParticleSystem>() != null)
        {
            gameObject.GetComponent<ParticleSystem>().Play();
        }

        //Specific limb hit
        if (isDead == false)
        {           
            Rigidbody rb = gameObject.GetComponent<Rigidbody>();
            rb.isKinematic = false;

                //GetComponent<ParticleSystem>().Play();               
                //gameObject.GetComponent<AudioSource>().Play();
                EnemyRagdoll.TakeDamage(amount * damageMultiplayer);
                //Destroy(gameObject);               


        }

    }
    private void PlayParticle()
    {
        if (particle != null)
        {
            particle.Play();
        }
    }



}
