using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class Node
{
    public bool walkable;
    public Vector3 worldPosition;
    public int gridX;
    public int gridY;

    // --- DEMO 2 OZELLIKLERI (KORUNDU) ---
    public int penalty;
    public Vector2 allowedDirection;

    // --- YENI EKLENTI: REZERVASYON ---
    public bool isOccupied = false;
    // ---------------------------------

    public int gCost;
    public int hCost;
    public Node parent;

    public int fCost { get { return gCost + hCost; } }

    // Constructor (GridManager'in cagirdigi yapi aynen duruyor)
    public Node(bool _walkable, Vector3 _worldPos, int _gridX, int _gridY)
    {
        walkable = _walkable;
        worldPosition = _worldPos;
        gridX = _gridX;
        gridY = _gridY;

        // Varsayilan degerler
        penalty = 0;
        allowedDirection = Vector2.zero;
        isOccupied = false; // Yeni node bostur
    }
}