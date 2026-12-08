using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GOUiscript : MonoBehaviour
{
    //public Animator animator;
    public GameObject game;

    public void ONN()
    {
       // Time.timeScale = 0;
        game.SetActive(true);
    }
    public void OFF()
    {
        //Time.timeScale =1;
        game.SetActive(false);
    }
}
