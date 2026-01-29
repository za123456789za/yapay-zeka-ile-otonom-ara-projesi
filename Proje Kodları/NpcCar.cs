using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NpcCar : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    public float speed = 5f;
    public float rotationSpeed = 10f;

    [Header("Akýllý Sensör (Takip Mesafesi)")]
    public float straightSensorRange = 0.5f;
    public float turnSensorRange = 0.3f;
    public float sensorFrontOffset = 1.0f;

    // YENÝ: Sensörün kalýnlýðý (Yarýçapý)
    // 0.4f yaparsak aracýn geniþliðinin çoðunu kapsar.
    public float sensorRadius = 0.4f;

    public LayerMask obstacleLayer;

    private List<Vector3> routePoints;
    private int targetIndex = 0;
    private GridManager grid;

    private float currentDebugRange;

    public void Initialize(GridManager _grid)
    {
        grid = _grid;
    }

    public void SetRoute(List<Vector3> newRoute)
    {
        routePoints = newRoute;
        targetIndex = 1;
        StartCoroutine(FollowRoute());
    }

    IEnumerator FollowRoute()
    {
        while (true)
        {
            if (routePoints == null || targetIndex >= routePoints.Count)
            {
                Destroy(gameObject);
                yield break;
            }

            Vector3 targetPos = routePoints[targetIndex];
            targetPos.y = transform.position.y;

            // --- HESAPLAMALAR ---
            Vector3 dirToTarget = (targetPos - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, targetPos);
            float angle = Vector3.Angle(transform.forward, dirToTarget);

            float currentRange = (angle > 15f) ? turnSensorRange : straightSensorRange;
            currentDebugRange = currentRange;

            // --- 1. TRAFIK ISIGI KONTROLU (GRID) ---
            if (grid != null)
            {
                float checkDist = Mathf.Min(0.7f, distanceToTarget);
                Vector3 checkPos = transform.position + (dirToTarget * checkDist);
                Node currentNode = grid.NodeFromWorldPoint(checkPos);

                if (currentNode != null && currentNode.penalty > 10)
                {
                    yield return null;
                    continue;
                }
            }

            // --- 2. CARPISMA KONTROLU (KALIN SENSOR - SPHERECAST) ---
            Vector3 sensorStartPos = transform.position + (transform.forward * sensorFrontOffset) + (Vector3.up * 0.5f);

            // Raycast yerine SphereCast kullaniyoruz.
            // Bu, ileriye doðru "radius" geniþliðinde bir top fýrlatýr.
            if (Physics.SphereCast(sensorStartPos, sensorRadius, transform.forward, out RaycastHit hit, currentRange, obstacleLayer))
            {
                if (hit.collider.gameObject != gameObject)
                {
                    // Iþýk deðilse (yani Arabaysa) DUR
                    if (hit.collider.GetComponent<TrafficLight>() == null)
                    {
                        yield return null;
                        continue;
                    }
                }
            }

            // --- 3. HAREKET ---
            if (distanceToTarget < 0.2f)
            {
                targetIndex++;
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            if (dirToTarget != Vector3.zero)
            {
                Quaternion lookRot = Quaternion.LookRotation(dirToTarget);
                transform.rotation = Quaternion.Lerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
            }

            yield return null;
        }
    }

    void OnDrawGizmos()
    {
        Vector3 sensorStartPos = transform.position + (transform.forward * sensorFrontOffset) + (Vector3.up * 0.5f);

        Gizmos.color = (currentDebugRange < straightSensorRange) ? new Color(1, 0.5f, 0) : Color.red;

        // 1. Lazerin yolunu çizgi olarak çiz
        Gizmos.DrawRay(sensorStartPos, transform.forward * currentDebugRange);

        // 2. Çarpma ihtimali olan yeri tel küre olarak çiz (Hacmi görmek için)
        Vector3 endPos = sensorStartPos + (transform.forward * currentDebugRange);
        Gizmos.DrawWireSphere(endPos, sensorRadius);

        // 3. Baþlangýç noktasý
        Gizmos.DrawSphere(sensorStartPos, 0.1f);
    }
}