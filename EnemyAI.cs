
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;
using System;

public class EnemyAiTutorial : MonoBehaviour
{

    public Transform player;

    public LayerMask whatIsGround, whatIsPlayer;

    public float health;

    //Patroling
    public Transform[] waypoints;
    public float speed = 2f;
    public float waitTime = 2f; //time waiting at any given waypoint
    public float groundCheckDis = 0.2f;
    public LayerMask groundlayer;

    private int waypointIndex = 0;
    private Rigidbody rb;
    private bool isWaiting = false;
    private bool isGrounded;

    //FOV Check
    public float radius;
    [Range(0, 360)]
    public float angle;

    public GameObject playerRef;

    public LayerMask targetMask;
    public LayerMask obstructionMask;

    public bool canSeePlayer;

    //Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    public GameObject projectile;

    //States
    public float attackRange;
    public bool playerInAttackRange;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(FOVRoutine());
        rb = GetComponent<Rigidbody>();
        //rb.freezeRotation = true; //stops rotation
        rb.useGravity = true; //Enables the gravity
        if (waypoints.Length > 0)
        {
            StartCoroutine(Patrol());
        }
    }

    private void FixedUpdate()
    {

        // Checking if the enemy is grounded using the LayerMask
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDis, groundlayer);

        if (!isGrounded)
        {
            Vector3 adjustedVel = rb.linearVelocity;
            adjustedVel.y = 0; //prevents vertical movement
            rb.linearVelocity = adjustedVel;
        }
        //Check for sight and attack range

        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (canSeePlayer == false && !playerInAttackRange) StartCoroutine(Patrol());
        if (canSeePlayer == true && !playerInAttackRange)
        {
            ChasePlayer();
            angle = 360;
            radius = 12;
        }
        if (canSeePlayer == true && playerInAttackRange) AttackPlayer();
    }

    private IEnumerator Patrol()
    {
 
            if (waypoints.Length == 0)
                yield break;
            Transform targetWaypoint = waypoints[waypointIndex];
            Vector3 direction = (targetWaypoint.position - transform.position).normalized;

            // Move the enemy manually

            Vector3 movement = direction * speed * Time.fixedDeltaTime;
            rb.linearVelocity = Vector3.zero; // Reset velocity before applying movement
            rb.MovePosition(rb.position + movement);

            //Check for if enemy reached waypoint
            if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
            {
                if (!isWaiting)
                {
                    StartCoroutine(WaitAtWaypoint());
                }
            }
            yield return new WaitForFixedUpdate(); //wait until next fixed Update

    }

    private IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime); // Wait for the specified time
        isWaiting = false;

        // Move to the next waypoint
        waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    private IEnumerator FOVRoutine()
    {
        float delay = 0.2f;
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    private void FieldOfViewCheck()
    {
        Collider[] rangeCheck = Physics.OverlapSphere(transform.position, radius, targetMask); //This is what looks for colliders within range

        if (rangeCheck.Length != 0)
        {
            Transform target = rangeCheck[0].transform; //if need to look for multiple objects, make into a for loop, will look into later
            Vector3 directionToTarget = (target.position - transform.position).normalized; //

            //this checks if the player is within the target FOV radius
            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);
                //this will check if the player is actually in sight

                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask)) //starts the raycast at the enemy's position, aimed to the player,
                                                                                                                //limit the distance to between the target, and stop it if any obstructions are in the way
                {
                    canSeePlayer = true;
                }

                else
                    canSeePlayer = false;
            }
            else
                canSeePlayer = false;

        }
        else if (canSeePlayer)
            canSeePlayer = false;
    }


    private void ChasePlayer()
    {
        Transform targetWaypoint = playerRef.transform;
        Vector3 direction = (targetWaypoint.position - transform.position).normalized;

        // Move the enemy manually

        Vector3 movement = direction * speed * Time.fixedDeltaTime;
        rb.linearVelocity = Vector3.zero; // Reset velocity before applying movement
        rb.MovePosition(rb.position + movement);
    }

    private void AttackPlayer()
    {
        //Make sure enemy doesn't move
        Transform targetWaypoint = playerRef.transform;
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            ///Attack code here
            Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();
            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            rb.AddForce(transform.up * 8f, ForceMode.Impulse);
            ///End of attack code

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0) Invoke(nameof(DestroyEnemy), 0.5f);
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    //private void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(transform.position, attackRange);
    //    Gizmos.color = Color.yellow;
    //    Gizmos.DrawWireSphere(transform.position, sightRange);
    //}
}

