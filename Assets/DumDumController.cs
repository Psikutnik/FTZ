using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DumDumController : MonoBehaviour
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

    //Dash
    public Transform carrot;
    bool isdashing;
    float startSpeed;


    void Start()
    {
        target = PlayerManager.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
        startSpeed = agent.speed;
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
            if(isdashing == false)
            {
                agent.SetDestination(target.position);
            }
            if(isdashing == true)
            {
                agent.SetDestination(carrot.position);
            }


            if (distance <= agent.stoppingDistance + 0.5f)
            {
                //FaceTarget();
                Attack();
            }
            if (distance <= agent.stoppingDistance + 1f)
            {
                anim.SetBool("IsAttack", true);
            }

        }
    }


    void Attack()
    {
        if (alreadyAttack == false)
        {
            //target.GetComponent<Health>().TakeDamage(damage);
            isdashing = true;
            alreadyAttack = true;
            agent.speed = walkingSpeedWhenAttack;
            Invoke("AntiAttack", 2.175f);

        }

        if (isDamaged == false)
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
        isdashing = false;
        alreadyAttack = false;
        isDamaged = false;
        agent.speed = startSpeed;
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
