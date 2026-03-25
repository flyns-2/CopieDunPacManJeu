using UnityEngine;
using System.Collections;
public class test : MonoBehaviour
{
    public int Speed = 6;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.eulerAngles = Vector3.up * 0;
            transform.Translate(transform.TransformDirection(Vector3.forward) * Input.GetAxisRaw("Vertical") * Speed * Time.deltaTime);
        }else if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.eulerAngles = Vector3.up * 180;
            transform.Translate(transform.TransformDirection(Vector3.forward) * Input.GetAxisRaw("Vertical") * Speed * Time.deltaTime);
        
        }else if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.eulerAngles = Vector3.up * -90;
            transform.Translate(transform.TransformDirection(-Vector3.right) * Input.GetAxisRaw("Horizontal") * Speed * Time.deltaTime);
        }else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.eulerAngles = Vector3.up * 90;
            transform.Translate(transform.TransformDirection(-Vector3.right) * Input.GetAxisRaw("Horizontal") * Speed * Time.deltaTime);
        }
              

    }
}