//using UnityEngine;
//using UnityEngine.AI;
//using System.Collections;

//public class EnemyAiTutorial : MonoBehaviour
//{
//    public NavMeshAgent agent;

//    public Transform player;

//    public LayerMask whatIsGround, whatIsPlayer;

//    public float health;

//    //Patroling
//    public Transform[] waypoints;
//    private int waypointIndex = 0;
//    public float speed = 2f;
//    private Rigidbody rb;
//    public float waitTime = 2f; //time waiting at any given waypoint
//    private bool isWaiting = false;

//    //Attacking
//    public float timeBetweenAttacks;
//    bool alreadyAttacked;
//    public GameObject projectile;

//    //States
//    public float sightRange, attackRange;
//    public bool playerInSightRange, playerInAttackRange;

//    private void Awake()
//    {
//        rb = GetComponent<Rigidbody>();
//        rb.freezeRotation = true; //stops rotation
//        player = GameObject.FindGameObjectWithTag("Player").transform;
//    }

//    private void Update()
//    {
//        //Check for sight and attack range
//        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
//        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

//        if (!playerInSightRange && !playerInAttackRange) Patroling();
//        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
//        if (playerInAttackRange && playerInSightRange) AttackPlayer();
//    }

//    private IEnumerator Patroling()
//    {
//        while (true) //infinite patrolling loop for now, will need to change this to allow for chasing
//        {
//            if (waypoints.Length == 0)
//                yield break;
//            Transform targetWaypoint = waypoints[waypointIndex];
//            Vector3 direction = (targetWaypoint.position - transform.position).normalized;

//            // Move the enemy manually

//            Vector3 movement = direction * speed * Time.fixedDeltaTime;
//            rb.linearVelocity = Vector3.zero; // Reset velocity before applying movement
//            rb.MovePosition(rb.position + movement);

//            //Check for if enemy reached waypoint
//            if (Vector3.Distance(transform.position, targetWaypoint.position) < 0.1f)
//            {
//                if (!isWaiting)
//                {
//                    StartCoroutine(WaitAtWaypoint());
//                }
//            }
//            yield return new WaitForFixedUpdate(); //wait until next fixed Update

//        }
//    }

//    private IEnumerator WaitAtWaypoint()
//    {
//        isWaiting = true;
//        yield return new WaitForSeconds(waitTime); // Wait for the specified time
//        isWaiting = false;

//        // Move to the next waypoint
//        waypointIndex = (waypointIndex + 1) % waypoints.Length;
//    }

//    private void ChasePlayer()
//    {
//        agent.SetDestination(player.position);
//    }

//    private void AttackPlayer()
//    {
//        //Make sure enemy doesn't move
//        agent.SetDestination(transform.position);

//        transform.LookAt(player);

//        if (!alreadyAttacked)
//        {
//            ///Attack code here
//            Rigidbody rb = Instantiate(projectile, transform.position, Quaternion.identity).GetComponent<Rigidbody>();
//            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
//            rb.AddForce(transform.up * 8f, ForceMode.Impulse);
//            ///End of attack code

//            alreadyAttacked = true;
//            Invoke(nameof(ResetAttack), timeBetweenAttacks);
//        }
//    }
//    private void ResetAttack()
//    {
//        alreadyAttacked = false;
//    }

//    public void TakeDamage(int damage)
//    {
//        health -= damage;

//        if (health <= 0) Invoke(nameof(DestroyEnemy), 0.5f);
//    }
//    private void DestroyEnemy()
//    {
//        Destroy(gameObject);
//    }

//    private void OnDrawGizmosSelected()
//    {
//        Gizmos.color = Color.red;
//        Gizmos.DrawWireSphere(transform.position, attackRange);
//        Gizmos.color = Color.yellow;
//        Gizmos.DrawWireSphere(transform.position, sightRange);
//    }
//}

