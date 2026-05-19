using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{

    public Camera fpsCam;

    public Animator anim;

    Melee melee;

    bool canMelee = true;
    bool isDefending = false;

    public string reloadSound;
    public float damage = 10f;
    public float knockbackPower = 1000f;
    public float attackTime;
    public float attackWaitTime;
    public float range;
    public float attackThickness;

    bool isSecondSound = false;

    Health playerHealth;

    // Start is called before the first frame update
    void Start()
    {
        playerHealth = PlayerManager.instance.player.GetComponent<Health>();
        melee = gameObject.GetComponent<Melee>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && canMelee == true && isDefending == false && melee.canShootMelee == true)
        {
            if(isSecondSound == false)
            {
                FindObjectOfType<AudioManager>().Play("Swosh" + 1);
                Invoke("SoundTimer1", attackWaitTime);
            }
            if(isSecondSound == true)
            {
                FindObjectOfType<AudioManager>().Play("Swosh" + 2);
                Invoke("SoundTimer2", attackWaitTime);
            }

            Invoke("Attack", attackTime);
            anim.SetBool("IsShooting", true);
            Invoke("MeleeTimer", attackWaitTime);
            canMelee = false;
        }
        else
        {
            anim.SetBool("IsShooting", false);
        }
        //Alt
        if (Input.GetButton("Fire2"))
        {
            playerHealth.armor = 0.5f;
            isDefending = true;
            anim.SetBool("IsDefending", true);
        }
        else
        {
            playerHealth.armor = playerHealth.initialArmor;
            isDefending = false;
            anim.SetBool("IsDefending", false);
        }




        if (Input.GetKeyDown("r"))
        {
            FindObjectOfType<AudioManager>().Play(reloadSound);
            anim.SetBool("IsInspecting", true);
            canMelee = false;
        }
        else
        {
            anim.SetBool("IsInspecting", false);
            canMelee = true;
        }

        //IsWAlking
        {
            if ((Input.GetKey("w") || Input.GetKey("s") || Input.GetKey("a") || Input.GetKey("d")) && !Input.GetButtonDown("Fire1") && !Input.GetButton("Fire2"))
            {
                anim.SetBool("IsWalking", true);
                anim.SetFloat("Blend", 1f, .1f, Time.deltaTime);
               

            }
            else
            {
                anim.SetBool("IsWalking", false);
                anim.SetFloat("Blend", 0.01f, .1f, Time.deltaTime);
            }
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

  public void SoundTimer1()
    {
        isSecondSound = true;
    }
  public void SoundTimer2()
    {
        isSecondSound = false;
    }
}
