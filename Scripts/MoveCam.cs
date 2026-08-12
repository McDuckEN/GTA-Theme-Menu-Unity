using UnityEngine;
using System.Collections;

public class MoveCam : MonoBehaviour
{
    public float Speed = 100;
    public float RotateSpeed = 100;


    void Start ()
    {
	    
	}

    private void MoveCams()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h,0,v);
        move = transform.TransformDirection(move);
        transform.position += move * Speed * Time.deltaTime;

        float RH = 0;
        float RV = 0;

        if(Input.GetKey(KeyCode.LeftArrow))
        {
            RH -= 1;
        }
        if(Input.GetKey(KeyCode.RightArrow))
        {
            RH += 1;
        }
        if(Input.GetKey(KeyCode.UpArrow))
        {
            RV -= 1;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            RV += 1;
        }

        transform.Rotate(RV * RotateSpeed * Time.deltaTime, RH * RotateSpeed * Time.deltaTime,0);
    }
	
	void Update ()
    {
        MoveCams();
	}
}
