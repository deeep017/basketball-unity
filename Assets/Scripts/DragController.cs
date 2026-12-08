using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragController : MonoBehaviour
{
    public LineRenderer line;
    public Rigidbody2D body;
    public Trajectory traject;
    public ball Ball;
    public GameObject ballpoint;

    public float draglimit = 3f;
    public float forceToAdd = 5f;

    public Vector2 force;

    public Camera cam;
    private bool isDragging = false;

    Vector3 MousePosition
    {
        get
        {
            Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0f;
            return pos;
        }
    }

    private void Start()
    {
        cam = Camera.main;
        line.positionCount = 2;
        line.SetPosition(0,ballpoint.GetComponent<Transform>().position);
        line.SetPosition(1, ballpoint.GetComponent<Transform>().position);
        //line.SetPosition(1, Vector2.zero);
        line.enabled = false;
    }


    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && !isDragging)
        {
            DragStart();
        }

        if(isDragging)
        {
            Drag();
        }

        if(Input.GetMouseButtonUp(0) && isDragging)
        {
            DragEnd();
        }

    }

    private void DragEnd()
    {
        isDragging = false;
        line.enabled = false;

        Vector3 startpos = line.GetPosition(0);
        Vector3 currpos = line.GetPosition(1);

        Vector3 distance = currpos - startpos;
        Vector3 finalForce = distance * forceToAdd;

        body.AddForce(-finalForce, ForceMode2D.Impulse);
        traject.Hide();

    }

    private void DragStart()
    {
        traject.Show();

        line.enabled = true;
        isDragging = true;
        line.SetPosition(0, MousePosition);
    }

    private void Drag()
    {
        Vector3 startpos = line.GetPosition(0);
        Vector3 currpos = MousePosition;

        Vector3 distance = currpos - startpos;
        Vector3 distanceXNeg = new Vector3(-distance.x, distance.y, distance.z);
        Vector2 direction = distance.normalized;
        if(distance.magnitude <= draglimit)
        {
            line.SetPosition(1, currpos);
        }
        else
        {
            Vector3 limitvector = startpos + (distance.normalized * draglimit);
            line.SetPosition(1, limitvector);
        }
        if(distance.x > 0)
        {
            force = direction * distanceXNeg * forceToAdd;
        }
        else
            force = direction * distance* forceToAdd;


        Debug.DrawLine(startpos,-currpos);

        traject.UpdateDots(ballpoint.transform.position,force);

    }
}
