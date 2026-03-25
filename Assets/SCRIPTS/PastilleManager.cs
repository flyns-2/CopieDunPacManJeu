using UnityEngine;
using System.Collections.Generic;

public class PastilleManager : MonoBehaviour
{


    [SerializeField] GameObject pastillePrefab;
    [SerializeField] int pastilleNumber;

    [Header("MAP SIZE")]
    [SerializeField] int minPosX = -5;
    [SerializeField] int maxPosX = 5;
    [SerializeField] int minPosZ = -5;
    [SerializeField] int maxPosZ = 5;

    [Header("VICTOIRE CANVAS")]
    [SerializeField] GameObject victoireCanvas;

    [Header("DEBUG // NE PAS TOUCHER")]
    [SerializeField] int pastilleCreatedNumber = 0;
    [SerializeField] int pastilleEatenNumber = 0;


    public static PastilleManager instance;

    private void Awake()
    {
        instance = this;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGridPastille();
        GeneratePastille();
    }

    void GeneratePastille()
    {
        for (int i = 0; i < pastilleNumber; i++)
        {

            // CREER UNE POSITION ALEATOIRE
            float randomPosX = Mathf.Round(Random.Range(minPosX, maxPosX));
            float randomPosZ = Mathf.Round(Random.Range(minPosZ, maxPosZ));

            Vector3 randomPosition = new Vector3(randomPosX, 0.5f, randomPosZ);


            // ON VERIFIE S'IL N'Y A PAS D'OBJET DEJA PRESENT A CETTE POSITION
            Collider[] colliders = Physics.OverlapSphere(randomPosition, 0.45f);

            // SI PAS D'OBJET EN TRIGGER
            if (colliders.Length == 0)
            {
                // ON CREE LA PASTILLE
                GameObject pastille = Instantiate(pastillePrefab, transform);

                // ON AFFECTE LA POSTION ALEATOIRE
                pastille.transform.position = randomPosition;

                // ON AUGMENTE LA VARIABLE DU NOMBRE DE PASTILLE CREE DE 1
                pastilleCreatedNumber++;

            }

        }

    }


    void GenerateGridPastille()
    {
        // POUR CHAQUE COLONNE
        for (int i = minPosX; i < maxPosX; i++)
        {
            //POUR CHAQUE LIGNE DANS MA COLONNE
            for (int j = minPosZ; j < maxPosZ; j++)
            {
                Vector3 positionToCreate = new Vector3(i, 0.5f, j);

                // ON VERIFIE S'IL N'Y A PAS D'OBJET DEJA PRESENT A CETTE POSITION
                Collider[] colliders = Physics.OverlapSphere(positionToCreate, 0.45f);

                // SI PAS D'OBJET EN TRIGGER
                if (colliders.Length == 0)
                {
                    // ON CREE LA PASTILLE
                    GameObject pastille = Instantiate(pastillePrefab, transform);

                    // ON AFFECTE LA POSTION
                    pastille.transform.position = positionToCreate;

                    // ON AUGMENTE LA VARIABLE DU NOMBRE DE PASTILLE CREE DE 1
                    pastilleCreatedNumber++;

                }

            }


        }


    }

    public void IncreasePastilleEaten()
    {
        pastilleEatenNumber++;

        // SI LE NOMBRE DE PASTILLES MANGEES CORRESPOND AU NOMBRE DE PASTILLES CREES
        if (pastilleCreatedNumber == pastilleEatenNumber)
        {
            // VICTOIRE
            victoireCanvas.SetActive(true);
        }


    }

}