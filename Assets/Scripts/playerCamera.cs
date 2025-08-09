using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerCamera : MonoBehaviour
{
    //GameObject variable that allows to link the camera to the player.
    public GameObject playerObject;

    // Update is called once per frame
    void LateUpdate()
    {
        //Registers current position of the player
        transform.position = playerObject.transform.position;
    }
}
