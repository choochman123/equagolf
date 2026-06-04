using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrassAnimation : MonoBehaviour
{

    Animator ani;


    // Start is called before the first frame update
    void Awake()
    {
        ani = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Wave()
    {
        ani.SetTrigger("WaveTrigger");
    }
    public void ResetTrigger()
    {
        ani.ResetTrigger("WaveTrigger");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);

        if (collision.gameObject.tag.Equals("Grass"))
        {
            
        }
    }
}


