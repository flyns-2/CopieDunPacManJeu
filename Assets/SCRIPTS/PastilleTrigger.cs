using UnityEngine;
using TMPro;

public class PastilleTrigger : MonoBehaviour
{
    [SerializeField] float pointValue = 100;
    //[SerializeField] GameObject scoreText;

    private void OnTriggerEnter(Collider other) 
    {

        // AUGMENTER LE SCORE
        //scoreText.GetComponent<ScoreManager>().UpdateScore(pointValue);
        ScoreManager.instance.UpdateScore(pointValue);
        PastilleManager.instance.IncreasePastilleEaten();

        // DESTROY
        Destroy(gameObject);

    }

}
