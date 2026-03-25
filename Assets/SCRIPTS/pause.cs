using  UnityEngine;

public class PlayPause : MonoBehaviour
{
    bool pause = false;

    private void Start()
    {
        // PLAY
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // TOGGLE // INVERSER VALEUR D'UN BOOLEAN
            pause = !pause;

            if (pause == true)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }

        }

    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }
}
