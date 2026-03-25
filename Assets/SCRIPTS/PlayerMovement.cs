using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log("Hello World !");
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("UPDATE");

        Debug.Log(Input.GetAxis("Horizontal"));

        // DROITE // SI JE MAINTIENS LA TOUCHE "D"
        //Move();

        MoveWithAxis();
    }



    void MoveWithKey()
    {
        //GET KEY DOWN (une seule fois)
        //GET KEY UP (une seule fois)
        //GET KEY (Tant que la touche est maintenue)


        if (Input.GetKey(KeyCode.D))
        {
            // DEPLACEMENT
            transform.Translate(1 * Time.deltaTime, 0, 0); // 1 metre par seconde

        }

        // GAUCHE // SI JE MAINTIENS LA TOUCHE "Q"
        if (Input.GetKey(KeyCode.A))
        {
            // DEPLACEMENT
            transform.Translate(-1 * Time.deltaTime, 0, 0); // 1 metre par seconde

        }


        // AVANCER // SI JE MAINTIENS LA TOUCHE "Z"
        if (Input.GetKey(KeyCode.W))
        {
            // DEPLACEMENT
            transform.Translate(0, 0, 1 * Time.deltaTime); // 1 metre par seconde

        }

        // RECULER // SI JE MAINTIENS LA TOUCHE "S"
        if (Input.GetKey(KeyCode.S))
        {
            // DEPLACEMENT
            transform.Translate(0, 0, -1 * Time.deltaTime); // 1 metre par seconde

        }
    }

    void MoveWithAxis()
    {
        float movHorizontal = Input.GetAxis("Horizontal");
        float movVertical = Input.GetAxis("Vertical");

        Vector3 movDir = new Vector3(movHorizontal, 0, movVertical);

        transform.Translate(movDir * Time.deltaTime);

    }
}
