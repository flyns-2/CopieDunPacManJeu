using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;




public class SceneNormal : MonoBehaviour
{
    [SerializeField]
    private NavMeshSurface t;

    [SerializeField]
    private Transform objectToUp;

    [SerializeField]
    private NavMeshObstacle test;
    // Update is called once per frame
    void Update()
    {
        objectToUp.position = Vector3.down * Mathf.Cos(Time.time * 2) * 2;

        t.BuildNavMesh();

    }
}