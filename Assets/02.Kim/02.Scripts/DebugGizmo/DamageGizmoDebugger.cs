using System.Collections.Generic;
using UnityEngine;

public class DamageGizmoDebugger : MonoBehaviour
{
    private struct GizmoData
    {
        public Vector3 position;
        public float radius;
        public float timer;
    }

    [Header("기즈모 설정")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private float defaultDuration = 2f;

    private static DamageGizmoDebugger instance;
    private static readonly List<GizmoData> gizmos = new();

    private void Awake()
    {
        instance = this;
    }

    public static void AddGizmo(Vector3 position, float radius)
    {
        if (instance == null) return;

        gizmos.Add(new GizmoData
        {
            position = position,
            radius = radius,
            timer = instance.defaultDuration
        });
    }

    private void Update()
    {
        for (int i = gizmos.Count - 1; i >= 0; i--)
        {
            GizmoData data = gizmos[i];
            data.timer -= Time.deltaTime;

            if (data.timer <= 0f)
                gizmos.RemoveAt(i);
            else
                gizmos[i] = data;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Gizmos.color = Color.red;

        foreach (var data in gizmos)
        {
            Gizmos.DrawWireSphere(data.position, data.radius);
        }
    }
}