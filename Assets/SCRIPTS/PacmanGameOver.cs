using UnityEngine;

public class PacmanGameOver : MonoBehaviour
{
    [SerializeField] GameObject gameOverCanvas;

    void OnDestroy()
    {
        gameOverCanvas.SetActive(true);
    }

}
