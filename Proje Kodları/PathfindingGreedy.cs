using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

public class PathfindingGreedy : MonoBehaviour
{
    GridManager grid;

    void Awake() { grid = GetComponent<GridManager>(); }

    public void FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            // Greedy Mantýðý: Sadece H Cost (Hedefe Mesafe) en düþük olana git
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].hCost < currentNode.hCost)
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                sw.Stop();
                RetracePath(startNode, targetNode);
                UnityEngine.Debug.Log($"[GREEDY RAPORU] Süre: {sw.ElapsedMilliseconds} ms | Taranan Node: {closedSet.Count} | Yol Uzunluðu: {grid.path.Count}");
                return;
            }

            foreach (Node neighbor in grid.GetNeighbors(currentNode))
            {
                if (!neighbor.walkable || closedSet.Contains(neighbor)) continue;

                if (!openSet.Contains(neighbor))
                {
                    // Sadece mesafeyi hesapla, cezayý (Penalty) ve geçmiþi (G Cost) yoksay.
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;
                    openSet.Add(neighbor);
                }
            }
        }
        sw.Stop();
        UnityEngine.Debug.LogWarning("Greedy Yol Bulamadý!");
    }

    void RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();
        grid.path = path; // Gizmos çizimi için
    }

    int GetDistance(Node nodeA, Node nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);
        return 10 * (dstX + dstY);
    }
}