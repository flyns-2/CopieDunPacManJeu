using UnityEngine;

public class PacmanMovement : MonoBehaviour
{
    Vector3 moveDirection = new Vector3(0, 0, 0);

    [SerializeField] float speed = 3.5f;
    [SerializeField] GameObject visual;

    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //ChangeDirectionWithAxis();
       // ChangeDirectionWithKey();
        rotation();

    }

    private void FixedUpdate()
    {
        Move();
        
    }



   
    // Update is called once per frame
    void rotation()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.eulerAngles = Vector3.up * 0;
            transform.Translate(transform.TransformDirection(Vector3.forward) * Input.GetAxisRaw("Vertical") * speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            transform.eulerAngles = Vector3.up * 180;
            transform.Translate(transform.TransformDirection(Vector3.forward) * Input.GetAxisRaw("Vertical") * speed * Time.deltaTime);

        }
        else if (Input.GetKey(KeyCode.A))
        {
            transform.eulerAngles = Vector3.up * -90;
            transform.Translate(transform.TransformDirection(-Vector3.right) * Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.eulerAngles = Vector3.up * 90;
            transform.Translate(transform.TransformDirection(-Vector3.right) * Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime);
        }


    }



void ChangeDirectionWithKey()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            moveDirection = new Vector3(1, 0, 0);
        }

        // GAUCHE // SI JE MAINTIENS LA TOUCHE "Q"
        if (Input.GetKeyDown(KeyCode.A))
        {
            // DEPLACEMENT
            moveDirection = new Vector3(-1, 0, 0);
        }

        // AVANCER // SI JE MAINTIENS LA TOUCHE "Z"
        if (Input.GetKeyDown(KeyCode.W))
        {
            // DEPLACEMENT
            moveDirection = new Vector3(0, 0, 1);
        }

        // RECULER // SI JE MAINTIENS LA TOUCHE "S"
        if (Input.GetKeyDown(KeyCode.S))
        {
            // DEPLACEMENT
            moveDirection = new Vector3(0, 0, -1);
        }

    }

    void ChangeDirectionWithAxis()
    {
        // DROITE
        if (Input.GetAxis("Horizontal") > 0)
        {
            
            moveDirection = new Vector3(1, 0, 0);
        }

        // GAUCHE 
        if (Input.GetAxis("Horizontal") < 0)
        {
            moveDirection = new Vector3(-1, 0, 0);
        }

        // AVANCER 
        if (Input.GetAxis("Vertical") > 0)
        {
            transform.eulerAngles = Vector3.up * 0;
            moveDirection = new Vector3(0, 0, 1);
        }

        // RECULER 
        if (Input.GetAxis("Vertical") < 0)
        {
      

            moveDirection = new Vector3(0, 0, -1);
        }
    }



    private void Move()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }
}
