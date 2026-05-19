using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadOnPile : MonoBehaviour
{
    public float health = 1f;

    public Animator anim;    
    Rigidbody rb;

    public EnemyController AI;

    //PARENT
    Rigidbody parentRb;
    GameObject parent;
    bool haveParent;

    //CHILDREN
    Rigidbody childrenRb;
    Rigidbody secondChildrenRb;
    GameObject children;
    GameObject secondChildren;
    bool haveChildren;
    bool haveSecondChildren;

    public void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();

        // GET PARENT AND CHILD
        {
            parent = gameObject.transform.parent.gameObject;
            if (parent.GetComponent<Rigidbody>() != null)
            {
                parentRb = parent.GetComponent<Rigidbody>();
                haveParent = true;
            }
            else
            {
                haveParent = false;
            }

            if (transform.childCount > 0)
            {
                children = gameObject.transform.GetChild(0).gameObject;

                if (children.GetComponent<Rigidbody>() != null)
                {
                    childrenRb = children.GetComponent<Rigidbody>();
                    haveChildren = true;

                }
                else
                {
                    haveChildren = false;
                }
            }
            if(transform.childCount > 0 && children.transform.childCount > 0)
            {
                secondChildren  = children.transform.GetChild(0).gameObject;


                if (secondChildren.GetComponent<Rigidbody>() != null)
                {
                    secondChildrenRb = secondChildren.GetComponent<Rigidbody>();
                    haveSecondChildren = true;
                }
                else
                {
                    haveSecondChildren = false;
                }

            }

        }
    }

    public void TakeDamage(float amount)
    {
        
        health -= amount;
        if(health <= 0f)
        {
            Die();          
        }
    }
    void Die()
    {
        
        FindObjectOfType<AudioManager>().Play("gore");
        anim.SetBool("IsAlive", false);
        AI.enabled = false;
        rb.isKinematic = false;
        if(haveParent == true)
        {
            parentRb.isKinematic = false;
        }
        if (haveChildren == true)
        {
            childrenRb.isKinematic = false;
        }
        if (haveSecondChildren == true)
        {
            secondChildrenRb.isKinematic = false;
        }
        //rb.AddRelativeForce(0, 0, 200);
    }
}
