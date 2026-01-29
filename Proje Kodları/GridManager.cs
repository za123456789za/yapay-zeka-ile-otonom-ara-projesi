using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public LayerMask unwalkableMask;
    public Vector2 gridWorldSize;
    public float nodeRadius;

    Node[,] grid;
    float nodeDiameter;
    int gridSizeX, gridSizeY;

    public List<Node> path;

    void Awake()
    {
        nodeDiameter = nodeRadius * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
        CreateGrid();
    }

    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];
        Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2 - Vector3.forward * gridWorldSize.y / 2;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.forward * (y * nodeDiameter + nodeRadius);

                // 1. ENGEL KONTROLU
                bool walkable = !(Physics.CheckSphere(worldPoint, nodeRadius, unwalkableMask));

                Node newNode = new Node(walkable, worldPoint, x, y);

                // 2. YON TARAMASI
                // Yaricapi biraz artirdik (nodeRadius * 0.8f) ki kenarda kosede kalanlari da yakalasin.
                Collider[] hits = Physics.OverlapSphere(worldPoint, nodeRadius * 0.8f);
                foreach (var hit in hits)
                {
                    // RoadAttribute bilesenini bulmaya calis
                    if (hit.TryGetComponent(out RoadAttribute roadAttr))
                    {
                        newNode.allowedDirection = roadAttr.direction;
                    }
                }

                grid[x, y] = newNode;
            }
        }
    }

    public List<Node> GetNeighbors(Node node)
    {
        List<Node> neighbors = new List<Node>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;
                if (Mathf.Abs(x) + Mathf.Abs(y) != 1) continue;

                // --- YON KONTROLU ---
                // Node uzerinde bir kisitlama varsa, sadece o yone giden komsuyu al.
                if (node.allowedDirection != Vector2.zero)
                {
                    // Float hatasini onlemek icin Mathf.RoundToInt veya yaklasik kontrol
                    if (Mathf.RoundToInt(node.allowedDirection.x) != x ||
                        Mathf.RoundToInt(node.allowedDirection.y) != y)
                        continue;
                }

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                {
                    neighbors.Add(grid[checkX, checkY]);
                }
            }
        }
        return neighbors;
    }

    public Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        float percentX = (worldPosition.x + gridWorldSize.x / 2) / gridWorldSize.x;
        float percentY = (worldPosition.z + gridWorldSize.y / 2) / gridWorldSize.y;
        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);
        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
        return grid[x, y];
    }

    public void SetNodePenalty(Vector3 worldPos, int penaltyVal)
    {
        Node node = NodeFromWorldPoint(worldPos);
        if (node != null) node.penalty = penaltyVal;
    }

    // --- DEBUG GORSELLESTIRME ---
    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, 1, gridWorldSize.y));

        if (grid != null)
        {
            foreach (Node n in grid)
            {
                Gizmos.color = (n.walkable) ? new Color(1, 1, 1, 0.3f) : Color.red;

                if (n.walkable && n.penalty > 0)
                    Gizmos.color = new Color(1, 0.92f, 0.016f, 0.4f);

                // Yon kisitlamasi varsa MAVI yap
                if (n.allowedDirection != Vector2.zero)
                    Gizmos.color = new Color(0, 0, 1, 0.3f);

                if (path != null && path.Contains(n))
                    Gizmos.color = Color.black;

                Gizmos.DrawCube(n.worldPosition, Vector3.one * (nodeDiameter - .1f));

                // --- OK CIZIMI ---
                // Eger bu karenin bir yonu varsa, uzerine kucuk bir cizgi cek
                if (n.allowedDirection != Vector2.zero)
                {
                    Gizmos.color = Color.cyan;
                    Vector3 dir = new Vector3(n.allowedDirection.x, 0, n.allowedDirection.y);
                    Gizmos.DrawRay(n.worldPosition, dir * 0.4f);
                }
            }
        }
    }
}