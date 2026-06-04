using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ObstacleDrawing : MonoBehaviour
{
    [SerializeField] ObstacleParent scr;
    [SerializeField] GameObject parent;
    double speed;
    double fx;
    double fy;
    double a;
    double b;
    double c;
    double distance;
    bool[] functions;
    Vector3 currentOrgin;
    GameObject collision;
    [SerializeField] bool draw;
    List<Vector3> posList = new List<Vector3> ();
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] PolygonCollider2D collider;
    public List<Vector2> maskLine;
    

    // Start is called before the first frame update
    void Awake()
    {
        speed = scr.speed;
        fx = scr.fx;
        fy = scr.fy;
        a = scr.a;
        b = scr.b;
        c = scr.c;
        distance = scr.distance; 
        functions = scr.functions;
        currentOrgin = parent.transform.position;
        collision = scr.collision;
        posList.Add (currentOrgin);

        while (transform.position.x < distance && !draw)
        {
            fx += 0.01;
            fy = calculatefy(fx);

            Vector3 newPos = new Vector3((float)fx, (float)fy, 0);

            //Debug.Log("Postion: " + transform.position + "\nOrgin: " + currentOrgin);

            transform.position = currentOrgin + newPos;
            //Instantiate(collision, transform.position, Quaternion.identity);
            posList.Add (transform.position);
        }

        Vector3[] points = posList.ToArray ();
        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);
        lineRenderer.Simplify(0.005f);
        //Debug.Log(lineRenderer.GetPositions(points));
        float widthOffset = lineRenderer.endWidth / 2;

        for (int i = 0; i < lineRenderer.GetPositions(points); i++)
        {
            Vector3 v3 = lineRenderer.GetPosition(i);
            //v3 = transform.InverseTransformPoint(v3);
            maskLine.Add(v3);
        }

        List<Vector2> points2 = new List<Vector2> ();
        for(int i = 0; i < lineRenderer.GetPositions(points); i++)
        {
            Vector3 v3 = lineRenderer.GetPosition(i);
            v3 = new Vector3(v3.x, v3.y + widthOffset, v3.z);
            v3 = transform.InverseTransformPoint(v3);
            points2.Add(v3);
        }
        
        for (int i = lineRenderer.GetPositions(points)-1; i >= 0; i--)
        {
            Vector3 v3 = points2[i];
            v3 = new Vector3(v3.x, v3.y - (widthOffset * 10), v3.z);
            points2.Add(v3);
        }

        /*
        foreach (Vector2 v2 in points2)
        {
            Debug.Log(v2);
        }
        */

        //collider.pathCount = points2.Count;
        collider.SetPath(0, points2);

        //Mesh mesh = new Mesh();
        //lineRenderer.BakeMesh(mesh);
        //collider.sharedMesh = mesh;

        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (draw)
        {
            if (transform.position.x < distance)
            {

                fx += speed * Time.deltaTime;
                fy = calculatefy(fx);

                Vector3 newPos = new Vector3((float)fx, (float)fy, 0);

                transform.position = currentOrgin + newPos;
            }
        }
    }

    double calculatefy(double fx)
    {
        //Changes function based off of bool value
        if (functions[0])
        {
            return a * fx;
        }
        if (functions[1])
        {
            return a * fx * fx;
        }
        if (functions[2])
        {
            return a * Math.Sin(b * fx);
        }
        if (functions[3])
        {
            return Math.Pow(a, (fx + b)) + c;
        }
        return 0;
    }
}

