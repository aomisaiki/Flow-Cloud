using System;
using UnityEngine;
using TMPro;

public class Clock : MonoBehaviour
{
    private DateTime now;
    [SerializeField] private TMP_Text clock;

    void Update()
    {
        now = DateTime.Now;
        clock.text = now.ToString("HH:mm");
    }
}
