using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{   

    public float lookRadius = 10f;
    NavMeshAgent agent;
    Transform target;

    //Attack
    private float attackCooldown = 0f;
    bool isDamaged = false;

    //Attack with point
    public Animator anim;
    public Transform attackPoint;
    public float damage = 1f;
    public float attackRange = 0.5f;
    public float walkingSpeedWhenAttack = 0.5f;
    public LayerMask playerLayer;
    bool alreadyAttack = false;


    void Start()
    {
        target = PlayerManager.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()

    {       

        if (alreadyAttack == false)
        {

            anim.SetBool("IsAttack", false);
        }

        float distance = Vector3.Distance(target.position, transform.position);

        if (distance <= lookRadius)
        {
            agent.SetDestination(target.position);            

            if (distance <= agent.stoppingDistance +0.5f)
            {
                FaceTarget();
                Attack();
            }

        }
    }


    void Attack()
    {
        if (  alreadyAttack == false)
        {
            //target.GetComponent<Health>().TakeDamage(damage);
            alreadyAttack = true;
            anim.SetBool("IsAttack", true);
            agent.speed = walkingSpeedWhenAttack;
            Invoke("AntiAttack", 2.175f);

        }
        
        if(isDamaged == false)
        {
            Collider[] hitPlayer = Physics.OverlapSphere(attackPoint.position, attackRange, playerLayer);

            foreach (Collider player in hitPlayer)
            {
                //Debug.Log("We hit YEAH");
                target.GetComponent<Health>().TakeDamage(damage);
                Invoke("AntiAttack", 2);
                isDamaged = true;
            }
           
        }

    }

    void AntiAttack()
    {
        alreadyAttack = false;
        isDamaged = false;
        agent.speed = 6;
    }

    void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, lookRadius);
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }



}

