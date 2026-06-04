using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UpdateScreen : MonoBehaviour
{
    [SerializeField] PlayerMovement scr;
    GameObject[] equationScreens = new GameObject[3];
    GameObject buttonHolder = null;
    Button[] buttons = new Button[4];
    TextMeshPro[] inputFields = new TextMeshPro[7];
    [SerializeField] int xOffset = 200;
    [SerializeField] int yOffset = 200;
    double oldX;
    double newX;
    GameObject dupEqu;
    [SerializeField] GameObject placeholderEqu;
    [SerializeField] TMP_Text changingNum;
    [SerializeField] GameObject[] scores;
    [SerializeField] AudioSource AudioSource;
    // Start is called before the first frame update

    void Start()
    {
        equationScreens[0] = transform.GetChild(0).gameObject;
        equationScreens[1] = transform.GetChild(1).gameObject;
        equationScreens[2] = transform.GetChild(2).gameObject;
        buttonHolder = transform.GetChild(4).gameObject;
        buttons[0] = buttonHolder.transform.GetChild(0).gameObject.GetComponent<Button>();
        buttons[1] = buttonHolder.transform.GetChild(1).gameObject.GetComponent<Button>();
        buttons[2] = buttonHolder.transform.GetChild(2).gameObject.GetComponent<Button>();
        buttons[3] = buttonHolder.transform.GetChild(3).gameObject.GetComponent<Button>();
        oldX = scr.getNextX();
    }

    // Update is called once per frame
    void Update()
    {
        if (scr.running)
        {
            DisableInput();
        }
        else
        {
            EnableInput();
        }
        changingNum.text = scr.numberOfEquasions.ToString();
    }

    public void LinearPress()
    {
        setEquationScreen(0);
        scr.changeFunction(0);
        scr.currentEquation = 0;
    }
    public void QuadPress()
    {
        setEquationScreen(1);
        scr.changeFunction(1);
        scr.currentEquation = 1;
    }
    public void SinePress()
    {
        setEquationScreen(2);
        scr.changeFunction(2);
        scr.currentEquation = 2;
    }
    public void MovePress()
    { 
        scr.MoveCheck();
        AudioSource.Play(0);
        if (scr.running)
        {
            Debug.Log("playing");
            duplicateEquation();
            newX = scr.getNextX();
        }
    }
    public void onChangeA(string newA)
    {
        scr.setA(Convert.ToDouble(newA));
    }
    public void onChangeB(string newB)
    {
        scr.setB(Convert.ToDouble(newB));
    }
    public void onChangeNextX(string newX)
    {
        scr.setNextX(Convert.ToDouble(newX));
    }

    void setEquationScreen(int num)
    {
        for (int i = 0; i < equationScreens.Length; i++)
        {
            if (i == num)
            {
                equationScreens[i].SetActive(true);
            }
            else
            {
                equationScreens[i].SetActive(false);
            }
        }
    }
    void DisableInput()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }
        for (int i = 0; i < equationScreens.Length; i++)
        {
            equationScreens[i].SetActive(false);
        }
    }

    void EnableInput()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = true;
        }
    }

    void duplicateEquation()
    {
        Destroy(dupEqu);

        Vector3 pos = transform.GetChild(4).transform.position;

        Vector3 xOffsetVector = new Vector3(xOffset, yOffset, 0);

        pos += xOffsetVector;

        dupEqu = Instantiate(equationScreens[scr.currentEquation], pos, Quaternion.identity, transform);
        GameObject dupInequality = Instantiate(placeholderEqu, pos, Quaternion.identity, dupEqu.transform);

        TMP_Text equationText = dupEqu.transform.GetChild(0).GetComponent<TMP_Text>();
        TMP_Text InequalityText = dupInequality.transform.GetChild(0).GetComponent<TMP_Text>();

        if (scr.getA() != 1)
        {
            equationText.text = equationText.text.Replace("a", scr.getA().ToString());
        }
        else
        {
            equationText.text = equationText.text.Replace("a", "");
        }

        if (scr.getB() != 1)
        {
            equationText.text = equationText.text.Replace("b", scr.getB().ToString());
        }
        else
        {
            equationText.text = equationText.text.Replace("b", "");
        }

        InequalityText.text = InequalityText.text;

        int numberOfChildren = 0;

        foreach (Transform child in dupEqu.transform)
        {
            numberOfChildren++;
        }

        for(int i = 1; i < numberOfChildren; i++)
        {
            dupEqu.transform.GetChild(i).gameObject.SetActive(false);
        }

    }

    public void InsertScores()
    {
        for(int i = 0; i < scores.Length; i++)
        {
            if(ScoringSave.scoreArray[i] != 0)
            {
                scores[i].GetComponent<TMP_Text>().text = Convert.ToString(ScoringSave.scoreArray[i]);
            }
        }
    }
}
