using UnityEngine;

public class PacmanSingleton : MonoBehaviour
{
    public static PacmanSingleton Instance;

    private void Awake()
    {
        if(Instance != null)
        {
            Debug.LogWarning("ATTENTION IL Y A PLUSIEURS DE CET OBJET DANS LA SCENE");
        }

        Instance = this;


    }

}
