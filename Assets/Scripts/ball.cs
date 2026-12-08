using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class ball : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public GameObject swipe_line;
    public GameObject spawnPoint;
    
    private int scoringStep = 0; // Tracks how many points passed
    private bool insideScoringZone = false; // Tracks if inside scoring zone
    private void Start()
    {
        this.transform.position = spawnPoint.transform.position;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
        if (isGrounded == true)
        {

        }
    }


    public float jumpForce = 10f; // Force to apply when jumping

    private bool isGrounded = false; // Flag to track if the ball is grounded
    private int canEnter = 0;
    private bool canPass = false;


    private float timeup = 0;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "touchpad")
        {
            isGrounded = true;
            this.GetComponent<Rigidbody2D>().gravityScale = 0f;
            this.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
        }


    }

    private float ballScorePosition;
    private float timesst1 = 0;
    private float timesst2 = 0;
    // how to make an object trigger through 2 points and get scored
   
    public bool scored = false;
    public BasketFull basketFull;

    public bool NOTGOINGTOWORK = false;

    private void OnTriggerEnter2D (Collider2D collider)
    {
        if (collider.gameObject.name == "ScoringZone")
        {
            insideScoringZone = true;
            scoringStep = 0; // Reset progress
        }
        else if (insideScoringZone)
        {
            if (collider.gameObject.name == "midPoint1" && scoringStep == 0)
            {
                scoringStep = 1;
                ballScorePosition = transform.position.y; // Save the height
                Debug.Log("Passed midPoint1");
            }
            else if (collider.gameObject.name == "midPoint3" && scoringStep == 1)
            {
                scoringStep = 2;
                Debug.Log("Passed midPoint2");
            }
            else if (collider.gameObject.name == "midPoint6" && scoringStep == 2)
            {
                // Final check: ball must have moved downward
                if (transform.position.y < ballScorePosition)
                {
                    Debug.Log("Scored!");
                    scored = true;
                    NOTGOINGTOWORK = true;
                    // You can call basketFull.ScorePoint() or whatever here
                }
                ResetScoring();
            }
        }

    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.name == "ScoringZone")
        {
            // Ball left the scoring zone without completing
            ResetScoring();
            Debug.Log("Exited scoring zone, progress reset.");
        }

    }
    private void ResetScoring()
    {
        insideScoringZone = false;
        scoringStep = 0;
    }

    /*  private IEnumerator delayInsec()
    {
        yield return new WaitForSeconds(0.05f);
    }*/
    void Jump()
    {
        // Apply upward force to the ball
        this.GetComponent<Rigidbody2D>().AddForce(Vector3.up * jumpForce, (ForceMode2D)ForceMode.Impulse);
        isGrounded = false; // Set grounded flag to false

        this.GetComponent<Rigidbody2D>().gravityScale = 1f;
    }
}


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// public class ball : MonoBehaviour
// {
//     public SpriteRenderer spriteRenderer;
//     public GameObject swipe_line;
//     public GameObject spawnPoint;
//     public BasketFull basketFull; // Your basket manager

//     public float jumpForce = 10f;
//     private bool isGrounded = false;

//     private int scoringStep = 0; // Tracks how many points passed
//     private bool insideScoringZone = false; // Tracks if inside scoring zone
//     private float ballScorePosition;
//     public bool scored = false;
//     public bool NOTGOINGTOWORK = false;

//     private void Start()
//     {
//         this.transform.position = spawnPoint.transform.position;
//     }

//     private void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.W))
//         {
//             Jump();
//         }
//     }

//     void Jump()
//     {
//         this.GetComponent<Rigidbody2D>().AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
//         isGrounded = false;
//         this.GetComponent<Rigidbody2D>().gravityScale = 1f;
//     }

//     private void OnCollisionEnter2D(Collision2D collision)
//     {
//         if (collision.gameObject.name == "touchpad")
//         {
//             isGrounded = true;
//             this.GetComponent<Rigidbody2D>().gravityScale = 0f;
//             this.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
//         }
//     }

//     private void OnTriggerEnter2D(Collider2D collider)
//     {
//         if (collider.gameObject.name == "ScoringZone")
//         {
//             insideScoringZone = true;
//             scoringStep = 0; // Reset progress
//         }
//         else if (insideScoringZone)
//         {
//             if (collider.gameObject.name == "midPoint1" && scoringStep == 0)
//             {
//                 scoringStep = 1;
//                 ballScorePosition = transform.position.y; // Save the height
//                 Debug.Log("Passed midPoint1");
//             }
//             else if (collider.gameObject.name == "midPoint3" && scoringStep == 1)
//             {
//                 scoringStep = 2;
//                 Debug.Log("Passed midPoint3");
//             }
//             else if (collider.gameObject.name == "midPoint6" && scoringStep == 2)
//             {
//                 // Final check: ball must have moved downward
//                 if (transform.position.y < ballScorePosition)
//                 {
//                     Debug.Log("Scored!");
//                     scored = true;
//                     NOTGOINGTOWORK = true;
//                     // You can call basketFull.ScorePoint() or whatever here
//                 }
//                 ResetScoring();
//             }
//         }
//     }

//     private void OnTriggerExit2D(Collider2D collider)
//     {
//         if (collider.gameObject.name == "ScoringZone")
//         {
//             // Ball left the scoring zone without completing
//             ResetScoring();
//             Debug.Log("Exited scoring zone, progress reset.");
//         }
//     }

//     private void ResetScoring()
//     {
//         insideScoringZone = false;
//         scoringStep = 0;
//         scored = false;
//         NOTGOINGTOWORK = false;
//     }
// }
