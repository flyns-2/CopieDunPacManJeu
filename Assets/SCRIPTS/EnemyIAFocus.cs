using UnityEngine;
using UnityEngine.AI;

public class EnemyIAFocus : MonoBehaviour
{
    [Header("GAMEOBJECT REFERENCE")]
    GameObject target;
    [SerializeField] GameObject score;

    [Header("ENEMY SETTINGS")]
    [SerializeField] float pointValue = 1000;
    [SerializeField][Range(1, 3)] float startSpeed = 2;
    [SerializeField][Range(1, 3)] float slowSpeed = 1;

    NavMeshAgent agent;
    PacmanPowerUp pacmanPowerUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = PacmanSingleton.Instance.gameObject;

        Debug.Log(target.name);

        agent = GetComponent<NavMeshAgent>();
        pacmanPowerUp = target.GetComponent<PacmanPowerUp>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            // FOLLOW
            if (pacmanPowerUp.powerUP == false)
            {
                FollowPacMan();
            }

            // FLEE
            else
            {
                FleePacMan();
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        // GAME OVER
        if (other.GetComponent<PacmanPowerUp>().powerUP == false)
        {
            Debug.Log("GAME OVER");

            Destroy(target);

        }

        // POWER UP
        else
        {
            score.GetComponent<ScoreManager>().UpdateScore(pointValue);
            Destroy(gameObject);
        }

    }

    void FollowPacMan()
    {
        agent.speed = startSpeed;
        agent.SetDestination(target.transform.position);
    }

    void FleePacMan()
    {
        agent.speed = slowSpeed;

        Vector3 direction = transform.position - target.transform.position;
        Vector3 destinationPosition = direction + transform.position;

        agent.SetDestination(destinationPosition);
    }

}