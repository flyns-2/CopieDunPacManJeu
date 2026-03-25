using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void ChargerUneScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void ChargerLeNiveauSuivant()
    {
        // LE BUILD INDEX DU NIVEAU SUIVANTE
        int buildIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // ON CHARGE LE NIVEAU SUIVANT
        SceneManager.LoadScene(buildIndex);
    }

    public void QuitApp()
    {
        Debug.Log("QUITTER APP");
        Application.Quit();
    }
}
