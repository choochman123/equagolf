using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] GameObject winScreen;
    [SerializeField] PlayerMovement scr;
    [SerializeField] UpdateScreen update;
    [SerializeField] GameObject ui;
    [SerializeField] GameObject menu;
    bool menuOpen = false;

    // Start is called before the first frame update

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ActivateMenu(); 
        }
    }

    public void ActivateMenu()
    {
        if (!menuOpen)
        {
            Time.timeScale = 0;
            ui.SetActive(false);
            menu.SetActive(true);
            menuOpen = true;

        }
        else
        {
            Time.timeScale = 1;
            ui.SetActive(true);
            menu.SetActive(false);
            menuOpen = false;
        }
    }

    public void resetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void NextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void GameOver()
    {
        gameOverScreen.SetActive(true);
    }
    public void Win()
    {
        ScoringSave.scoreArray[ScoringSave.currentHole] = scr.numberOfEquasions;
        int compareToPar = scr.numberOfEquasions - ScoringSave.parArray[ScoringSave.currentHole];
        ScoringSave.currentHole++;
        string term;

        if (scr.numberOfEquasions == 1)
        {
            term = "Hole in One!";
        }
        else
        {
            if (compareToPar < -1)
            {
                term = "Eagle";
                compareToPar = (compareToPar + 2) * -1;
                term = ScoringSave.termPrefixesArray[compareToPar] + " " + term;
            }
            else if (compareToPar > 0)
            {
                term = "Bogey";
                compareToPar = (compareToPar - 1);
                term = ScoringSave.termPrefixesArray[compareToPar] + " " + term;
            }
            else if (compareToPar == -1)
            {
                term = "Birdie";
            }
            else
            {
                term = "Par";
            }
        }

        Debug.Log(term);

        string printOut = "";
        for(int i = 0; i < ScoringSave.scoreArray.Length; i++)
        {
            printOut += i + ": " + ScoringSave.scoreArray[i] + " | ";
        }

        Debug.Log(printOut);

        winScreen.SetActive(true);
        update.InsertScores();
    }
}
