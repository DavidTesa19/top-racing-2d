using UnityEngine;

using TMPro;
using System;
using Unity.VisualScripting;

public class LapTimer : MonoBehaviour
{
    public TextMeshProUGUI lapTimer;
    public float lapTimerValue;

    public int lapIndex;
    public int lapIndexActual;

    public bool lapTimed;

    public float lapTimeCooldown;

    float lapTimeCooldownActual;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        lapTimerValue = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (lapIndexActual == lapIndex)
        {
            lapTimerValue += Time.fixedDeltaTime;

        }

        if (lapIndexActual < lapIndex)
        {
            lapTimerValue = 0;
        }

        if (lapTimed)
        {
            lapTimeCooldownActual -= Time.fixedDeltaTime;
            if (lapTimeCooldownActual <= 0)
            {
                lapTimed = false;
                lapTimeCooldownActual = lapTimeCooldown;
            }
        }


        lapTimer.text = Math.Round(lapTimerValue, 2).ToString();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Car" && !lapTimed)
        {
            lapTimed = true;
            lapTimeCooldownActual = lapTimeCooldown;
            lapIndexActual++;
        }
    }
}

