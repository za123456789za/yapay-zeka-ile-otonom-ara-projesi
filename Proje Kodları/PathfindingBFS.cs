using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics; // Zaman ölçümü için

public class PathfindingBFS : MonoBehaviour
{
    GridManager grid;

    void Awake() { grid = GetComponent<GridManager>(); }

    public void FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        // BFS Mantýðý: Dalga dalga yayýl
        while (queue.Count > 0)
        {
            Node currentNode = queue.Dequeue();

            if (currentNode == targetNode)
            {
                sw.Stop();
                RetracePath(startNode, targetNode);
                // Raporlama (A* ile ayný formatta)
                UnityEngine.Debug.Log($"[BFS RAPORU] Süre: {sw.ElapsedMilliseconds} ms | Taranan Node: {visited.Count} | Yol Uzunluðu: {grid.path.Count}");
                return;
            }

            foreach (Node neighbor in grid.GetNeighbors(currentNode))
            {
                // Duvar deðilse ve daha önce bakmadýysak
                if (neighbor.walkable && !visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    neighbor.parent = currentNode; // Yolu geri çizebilmek için ebeveyn ata
                    queue.Enqueue(neighbor);
                }
            }
        }

        sw.Stop();
        UnityEngine.Debug.LogWarning("BFS Yol Bulamadý!");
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
        grid.path = path; // GridManager üzerinden çizim yapmasý için
    }
}