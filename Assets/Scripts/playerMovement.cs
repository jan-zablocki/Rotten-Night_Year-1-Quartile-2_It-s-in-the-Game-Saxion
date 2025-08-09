using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    //Private variables to store user input
    private float horizontalInput;
    private float verticalInput;

    //Public varaible that can be changed from within Unity Editor
    public float playerSpeed = 25f;
    private Vector3 mouse_pos;
    public Transform target;
    private Vector3 object_pos;
    private float angle;

    //Update is called once per frame
    void Update()
    {   
        
        mouse_pos = Input.mousePosition;
        mouse_pos.z = -20;
        object_pos = Camera.main.WorldToScreenPoint(target.position);
        mouse_pos.x = mouse_pos.x - object_pos.x;
        mouse_pos.y = mouse_pos.y - object_pos.y;
        angle = Mathf.Atan2(mouse_pos.y, mouse_pos.x) * Mathf.Rad2Deg -90f;

        //Register if input is is active or not
        if (Input.GetButton("Horizontal") || Input.GetButton("Vertical"))
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");
        } else
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            verticalInput = Input.GetAxisRaw("Vertical");
        }

        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);
        gameObject.transform.Translate(Vector2.up * verticalInput * Time.deltaTime * playerSpeed);
        gameObject.transform.Translate(Vector2.right * horizontalInput * Time.deltaTime * playerSpeed);
        //Applies user input to the object (with accounting for different framerates)

    }

    private void FixedUpdate()
    {

    }
}
