using UnityEngine;
using System.Collections.Generic;

public class TrafficManager : MonoBehaviour
{
    public GameObject npcPrefab;
    public GridManager grid;

    [Header("Giris/Cikis Noktalari (SIRALAMA ONEMLI!)")]
    // 0: BATI (West)
    // 1: DOGU (East)
    // 2: KUZEY (North)
    // 3: GUNEY (South)
    public Transform[] spawnPoints;
    public Transform[] exitPoints;

    [Header("Kavsak Ici Ara Noktalar")]
    public Transform waypointSE; // Guney Dogu
    public Transform waypointSW; // Guney Bati
    public Transform waypointNE; // Kuzey Dogu
    public Transform waypointNW; // Kuzey Bati

    [Header("Ayarlar")]
    public float spawnInterval = 3f;

    private float timer;

    void Start()
    {
        if (grid == null) grid = FindObjectOfType<GridManager>();
        timer = spawnInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnCar();
            timer = spawnInterval;
        }
    }

    void SpawnCar()
    {
        if (spawnPoints.Length == 0 || exitPoints.Length == 0) return;

        // Rastgele Giris ve Cikis Secimi
        int startIdx = Random.Range(0, spawnPoints.Length);
        int endIdx;
        do { endIdx = Random.Range(0, exitPoints.Length); } while (startIdx == endIdx);

        Transform startT = spawnPoints[startIdx];
        Transform endT = exitPoints[endIdx];

        // Rotayi Olusturmaya Basla
        List<Vector3> route = new List<Vector3>();
        route.Add(startT.position); // 1. Nokta: Baslangic

        // --- SENIN BELIRLEDIGIN KESIN KURALLAR ---

        // 1. BATIDAN DOGAN (Indeks: 0)
        if (startIdx == 0)
        {
            if (endIdx == 1) { /* Direkt Doguya: Waypoint YOK */ }
            else if (endIdx == 2) route.Add(waypointSE.position); // Kuzeye -> Guneydogu'ya ugra
            else if (endIdx == 3) route.Add(waypointSW.position); // Guneye -> Guneybati'ya ugra
        }

        // 2. DOGUDAN DOGAN (Indeks: 1)
        else if (startIdx == 1)
        {
            if (endIdx == 0) { /* Direkt Batiya: Waypoint YOK */ }
            else if (endIdx == 2) route.Add(waypointNE.position); // Kuzeye -> Kuzeydogu'ya ugra
            else if (endIdx == 3) route.Add(waypointNW.position); // Guneye -> Kuzeybati'ya ugra
        }

        // 3. KUZEYDEN DOGAN (Indeks: 2)
        else if (startIdx == 2)
        {
            if (endIdx == 3) { /* Direkt Guneye: Waypoint YOK */ }
            else if (endIdx == 1) route.Add(waypointSW.position); // Doguya -> Guneybati'ya ugra
            else if (endIdx == 0) route.Add(waypointNW.position); // Batiya -> Kuzeybati'ya ugra
        }

        // 4. GUNEYDEN DOGAN (Indeks: 3)
        else if (startIdx == 3)
        {
            if (endIdx == 2) { /* Direkt Kuzeye: Waypoint YOK */ }
            else if (endIdx == 1) route.Add(waypointSE.position); // Doguya -> Guneydogu'ya ugra
            else if (endIdx == 0) route.Add(waypointNE.position); // Batiya -> Kuzeydogu'ya ugra
        }

        // -----------------------------------------

        route.Add(endT.position); // Son Nokta: Cikis

        // Araci Yarat ve Rotayi Ver
        GameObject carObj = Instantiate(npcPrefab, startT.position, startT.rotation);
        carObj.GetComponent<Renderer>().material.color = Random.ColorHSV();

        NpcCar npc = carObj.GetComponent<NpcCar>();
        npc.Initialize(grid);
        npc.SetRoute(route);

        //Debug.Log($"Araç: Giriþ {startIdx} -> Çýkýþ {endIdx}. Rota Adým Sayýsý: {route.Count}");
    }
}