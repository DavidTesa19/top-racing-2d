using UnityEngine;
using TMPro;
using System;

public class RaceManager : MonoBehaviour
{

    public TextMeshProUGUI raceTimer;
    public float raceTimerValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        raceTimerValue = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        raceTimerValue += Time.fixedDeltaTime;
        raceTimer.text = Math.Round(raceTimerValue, 2).ToString();
    }
}
