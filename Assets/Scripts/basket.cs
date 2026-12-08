using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class basket : MonoBehaviour
{
    public bool isRingContact  = false;


    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.name == "ball")
        {
            isRingContact = true;
            Debug.Log("bjfn");
        }
    }
}
