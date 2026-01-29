using UnityEngine;

public class GridDebugger : MonoBehaviour
{
    GridManager grid;

    void Start()
    {
        grid = FindObjectOfType<GridManager>();
    }

    void OnGUI()
    {
        if (grid == null) return;

        // Mouse pozisyonunu dünyaya çevir (Orthographic kamera için)
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100))
        {
            // Mouse'un deðdiði yerdeki Node'u bul
            Node n = grid.NodeFromWorldPoint(hit.point);

            if (n != null)
            {
                // Ekranýn sol üstüne kutu çiz
                GUI.Box(new Rect(10, 10, 250, 100), "NODE ANALÝZÝ");

                // Verileri yazdýr
                GUI.Label(new Rect(20, 30, 200, 20), $"Grid: [{n.gridX}, {n.gridY}]");
                GUI.Label(new Rect(20, 50, 200, 20), $"Walkable: {n.walkable}");

                // KRÝTÝK VERÝ: CEZA PUANI
                GUI.Label(new Rect(20, 70, 200, 20), $"Penalty (Ceza): {n.penalty}");

                // A* Verileri
                GUI.Label(new Rect(20, 90, 200, 20), $"G: {n.gCost} | H: {n.hCost} | F: {n.fCost}");
            }
        }
    }
}