using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GrassLineBehavior : MonoBehaviour
{

    [SerializeField] List<GameObject> gameObjects;
    [SerializeField] float delayBetweenWaves = 1.0f;

    // Start is called before the first frame update
    void Awake()
    {
        for (int i = 0; i < transform.childCount; i++) 
        {
            gameObjects.Add(transform.GetChild(i).gameObject);
        }

        //List<GameObject> sortedGameOjects = gameObjects;
        gameObjects.Sort((x, y) => x.transform.position.x.CompareTo(y.transform.position.x));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ButtonPress()
    {
        StartCoroutine(WaveLine());
    }

    IEnumerator WaveLine()
    {
        foreach (var gameObject in gameObjects)
        {
            if (gameObject != null)
            {
                GrassAnimation scr = gameObject.GetComponent<GrassAnimation>();
                scr.Wave();
                yield return new WaitForSeconds(delayBetweenWaves);
                scr.ResetTrigger();
            }
            else
            {
                yield return new WaitForSeconds(delayBetweenWaves); 
            }
        }
    }

    public void UpdateLayer(int i)
    {
        //Debug.Log(gameObjects.Count);
        foreach(GameObject gameObject in gameObjects)
        {
            gameObject.GetComponent<Renderer>().sortingOrder = i;
            //Debug.Log(i);
        }
    }
}
