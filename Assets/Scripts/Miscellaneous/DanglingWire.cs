using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class DanglingWire : MonoBehaviour
{
    [SerializeField] private Transform endPoint;
    [SerializeField] private float sag = 0.5f;
    [SerializeField, Range(2, 50)] private int segments = 20;

    [Header("Sway (0 amount = static)")]
    [SerializeField] private float swayAmount = 0.05f;
    [SerializeField] private float swaySpeed = 1.5f;
    [Tooltip("Enable if the end hangs freely.")]
    [SerializeField] private bool looseEnd;

    private LineRenderer line;
    private float phase;

    private void OnEnable()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        phase = Random.Range(0f, 100f);
    }

    private void LateUpdate()
    {
        if (endPoint == null)
            return;

        Vector3 sway = Vector3.zero;

        if (Application.isPlaying)
        {
            float time = Time.time * swaySpeed + phase;
            sway = new Vector3(Mathf.Sin(time), 0f, Mathf.Sin(time * 0.7f)) * swayAmount;
        }

        Vector3 start = transform.position;
        Vector3 end = looseEnd ? endPoint.position + sway : endPoint.position;
        Vector3 control = (start + end) * 0.5f + Vector3.down * (sag * 2f) + sway;

        line.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 a = Vector3.Lerp(start, control, t);
            Vector3 b = Vector3.Lerp(control, end, t);
            line.SetPosition(i, Vector3.Lerp(a, b, t));
        }
    }
}