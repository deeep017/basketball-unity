using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class diffPanelControll : MonoBehaviour
{

    public GameManager gameManager;
    public Text diffText;
    private void Start()
    {
        
    }

    public void LeftButton()
    {
        gameManager.difficultylevel -= 1;
        Debug.Log(gameManager.difficultylevel);
        UpdateText();
       
    }

    public void RightButton()
    {
        gameManager.difficultylevel += 1;
        UpdateText();
        Debug.Log(gameManager.difficultylevel);
    }

    public void UpdateText()
    {
        diffText.text = gameManager.difficultylevel.ToString();
    }
}
