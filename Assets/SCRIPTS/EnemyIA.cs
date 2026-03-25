using UnityEngine;
using UnityEngine.AI;

public class EnemyIA : MonoBehaviour
{
    GameObject target;

    //[Header("GAMEOBJECT REFERENCE")]
    //[SerializeField] GameObject score;

    [Header("ENEMY SETTINGS")]
    [SerializeField] float pointValue = 1000;
    [SerializeField][Range(1, 7)] float startSpeed = 5;
    [SerializeField][Range(1, 3)] float slowSpeed = 1;
    [SerializeField] int mapSizeX = 5;
    [SerializeField] int mapSizeZ = 5;

    NavMeshAgent agent;
    PacmanPowerUp pacmanPowerUp;

    Vector3 randomDestination;

    MeshRenderer meshRenderer;

    Color startColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        startColor = meshRenderer.sharedMaterial.color;

        target = PacmanSingleton.Instance.gameObject;

        Debug.Log(target.name);

        agent = GetComponent<NavMeshAgent>();
        pacmanPowerUp = target.GetComponent<PacmanPowerUp>();

        SetRandomDestination();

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

        // DEATH BECAUSE PAC MAN POWER UP
        else
        {
            //score.GetComponent<ScoreManager>().UpdateScore(pointValue);
            ScoreManager.instance.UpdateScore(pointValue);

            // DESTROY
            //Destroy(gameObject);
            // DESACTIVATE
            //gameObject.SetActive(false);

            EnemyManager.instance.EnemyDeath(gameObject);

        }

    }

    void FollowPacMan()
    {
        agent.speed = startSpeed;
        //agent.SetDestination(target.transform.position);

        if (agent.remainingDistance < .1f)
        {
            SetRandomDestination();
        }

        // COLOR
        meshRenderer.material.color = startColor;
    }

    void FleePacMan()
    {
        agent.speed = slowSpeed;

        Vector3 direction = transform.position - target.transform.position;
        Vector3 destinationPosition = direction + transform.position;

        agent.SetDestination(destinationPosition);

        // COLOR
        meshRenderer.material.color = Color.blue;

    }

    void SetRandomDestination()
    {
        // CREER UNE POSITION ALEATOIRE
        float randomPosX = Mathf.Round(Random.Range(-mapSizeX, mapSizeX));
        float randomPosZ = Mathf.Round(Random.Range(-mapSizeZ, mapSizeZ));

        randomDestination = new Vector3(randomPosX, 0.5f, randomPosZ);

        agent.SetDestination(randomDestination);
    }
}
