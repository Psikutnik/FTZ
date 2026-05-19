using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class EnemyRagdoll : MonoBehaviour
{

    public float health = 1f;


    public void TakeDamage(float amount)
    {
        

        health -= amount;
        if (health <= 0f)
        {
            die();
        }
    }
    public void die()
    {
        //FindObjectOfType<HitStop>().Stop(0.05f);
        //AudioSource audio = GetComponent<AudioSource>();
        EnemySound audio = GetComponent<EnemySound>();
        if (audio != null)
        {
            //audio.Play();
            audio.PlayDeathSound();
            //audio.PlayRandomSound();
        }
        EnemyController enemyController = GetComponent<EnemyController>();
        if (enemyController != null)
        {

            enemyController.enabled = false;
            enemyController.attackRange = 0f;
        }
        DumDumController dumDumController = GetComponent<DumDumController>();
        if (dumDumController != null)
        {

            dumDumController.enabled = false;
            dumDumController.attackRange = 0f;
        }

        Destroy(gameObject, 2.5f);       
        //FindObjectOfType<AudioManager>().Play("gore");
        FindObjectOfType<AudioManager>().Play("SucSound");
        FindObjectOfType<EnemyCount>().Decrese();       
        GetComponent<NavMeshAgent>().enabled = false;
        GetComponentInChildren<Animator>().enabled = false;

        Transform[] allChildren = this.transform.GetComponentsInChildren<Transform>();
        for (int i = 0; i < allChildren.Length; i++)
        {
            Debug.Log(allChildren[i].name);
            Rigidbody rb =  allChildren[i].GetComponent<Rigidbody>();          
            if (rb != null)
            {
                rb.constraints &= ~RigidbodyConstraints.FreezeAll;
            }
            EnemyLimb enemyLimb = allChildren[i].GetComponent<EnemyLimb>();
            if (enemyLimb != null)
            {
                enemyLimb.isDead = true;
            }

        }

    }


}
