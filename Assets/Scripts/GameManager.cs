using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public ball Ball;

    [SerializeField] GameObject[] basketOrRing;
    int i = 0;
    private int side = 0;
    int count = 0;
    Vector3 positionBasket;

    [SerializeField] private GameObject[] Storing;
    public bool scored = false;
    int numberOfBasket = 1;

    public int difficultylevel = 1;
    public float timerToShoot;
    public GOUiscript GO;

    private void Awake()
    {
       DontDestroyOnLoad(gameObject);

    }
    private void Start()
    {
        BasketSpwan();
        timerToShoot = 10 / difficultylevel;
    }
    private void Update()
    {
        if(Ball.NOTGOINGTOWORK == true)
        {
            callForEnd();
            Ball.NOTGOINGTOWORK = false;
        }

        if(count == 10)
        {
           
            GO.ONN();

        }
    }
  

    private void BasketSpwan()
    {       //1.5-3 rightside
        //-1.5-0   leftside

        
        while(count < numberOfBasket)
        {
            side = Random.Range(0, 2);
            Debug.Log(side + " = side");
            if (side == 0)
            {
                positionBasket = new Vector3(Random.Range(-1f, 0f),Random.Range(-1.5f,1.5f),0);
                Storing[count] = Instantiate(basketOrRing[side], positionBasket, Quaternion.Euler(0,0,Random.Range(-15,-35)));
                
            }
            else
            {
                positionBasket = new Vector3(Random.Range(1.5f,3f), Random.Range(-1.5f, 1.5f), 0);
                Storing[count] = Instantiate(basketOrRing[side], positionBasket, Quaternion.Euler(0, 0, Random.Range(15,35)));
            }
            Storing[count].SetActive(true);
            count++;
            
        }

    }
    public Text Count_text;
    
    public void callForEnd()
    {
        Count_text.text = count.ToString();
        Destroy(Storing[count-1]);
        numberOfBasket++;
        BasketSpwan();

    }
    public void callforWait()
    {
        Destroy(Storing[count-1]);
        numberOfBasket++;
        BasketSpwan();
    }
    //Difficulty


   /* IEnumerator BasketSpawn()
    {
        yield return wai
    }

    */
}
