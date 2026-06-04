using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrassFullAnimation : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] List<GameObject> gameObjects;

    void Start()
    {
        for (int i = 0; i < transform.childCount; i++) 
        {
            gameObjects.Add(transform.GetChild(i).gameObject);
        }

        gameObjects.Sort((x, y) => x.transform.position.y.CompareTo(y.transform.position.y));

        int j = -5;

        foreach (GameObject gameObject in gameObjects) 
        {
            gameObject.GetComponent<GrassLineBehavior>().UpdateLayer(j);
            j--;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.G))
        {
            foreach (GameObject gameObject in gameObjects)
            {
                gameObject.GetComponent<GrassLineBehavior>().ButtonPress();
            }
        }
    }
}
