using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    /* Functions[]:
     * 
     * 0: Linear
     * 
     * 1: Quadratic
     * 
     * 2: Sine
     * 
     * 
     * 
     */
    [SerializeField] double speed = 2;
    [SerializeField] double fx = 0;
    [SerializeField] double fy = 0;
    [SerializeField] double a = 1;
    [SerializeField] double b = 1;
    [SerializeField] GameManager gameManager;
    bool[] functions = new bool[3];
    Vector3 currentOrgin;
    double nextX;
    public bool running = false;
    public int numberOfEquasions = 0;
    public int currentEquation = 0;

    // Start is called before the first frame update
    void Start()
    {
        //sets orgin to the current position at start
        functions[0] = true;
        currentOrgin = transform.position;
        nextX = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (running)
        {
            if(nextX > transform.position.x)
            {
                fx += speed * Time.deltaTime;
                fy = calculatefy(fx);

                Vector3 newPos = new Vector3((float)fx, (float)fy, 0);

                transform.position = currentOrgin + newPos;
            }
            else
            {
                running = false;
                nextX = transform.position.x - 1;
            }
        }
    }

    double calculatefy (double fx)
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
        if(functions[2])
        {
            return a * Math.Sin(b * fx);
        }

        return 0;
    }
    public void changeFunction(int num)
    {
        setFunction(num);
        setOrgin();
    }
    public void MoveCheck()
    {
        if(nextX > transform.position.x)
        {
            running = true;
            numberOfEquasions++;
        }
    }

    void moveToOrigin()
    {
        running = false;
        transform.position = currentOrgin;
    }
    void setFunction(int num)
    {
        for(int i = 0; i < functions.Length; i++)
        {
            if(i == num)
            {
                functions[i] = true;
            }
            else
            {
                functions[i] = false;
            }
        }
    }
    public void setA(double newA)
    {
        a = newA;
        setOrgin();
    }
    public void setB(double newB)
    {
        b = newB;
        setOrgin();
    }
    public void setNextX(double newX)
    {
        nextX = newX;
    }

    public double getA()
    {
        return a;
    }
    public double getB()
    {
        return b;
    }
    public double getNextX()
    {
        return nextX;
    }
    void setOrgin()
    {
        currentOrgin = transform.position;
        fx = 0;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Hit");
        if (collision.gameObject.tag.Equals("Obstacle"))
        {
            Debug.Log("Dead :(");
            moveToOrigin();
            //gameManager.GameOver();
        }
        if (collision.gameObject.tag.Equals("Goal"))
        {
            Debug.Log("Win :3");
            gameManager.Win();
        }
    }
}
