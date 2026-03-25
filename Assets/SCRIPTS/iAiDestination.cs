using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;


public class iAiDestination : MonoBehaviour {
    [SerializeField]
    private NavMeshAgent agent;

    [SerializeField][Range(1, 7)] float startSpeed = 5;

    [SerializeField]
    private Transform target;


    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(target.position);    
    }
}
