using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Algoritma Secimi
public enum PathfindingType { AStar, BFS, Greedy }

public class CarController : MonoBehaviour
{
    [Header("Zeka Ayarlari")]
    public PathfindingType selectedAlgorithm = PathfindingType.AStar;

    [Header("Baglantilar")]
    public GridManager grid;

    public Pathfinding aStarPathfinder;
    public PathfindingBFS bfsPathfinder;
    public PathfindingGreedy greedyPathfinder;

    [Header("Hareket Ayarlari")]
    public float speed = 5f;
    public float turnSpeed = 10f;
    public float reactionTime = 1.0f;

    [Header("Fiziksel Sensor (Carpisma Onleme)")]
    public float sensorRange = 4f;
    public float sensorRadius = 0.4f; // YENI: Sensor Kalinligi
    public LayerMask obstacleLayer;
    public Vector3 sensorOffset = new Vector3(0, 0.5f, 0.5f);

    [Tooltip("Sadece A* icin gecerlidir. Digerleri bunu umursamaz.")]
    public int patienceThreshold = 100;

    private HashSet<Node> knownHazards = new HashSet<Node>();
    private bool isPaused = false;
    private bool hasStarted = false;
    private bool isRecalculating = false;
    private Node currentWaitingNode;

    // Gizmos icin debug degiskeni
    private bool isBlockedDebug = false;

