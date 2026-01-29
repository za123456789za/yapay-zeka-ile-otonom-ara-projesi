using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadAttribute : MonoBehaviour
{
    // Editörden seçeceðin yön
    // X=1 (Doðu), X=-1 (Batý), Y=1 (Kuzey), Y=-1 (Güney)
    // Not: Y burada Grid'deki Z eksenini (Ýleri/Geri) temsil eder.
    public Vector2 direction = Vector2.zero;

    // Görsel olarak editörde ok çizelim ki ne yaptýðýmýzý görelim
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        // Okun ucunu çiz
        Vector3 dir3D = new Vector3(direction.x, 0, direction.y);
        if (dir3D != Vector3.zero)
        {
            Gizmos.DrawRay(transform.position, dir3D * 0.5f);
            Gizmos.DrawSphere(transform.position + dir3D * 0.5f, 0.1f);
        }
        else
        {
            // Yön yoksa (Kavþak) yuvarlak çiz
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}