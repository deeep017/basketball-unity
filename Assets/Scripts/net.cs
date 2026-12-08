using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class net : MonoBehaviour
{
    public bool istouch = false;

    public basket basket;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.name == "ball" && basket.isRingContact == true)
        {
            istouch = true;
            basket.isRingContact = false;
            Debug.Log("qwe");

        }
    }


    public void GrandPoint()
    {

    }


}
