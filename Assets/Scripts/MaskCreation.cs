using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MaskCreation : MonoBehaviour
{
    public ObstacleDrawing s1;
    public ObstacleDrawing s2;
    Vector2[] line1;
    Vector2[] line2;

    // Start is called before the first frame update
    void Start()
    {
        
        line1 = s1.maskLine.ToArray();


        /*
        foreach (Vector2 v2 in line1)
        {
            Debug.Log("List 1: " + v2);
        }
        */

        line2 = s2.maskLine.ToArray();

        /*
        foreach (Vector2 v2 in line2)
        {
            Debug.Log("List 2: " + v2);
        }
        */

        Array.Reverse(line2);

        Vector2[] combined = line1.Union(line2).ToArray();
        List<float> listOfValues = new List<float>();

        foreach(Vector2 v2 in combined)
        {
            listOfValues.Add(v2.x);
            listOfValues.Add(v2.y);
        }

        

        float max = listOfValues.Max();
        float min = listOfValues.Min();
        float absmax;

        if(MathF.Abs(max) > MathF.Abs(min))
        {
            absmax = MathF.Abs(max);
        }
        else
        {
            absmax = MathF.Abs(min);
        }

        float multiplier = absmax / 0.5f;

        for(int i = 0; i < combined.Length; i++)
        {
            combined[i] = Vector2.Scale(combined[i], new Vector2(1/multiplier, 1/multiplier));
        }

        float smp = 0.005f;
        List<Vector2> combsmp = combined.ToList();
        List<Vector2> simplifiedPoints = new List<Vector2>();
        int totalPoints = combined.Length;

        while (totalPoints > 64)
        {
            LineUtility.Simplify(combsmp, smp, simplifiedPoints);
            smp += 0.005f;
            totalPoints = simplifiedPoints.Count;
         
            /*
            if (totalPoints > 64)
            {
                simplifiedPoints.Clear();
            }
            */

    }

        if (combined.Length > 64)
        {
            combined = simplifiedPoints.ToArray();
        }

        /*
        foreach (Vector2 v2 in combined)
        {
            Debug.Log(v2);
        }
        */

        Shapes2D.Shape shape = GetComponent<Shapes2D.Shape>();
        shape.settings.polyVertices = combined;

        transform.localScale = new Vector3 (multiplier, multiplier, 1);
        transform.position = new Vector3(0,0,0);

        GetComponent<PolygonCollider2D>().SetPath(0, combined.ToList());

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag.Equals("Grass"))
        {
            Destroy(collision);
        }
    }
}
