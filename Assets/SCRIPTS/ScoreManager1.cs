using UnityEngine;
using TMPro;


public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    private void Awake()
    {
        instance = this;
    }

    float score = 0;

    TextMeshProUGUI tmpro;

    void Start()
    {
        tmpro = GetComponent<TextMeshProUGUI>();
    }

    public void UpdateScore(float pastilleAmount)
    {
        score = score + pastilleAmount;
        tmpro.text = score.ToString("00000");
    }



}