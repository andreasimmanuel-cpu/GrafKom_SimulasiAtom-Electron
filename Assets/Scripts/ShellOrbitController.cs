using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(LineRenderer))]
public class ShellOrbitController : MonoBehaviour
{
    [Header("Pengaturan Orbit & Cincin 3D")]
    public float radius = 3.8f;
    public float orbitSpeed = 55f;
    public float ringWidth = 0.045f;
    public Material ringMaterial;
    public int circleSegments = 96;

    [Header("Tampilan Kecepatan UI (Opsional)")]
    public TextMeshProUGUI speedValueTMP;
    public Text speedValueLegacy;
    public float baseSpeedForMultiplier = 55f;

    private Transform[] electrons;
    private float[] currentAngles;
    private LineRenderer lineRenderer;

    void Awake()
    {
        SetupLineRenderer();
    }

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

        Draw3DOrbitRing();
        UpdateSpeedUI(orbitSpeed);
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
    }

    // Dipakai jika SpeedSlider mengirim nilai kecepatan langsung (misalnya Min 0, Max 150)
    public void SetOrbitSpeed(float newSpeed)
    {
        orbitSpeed = newSpeed;
        UpdateSpeedUI(orbitSpeed);
    }

    // Dipakai jika SpeedSlider mengirim nilai pengali (misalnya Min 0, Max 3 -> tampil 1.0x)
    public void SetSpeedMultiplier(float multiplier)
    {
        float reference = baseSpeedForMultiplier > 0.001f ? baseSpeedForMultiplier : 55f;
        orbitSpeed = reference * multiplier;
        UpdateSpeedUI(orbitSpeed, multiplier);
    }

    void UpdateSpeedUI(float currentSpeed, float? explicitMultiplier = null)
    {
        float reference = baseSpeedForMultiplier > 0.001f ? baseSpeedForMultiplier : 55f;
        float mult = explicitMultiplier ?? (currentSpeed / reference);
        string label = $"Kecepatan: {mult:0.0}x";

        if (speedValueTMP != null)
            speedValueTMP.text = label;

        if (speedValueLegacy != null)
            speedValueLegacy.text = label;
    }

    void SetupLineRenderer()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = circleSegments;
        lineRenderer.startWidth = ringWidth;
        lineRenderer.endWidth = ringWidth;
        lineRenderer.numCapVertices = 4;

        if (ringMaterial != null)
            lineRenderer.material = ringMaterial;
    }

    void Draw3DOrbitRing()
    {
        if (lineRenderer == null) SetupLineRenderer();

        float angleStep = (2f * Mathf.PI) / circleSegments;
        for (int i = 0; i < circleSegments; i++)
        {
            float angle = i * angleStep;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            lineRenderer.SetPosition(i, new Vector3(x, 0f, z));
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.75f, 0.6f, 0.4f, 1f);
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