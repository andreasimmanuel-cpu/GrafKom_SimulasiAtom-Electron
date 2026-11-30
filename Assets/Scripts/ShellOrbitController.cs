using UnityEngine;

public class ShellOrbitController : MonoBehaviour
{
    [Header("Pengaturan Orbit")]
    public float radius = 2.5f;
    public float orbitSpeed = 60f;
    public Color orbitColor = Color.cyan;
    public int circleSegments = 64;

    private Transform[] electrons;
    private float[] currentAngles;

    void Start()
    {
        int count = transform.childCount;
        electrons = new Transform[count];
        currentAngles = new float[count];

        for (int i = 0; i < count; i++)
        {
            electrons[i] = transform.GetChild(i);
            Vector3 localPos = electrons[i].localPosition;
            currentAngles[i] = Mathf.Atan2(localPos.z, localPos.x);
        }
    }

    void Update()
    {
        float radSpeed = orbitSpeed * Mathf.Deg2Rad;

        for (int i = 0; i < electrons.Length; i++)
        {
            if (electrons[i] == null) continue;

            currentAngles[i] += radSpeed * Time.deltaTime;
            float x = Mathf.Cos(currentAngles[i]) * radius;
            float z = Mathf.Sin(currentAngles[i]) * radius;

            electrons[i].localPosition = new Vector3(x, 0f, z);
        }

        DrawOrbitRing();
    }

    void DrawOrbitRing()
    {
        float angleStep = (2f * Mathf.PI) / circleSegments;
        for (int i = 0; i < circleSegments; i++)
        {
            float a1 = i * angleStep;
            float a2 = (i + 1) * angleStep;

            Vector3 p1 = transform.TransformPoint(new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius));
            Vector3 p2 = transform.TransformPoint(new Vector3(Mathf.Cos(a2) * radius, 0f, Mathf.Sin(a2) * radius));

            Debug.DrawLine(p1, p2, orbitColor);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = orbitColor;
        float angleStep = (2f * Mathf.PI) / circleSegments;
        for (int i = 0; i < circleSegments; i++)
        {
            float a1 = i * angleStep;
            float a2 = (i + 1) * angleStep;

            Vector3 p1 = transform.TransformPoint(new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius));
            Vector3 p2 = transform.TransformPoint(new Vector3(Mathf.Cos(a2) * radius, 0f, Mathf.Sin(a2) * radius));

            Gizmos.DrawLine(p1, p2);
        }
    }
}