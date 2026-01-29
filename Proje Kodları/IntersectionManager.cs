using UnityEngine;
using System.Collections.Generic;

public class IntersectionManager : MonoBehaviour
{
    [Header("Isik Gruplari")]
    public List<TrafficLight> northSouthLights; // Dikey Grup
    public List<TrafficLight> eastWestLights;   // Yatay Grup

    [Header("Zaman Ayari")]
    public float switchInterval = 10f;

    [Header("Baslangic Durumu")]
    public bool startNorthSouthGreen = true; // Ilk kim Yesil olsun?

    private float timer;
    private bool isNorthSouthGreen;

    void Start()
    {
        timer = switchInterval;

        // Editor'den secilen baslangic durumunu yukle
        isNorthSouthGreen = startNorthSouthGreen;

        InitializeLights(northSouthLights);
        InitializeLights(eastWestLights);

        UpdateLights();
    }

    void InitializeLights(List<TrafficLight> lights)
    {
        foreach (var light in lights)
        {
            light.controlledByManager = true;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;

        BroadcastTime();

        if (timer <= 0)
        {
            SwitchTurn();
        }
    }

    void SwitchTurn()
    {
        isNorthSouthGreen = !isNorthSouthGreen;
        timer = switchInterval;
        UpdateLights();
    }

    void UpdateLights()
    {
        if (isNorthSouthGreen)
        {
            foreach (var l in northSouthLights) l.SetGreen();
            foreach (var l in eastWestLights) l.SetRed(switchInterval);
        }
        else
        {
            foreach (var l in northSouthLights) l.SetRed(switchInterval);
            foreach (var l in eastWestLights) l.SetGreen();
        }
    }

    void BroadcastTime()
    {
        if (isNorthSouthGreen)
        {
            foreach (var l in eastWestLights) l.UpdateExternalTimer(timer);
            foreach (var l in northSouthLights) l.UpdateExternalTimer(0);
        }
        else
        {
            foreach (var l in northSouthLights) l.UpdateExternalTimer(timer);
            foreach (var l in eastWestLights) l.UpdateExternalTimer(0);
        }
    }
}