using UnityEngine;

/// <summary>
/// Marcador visual para posiciones donde irán plantas futuras.
/// Este script es completamente opcional y solo para visualización en editor.
/// NO se ejecuta en runtime ni afecta gameplay.
/// 
/// Uso:
/// 1. Crear empty GameObject
/// 2. Añadir este script
/// 3. Ajustar color y tamaño
/// 4. En Hierarchy, renombrar a "PH_PlantSpot_XX"
/// </summary>
public class PlaceholderMarker : MonoBehaviour
{
    [SerializeField] private Color gizmoColor = Color.green;
    [SerializeField] private float gizmoRadius = 0.5f;
    [SerializeField] private bool showLabel = true;
    [SerializeField] private string plantType = "Decorative Plant";

    private void OnDrawGizmos()
    {
        // Solo dibujar en editor
        #if UNITY_EDITOR
        
        // Dibuja una esfera
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);
        
        // Dibuja una cruz
        float cross = gizmoRadius * 0.5f;
        Gizmos.DrawLine(
            transform.position + Vector3.forward * cross,
            transform.position - Vector3.forward * cross
        );
        Gizmos.DrawLine(
            transform.position + Vector3.right * cross,
            transform.position - Vector3.right * cross
        );
        
        // Dibuja el nombre
        if (showLabel)
        {
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (gizmoRadius + 0.5f),
                $"{gameObject.name}\n({plantType})"
            );
        }
        
        #endif
    }
}
