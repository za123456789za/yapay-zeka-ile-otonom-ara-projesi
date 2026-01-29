using UnityEngine;
using TMPro;

[RequireComponent(typeof(BoxCollider))]
public class TrafficLight : MonoBehaviour
{
    public GridManager grid;
    public TextMeshPro timerText;

    [Header("Durum")]
    public bool isRed = false;

    [Header("Otomasyon Ayarlari")]
    public bool controlledByManager = false;
    public float changeInterval = 10f;

    [Header("Maliyet")]
    public int penaltyPerSecond = 15;

    private float timer;
    private Renderer rend;
    // private BoxCollider col; // Artik Collider'a ihtiyacimiz yok

    private bool _lastIsRedState;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        // col = GetComponent<BoxCollider>(); // Iptal ettik
        if (timerText == null) timerText = GetComponentInChildren<TextMeshPro>();
    }

    void Start()
    {
        if (grid == null) grid = FindObjectOfType<GridManager>();

        timer = changeInterval;
        _lastIsRedState = isRed;

        if (!controlledByManager)
        {
            UpdateVisuals();
        }
    }

    void Update()
    {
        if (controlledByManager) return;

        if (isRed != _lastIsRedState)
        {
            timer = changeInterval;
            UpdateVisuals();
            _lastIsRedState = isRed;
        }
        else
        {
            timer -= Time.deltaTime;

            if (isRed)
            {
                ApplyPenaltyToArea();
            }

            UpdateTimerText(timer);

            if (timer <= 0)
            {
                ToggleLight();
            }
        }
    }

    public void SetRed(float duration)
    {
        isRed = true;
        _lastIsRedState = true;
        timer = duration;
        UpdateVisuals();
    }

    public void SetGreen()
    {
        isRed = false;
        _lastIsRedState = false;
        timer = 0;
        UpdateVisuals();
    }

    public void UpdateExternalTimer(float time)
    {
        timer = time;
        UpdateTimerText(time);
        if (isRed) ApplyPenaltyToArea();
    }

    void ToggleLight()
    {
        isRed = !isRed;
        _lastIsRedState = isRed;
        timer = changeInterval;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (rend == null || grid == null) return;

        if (isRed)
        {
            rend.material.color = Color.red;
            ApplyPenaltyToArea();
        }
        else
        {
            rend.material.color = Color.green;
            ClearPenaltyFromArea();
        }
    }

    void UpdateTimerText(float timeVal)
    {
        if (timerText != null)
        {
            timerText.text = Mathf.CeilToInt(Mathf.Max(0, timeVal)).ToString();
            timerText.color = isRed ? Color.red : Color.white;
        }
    }

    // --- BURASI DEGISTI ---
    void ApplyPenaltyToArea()
    {
        if (grid == null) return;

        int timeToWait = Mathf.CeilToInt(Mathf.Max(0, timer));
        int penalty = timeToWait * penaltyPerSecond;

        // Eskiden Collider Bounds taramasi yapiyorduk, simdi nokta atisi yapiyoruz.
        // Sadece objenin tam merkezinin denk geldigi node'u bul ve boya.
        grid.SetNodePenalty(transform.position, penalty);
    }

    // --- BURASI DEGISTI ---
    void ClearPenaltyFromArea()
    {
        if (grid == null) return;

        // Sadece objenin tam merkezini temizle
        grid.SetNodePenalty(transform.position, 0);
    }
}