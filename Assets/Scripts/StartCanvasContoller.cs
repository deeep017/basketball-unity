using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartCanvasContoller : MonoBehaviour
{
    public GameObject StartMenu;

    private void Start()
    {
        
    }
    public void StartCanvasONN()
    {
        StartMenu.SetActive(true);
    }
    public void StartCanvasOFF()
    {
        StartMenu.SetActive(false);
    }
}
