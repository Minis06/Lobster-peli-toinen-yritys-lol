using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;
using TMPro;

public class HaamujenLasku : MonoBehaviour
{
    public static HaamujenLasku Instance;

    public TMP_Text scoreText;
    public TMP_Text scoreFinalText;


    private int score;
    private int scoreFinal;

    // Start is called before the first frame update
    void Start()
    {
        UpdateScore(0);
        UpdateFinalScore(0);
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }



    public void UpdateScore(int amount)
    {
        score += amount;


        if (scoreText)
            scoreText.text = "Pisteet: " + score;
    }

    public void UpdateFinalScore(int amount)
    {
        scoreFinal += amount;


        if (scoreFinalText)
            scoreFinalText.text = "Pisteet: " + scoreFinal;
    }

    // Update is called once per frame
    void Update()
    {

    }
}