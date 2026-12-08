using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SocialPlatforms;

public class SliderController : MonoBehaviour
{

    [SerializeField] private Text sliderText = null;
    [SerializeField]private float maxSliderAmount = 50f;

    public DragController DragCont;
    public void slideChange(float slideChange)
    {
        sliderText.text = "PowerSensitivity :"+slideChange.ToString("0.0");   
        DragCont.forceToAdd = slideChange;
    }
}
