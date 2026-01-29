using UnityEngine;
using System.Collections.Generic;

public class CarSensor : MonoBehaviour
{
    [Header("Sensör Ayarlarý")]
    public float sensorRange = 3f;
    public int penaltyThreshold = 50;

    private CarController carController;
    private GridManager grid;

    // Gizmos icin
    private Node detectedDangerNode;

    void Awake()
    {
        carController = GetComponent<CarController>();
        grid = FindObjectOfType<GridManager>();
    }

    void Update()
    {
        ScanPathAhead();
    }

    void ScanPathAhead()
    {
        detectedDangerNode = null; // Sifirla

        if (grid == null || grid.path == null || grid.path.Count == 0) return;

        foreach (Node node in grid.path)
        {
            float distanceToNode = Vector3.Distance(transform.position, node.worldPosition);
            if (distanceToNode > sensorRange) continue;

            // Tehlike Analizi: Kapalý yol veya Yüksek Ceza
            if (!node.walkable || node.penalty > penaltyThreshold)
            {
                // Bulunan tehlikeli Node'u bildir
                carController.OnDangerDetected(node);
                detectedDangerNode = node; // Gizmos icin kaydet
                return;
            }
        }
    }

    // --- GORSELLESTIRME ---
    void OnDrawGizmos()
    {
        // Grid algilama menzilini sari bir halka olarak ciz
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sensorRange);

        // Eger bir tehlike (Kirmizi Isik vs) tespit edildiyse o kareyi kirmizi boya
        if (detectedDangerNode != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawCube(detectedDangerNode.worldPosition, Vector3.one * (grid != null ? grid.nodeRadius * 2 : 1f));
            Gizmos.DrawLine(transform.position, detectedDangerNode.worldPosition);
        }
    }
}