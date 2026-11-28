using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Canvas winGameCanvas;

    public static GameManager Instance;

    public int totalSquare;
    public int addSquare = 0;
    public int addCircle = 0;
    public int totalCircle = 0;
    public int totalObjects;
    public int foundObjects = 0;
    public TMP_Text counterText;
    public TMP_Text squareText;

    private void Awake()
    {

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }


    void Start()
    {
        
        UpdateCounterUI();



        if (counterText != null)
            counterText.gameObject.SetActive(true);
    }
    public void squarePotion(int amount)
    {
        addSquare += amount;
        UpdateCounterUI();

        if (addSquare == totalSquare)
        {

            if (winGameCanvas != null)
                winGameCanvas.gameObject.SetActive(true);

            if (counterText != null)
                counterText.gameObject.SetActive(false);
        }
    }
    public void squarePotionMinus(int amount)
    {
        addSquare -= amount;
        UpdateCounterUI();

        if (addSquare == totalSquare)
        {

            if (winGameCanvas != null)
                winGameCanvas.gameObject.SetActive(true);

            if (counterText != null)
                counterText.gameObject.SetActive(false);
        }
    }

    public void circlePotion(int amount)
    {
        addCircle += amount;
        UpdateCounterUI();

        if (addCircle == totalSquare)
        {

            if (winGameCanvas != null)
                winGameCanvas.gameObject.SetActive(true);

            if (counterText != null)
                counterText.gameObject.SetActive(false);
        }
    }
    public void circlePotionMinus(int amount)
    {
        addCircle -= amount;
        UpdateCounterUI();

        if (addCircle == totalCircle)
        {

            if (winGameCanvas != null)
                winGameCanvas.gameObject.SetActive(true);

            if (counterText != null)
                counterText.gameObject.SetActive(false);
        }
    }

    public void ObjectFound(int amount)
    {
        foundObjects += amount;
        UpdateCounterUI();

        if (foundObjects == totalObjects)
        {

            if (winGameCanvas != null)
                winGameCanvas.gameObject.SetActive(true);

            if (counterText != null)
                counterText.gameObject.SetActive(false);
        }
    }

    void UpdateCounterUI()
    {
        if (counterText != null)
        {
            counterText.text = $"{foundObjects}/{totalObjects} Löydetty";
        }
    }
    void UpdateSquare()
    {
        if (squareText != null)
        {
            squareText.text = $"{addSquare}/{totalSquare} Löydetty";
        }
    }
    void UpdateCircle()
    {
        if (squareText != null)
        {
            squareText.text = $"{addCircle}/{totalCircle} Löydetty";
        }
    }

}
