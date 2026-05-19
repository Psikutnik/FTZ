using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Melee : MonoBehaviour
{
    bool canMelee = true;

    public bool canShootMelee = true;

    public Camera fpsCam;

    public Animator anim;

    public string sound;
    

    public float damage = 10f;
    public float knockbackPower = 1000f;
    public float attackTime;
    public float attackWaitTime;
    public float soundTime;
    public float mainWeponWaitTime;
    public float range;
    public float attackThickness;



    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("v") && canMelee == true)
        {
            Invoke("SoundPlay", soundTime);
            Invoke("Attack", attackTime);
            int randomNumber = Random.Range(1, 3);
            anim.SetFloat("MeleeAnimChance", randomNumber);
            anim.SetBool("IsMelee", true);
            Invoke("MeleeTimer", attackWaitTime);
            canMelee = false;
            canShootMelee = false;
            Invoke("CanShootTimer", mainWeponWaitTime);
        }
        else
        {
            anim.SetBool("IsMelee", false);
        }
    }


    public void Attack()
    {
        RaycastHit[] hits;
        hits = Physics.SphereCastAll(fpsCam.transform.position, attackThickness, transform.forward, Mathf.Abs(range));

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];

            EnemyLimb limb = hit.transform.GetComponent<EnemyLimb>();
            if (limb != null)
            {
                Debug.Log(limb);
                //limb.EnableRagdoll();
                limb.GetComponent<Rigidbody>().AddForce(fpsCam.transform.forward * knockbackPower);
                limb.TakeDamage(damage);
            }

        }
    }

    public void MeleeTimer()
    {
        canMelee = true;
    }

    public void CanShootTimer()
    {
        canShootMelee = true;
    }

    public void SoundPlay()
    {
        FindObjectOfType<AudioManager>().Play(sound);
    }
}
