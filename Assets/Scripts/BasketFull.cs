using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class BasketFull : MonoBehaviour
{
    public float time = 0;
    public float diffTime = 5;
    public GameManager game;
    public bool show = false;

    private void Awake()
    {
        //time = Time.time;
        game = gameObject.GetComponent<GameManager>();

    }

    private void Update()
    {
        time += Time.deltaTime;
        if (time > 10)
        {
            show = true;
        }
    }


    public void CallItUp()
    {
        game.callforWait();
    }
}
