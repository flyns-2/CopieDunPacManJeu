using UnityEngine;

public class PowerUpTrigger : MonoBehaviour
{

    private void OnTriggerEnter(Collider other) // "other" CORRESPOND A l'OBJET QUI RENTRE DANS LE TRIGGER
    {
        // POWER UP DU PAC MAN
        other.GetComponent<PacmanPowerUp>().StartPowerUp();

        Destroy(gameObject);
    }
}
