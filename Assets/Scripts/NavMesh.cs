using System;
using UnityEngine;
using UnityEngine.AI;

public class NavMesh : MonoBehaviour
{
    public GameObject Target;
    public GameObject FaceTowardsDragon;
    private NavMeshAgent Agent;

    public bool isWalking = true;
    
    private Animator PlayerAnimation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Agent = GetComponent<NavMeshAgent>();
        PlayerAnimation = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isWalking)
        {
            Agent.destination = Target.transform.position;
        }
        else
        {
            Agent.destination = transform.position;
        }
        //Agent.SetDestination(Target.transform.position);

        Agent.transform.rotation = Quaternion.RotateTowards(Agent.transform.rotation, Quaternion.LookRotation(FaceTowardsDragon.transform.position - transform.position), Time.deltaTime * 10f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Dragon"))
        {
            isWalking = false;
            PlayerAnimation.SetTrigger("Attack");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Dragon"))
        {
            isWalking = true;
            PlayerAnimation.SetTrigger("Walk");
        }
    }
}
