using UnityEngine;

public class QuitterApp : MonoBehaviour
{
    public void QuitApp()
    {
        Debug.Log("QUITTER APP");

        // FONCTIONNE UNIQUEMENT EN BUILD
        Application.Quit();
    }
}
