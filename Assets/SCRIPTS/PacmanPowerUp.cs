using System.Collections;
using UnityEngine;


public class PacmanPowerUp : MonoBehaviour
{
    public bool powerUP = false;

    // MEHTOD ASYNC
    //public async void StartPowerUp()
    //{
    //    powerUP = true;
    //    await Task.Delay(5000);
    //    powerUP = false;
    //}

    public void StartPowerUp()
    {
        StartCoroutine(PowerCoroutine());
    }

    IEnumerator PowerCoroutine()
    {
        powerUP = true;
        yield return new WaitForSeconds(5);
        powerUP = false;
    }

}
