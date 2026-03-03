using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] Transform target;
    public Transform[] patrolPoints;
    private int currentPointIndex = 0;
    NavMeshAgent agent;
    private bool hasLineOfSight = false;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;


        agent.SetDestination(patrolPoints[currentPointIndex].position);

    }

    private void Update()
    {
        if(!agent.pathPending && agent.remainingDistance < 0.1f)
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[currentPointIndex].position);
        }
        if(hasLineOfSight)
        {
            agent.SetDestination(target.position);
        }
    }

    private void FixedUpdate()
    {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, target.transform.position - transform.position);
        if(ray.collider != null)
        {
            hasLineOfSight = ray.collider.CompareTag("Player");
            if(hasLineOfSight)
            {
                Debug.DrawRay(transform.position, target.transform.position - transform.position, Color.blue);
            }
            else
            {
                Debug.DrawRay(transform.position, target.transform.position - transform.position, Color.red);
            }
        }

    }
    
    
}