    void Start()
    {
        // Baslangic ayarlari
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!hasStarted)
            {
                CalculateRoute();
                StartCoroutine(FollowPath());
                hasStarted = true;
                Debug.Log($"Simulasyon Baslatildi. Secilen Algoritma: {selectedAlgorithm}");
            }
            else
            {
                isPaused = !isPaused;
                if (isPaused) Debug.Log("Duraklatildi");
            }
        }
    }

    // --- ROTA HESAPLAMA MERKEZI ---
    void CalculateRoute()
    {
        Transform targetT = aStarPathfinder.target;

        switch (selectedAlgorithm)
        {
            case PathfindingType.AStar:
                if (aStarPathfinder != null) aStarPathfinder.CalculatePath(knownHazards);
                break;

            case PathfindingType.BFS:
                if (bfsPathfinder != null) bfsPathfinder.FindPath(transform.position, targetT.position);
                break;

            case PathfindingType.Greedy:
                if (greedyPathfinder != null) greedyPathfinder.FindPath(transform.position, targetT.position);
                break;
        }
    }

    public void OnDangerDetected(Node dangerNode)
    {
        if (isPaused || isRecalculating) return;

        if (selectedAlgorithm != PathfindingType.AStar)
        {
            Debug.Log($"[{selectedAlgorithm}] Engel var. Zeki olmadigim icin sadece bekliyorum.");
            StartCoroutine(WaitForGreenLight(dangerNode));
            return;
        }

        if (knownHazards.Contains(dangerNode))
        {
            if (currentWaitingNode == dangerNode) return;
            Debug.LogWarning("[A*] Bildigim engele geri dondum. Mecburen bekliyorum.");
            StartCoroutine(HandleDynamicObstacle(dangerNode, forceWait: true));
            return;
        }

        StartCoroutine(HandleDynamicObstacle(dangerNode, forceWait: false));
    }

    IEnumerator HandleDynamicObstacle(Node dangerNode, bool forceWait)
    {
        isRecalculating = true;
        currentWaitingNode = dangerNode;

        if (!knownHazards.Contains(dangerNode)) knownHazards.Add(dangerNode);

        if (!forceWait)
        {
            yield return new WaitForSeconds(reactionTime);
        }

        while (isPaused) yield return null;

        if (!forceWait)
        {
            if (dangerNode.penalty > 0 && dangerNode.penalty <= patienceThreshold)
            {
                Debug.Log($"[A* KARAR] Beklemek daha karli ({dangerNode.penalty}). Bekliyorum.");
                forceWait = true;
            }
            else
            {
                Debug.Log($"[A* KARAR] Ceza ({dangerNode.penalty}) cok yuksek. Rota degistiriyorum.");
            }
        }

        if (forceWait)
        {
            yield return StartCoroutine(WaitForGreenLight(dangerNode));
        }
        else
        {
            CalculateRoute();
            yield return null;

            if (grid.path == null || grid.path.Contains(dangerNode))
            {
                Debug.Log("[A*] Alternatif yol yok. Bekliyorum.");
                yield return StartCoroutine(WaitForGreenLight(dangerNode));
            }
            else
            {
                Debug.Log("[A*] Yeni rotadan devam.");
                currentWaitingNode = null;
            }
        }

        isRecalculating = false;
    }

    IEnumerator WaitForGreenLight(Node node)
    {
        isRecalculating = true;
        while (node.penalty > 0 || !node.walkable)
        {
            if (isPaused) { yield return null; continue; }
            yield return null;
        }
        Debug.Log("Isik Yesil Oldu / Engel Kalkti! Yola Devam.");
        if (knownHazards.Contains(node)) knownHazards.Remove(node);
        currentWaitingNode = null;
        isRecalculating = false;
    }

    IEnumerator FollowPath()
    {
        while (grid.path == null || grid.path.Count == 0) { yield return null; }

        List<Node> currentPath = grid.path;
        int targetIndex = FindClosestNodeIndex(currentPath);

        while (true)
        {
            if (isPaused || isRecalculating) { yield return null; continue; }

            // Fiziksel Sensor Kontrolü
            if (IsPathBlocked())
            {
                yield return null;
                continue;
            }

            if (grid.path != currentPath)
            {
                currentPath = grid.path;
                targetIndex = FindClosestNodeIndex(currentPath);
            }

            if (currentPath == null || currentPath.Count == 0 || targetIndex >= currentPath.Count)
            {
                Debug.Log("Hedefe Varildi!");
                yield break;
            }

            Vector3 currentWaypoint = currentPath[targetIndex].worldPosition;
            currentWaypoint = new Vector3(currentWaypoint.x, transform.position.y, currentWaypoint.z);

            if (Vector3.Distance(transform.position, currentWaypoint) < 0.2f)
            {
                targetIndex++;
                if (targetIndex >= currentPath.Count)
                {
                    Debug.Log("Hedefe Varildi!");
                    yield break;
                }
            }

            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);

            Vector3 direction = (currentWaypoint - transform.position).normalized;
            direction.y = 0;

            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
            }

            yield return null;
        }
    }

    // --- BURASI DEGISTI: KALIN SENSOR (SphereCast) ---
    bool IsPathBlocked()
    {
        Vector3 origin = transform.position + transform.TransformDirection(sensorOffset);
        RaycastHit hit;

        // Raycast yerine SphereCast kullaniyoruz (NPC mantigi)
        if (Physics.SphereCast(origin, sensorRadius, transform.forward, out hit, sensorRange, obstacleLayer))
        {
            if (hit.collider.gameObject != gameObject)
            {
                isBlockedDebug = true; // Gizmos icin
                return true;
            }
        }
        isBlockedDebug = false;
        return false;
    }

    int FindClosestNodeIndex(List<Node> path)
    {
        int bestIndex = 0;
        float closestDist = float.MaxValue;
        for (int i = 0; i < path.Count; i++)
        {
            float dist = Vector3.Distance(transform.position, path[i].worldPosition);
            if (dist < closestDist) { closestDist = dist; bestIndex = i; }
        }
        return bestIndex;
    }

    // --- GORSELLESTIRME (Gizmos) ---
    void OnDrawGizmos()
    {
        // Fiziksel Sensör Çizimi
        Vector3 origin = transform.position + transform.TransformDirection(sensorOffset);

        Gizmos.color = isBlockedDebug ? Color.red : Color.green;

        // Lazer çizgisi
        Gizmos.DrawRay(origin, transform.forward * sensorRange);

        // Çarpma alaný (Silindir ucu gibi)
        Gizmos.DrawWireSphere(origin + transform.forward * sensorRange, sensorRadius);
        Gizmos.DrawWireSphere(origin, sensorRadius); // Baslangic noktasi
    }
}