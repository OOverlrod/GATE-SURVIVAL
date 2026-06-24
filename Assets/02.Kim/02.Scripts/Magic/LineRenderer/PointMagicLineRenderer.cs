using DeaYunKim;
using UnityEngine;

public class PointMagicRangePreview : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private MagicAimRaycast magicAimRaycast;
    [SerializeField] private MagicSelector magicSelector;
    [SerializeField] private PlayerMagicCaster playerMagicCaster;

    [Header("설정")]
    [SerializeField] private float radius = 3f;
    [SerializeField] private int segments = 60;
    [SerializeField] private float yOffset = 0.05f;

    private void Update()
    {
        if (lineRenderer == null) return;

        if (playerMagicCaster != null && playerMagicCaster.HasReservedPointMagic)
        {
            lineRenderer.enabled = true;
            DrawCircle(playerMagicCaster.ReservedPointMagicPosition + Vector3.up * yOffset);
            return;
        }

        if (magicSelector == null || magicSelector.selectedMagic != SelectedMagic.Point)
        {
            lineRenderer.enabled = false;
            return;
        }

        if (magicAimRaycast == null ||
            !magicAimRaycast.TryGetPointMagicPosition(out Vector3 center))
        {
            lineRenderer.enabled = false;
            return;
        }

        lineRenderer.enabled = true;
        DrawCircle(center + Vector3.up * yOffset);
    }

    private void DrawCircle(Vector3 center)
    {
        lineRenderer.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            Vector3 pos = new Vector3(
                center.x + x,
                center.y,
                center.z + z
            );

            lineRenderer.SetPosition(i, pos);
        }
    }
}