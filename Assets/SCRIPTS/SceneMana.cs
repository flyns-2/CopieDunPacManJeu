using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.AI;



public class SceneMana : MonoBehaviour
{
    [SerializeField]
    private NavMeshSurface espace;

    [SerializeField]
    private Transform objectToRotate;

    [SerializeField]
    private NavMeshObstacle test;
    // Update is called once per frame
    void Update()
    {
        objectToRotate.localRotation = Quaternion.Euler(new Vector3(0, 15 * Time.deltaTime, 0) + objectToRotate.localRotation.eulerAngles);
     
        espace.BuildNavMesh();
        
    }
}
