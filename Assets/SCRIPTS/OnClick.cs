using UnityEngine;

public class OnClick : MonoBehaviour
{
    [SerializeField] Color clickColor;
    [SerializeField] Color hoverColor;

    Color previousColor;
    bool isClicked = false;

    private void OnMouseDown()
    {
        Debug.Log("CLICK SUR LE CUBE");
        GetComponent<MeshRenderer>().material.color = clickColor;
        isClicked = true;  
    }

    private void OnMouseEnter()
    {
        if (isClicked == true)
        {
            return;

        }

        previousColor = GetComponent<MeshRenderer>().material.color;

        GetComponent<MeshRenderer>().material.color = hoverColor;
    }

    private void OnMouseExit()
    {
        if (isClicked == true)
        {
            return;

        }

        Debug.Log("EXIT");

        GetComponent<MeshRenderer>().material.color = previousColor;
    }
}
