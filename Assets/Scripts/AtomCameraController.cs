using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class AtomCameraController : MonoBehaviour
{
    [Header("Referensi Kamera & Target")]
    public Transform targetCenter;      // Seret AtomSystem (0,0,0)
    public Camera mainCamera;           // Seret kamera utama
    public Camera closeUpCamera;        // Seret kamera close-up (opsional)

    [Header("Kontrol Orbit & Zoom")]
    public float orbitSensitivity = 4.5f;
    public float zoomSpeed = 5f;
    public float minDistance = 4f;
    public float maxDistance = 22f;
    public float smoothSpeed = 12f;

    [Header("Transisi Close-Up")]
    public KeyCode closeUpHotkey = KeyCode.C;

    [Header("UI Info Partikel (Opsional)")]
    public GameObject infoPanel;
    public TextMeshProUGUI particleInfoText;

    private float distance;
    private float targetDistance;
    private float yaw;
    private float pitch;
    private bool isCloseUpActive = false;

    private Vector3 mouseDownPos;
    private const float clickDragThreshold = 6f;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = GetComponent<Camera>();

        if (targetCenter == null)
        {
            GameObject atomObj = GameObject.Find("AtomSystem");
            if (atomObj != null)
                targetCenter = atomObj.transform;
        }

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x > 180f ? euler.x - 360f : euler.x;

        distance = targetCenter != null
            ? Vector3.Distance(transform.position, targetCenter.position)
            : 12.35f;

        targetDistance = Mathf.Clamp(distance, minDistance, maxDistance);

        SetCameraMode(false);
        ResetParticleInfo();
    }

    void Update()
    {
        if (Input.GetKeyDown(closeUpHotkey))
        {
            ToggleCloseUpCamera();
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (!isCloseUpActive)
        {
            HandleOrbitAndZoom();
        }

        HandleRaycastClick();
    }

    void HandleOrbitAndZoom()
    {
        if (targetCenter == null) return;

        // Drag kiri mouse untuk rotasi bebas mengelilingi atom
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            yaw += mouseX * orbitSensitivity;
            pitch -= mouseY * orbitSensitivity;
            pitch = Mathf.Clamp(pitch, -80f, 80f);
        }

        // Scroll roda mouse untuk zoom in / zoom out
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            targetDistance -= scroll * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        distance = Mathf.Lerp(distance, targetDistance, Time.deltaTime * smoothSpeed);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, 0f, -distance);

        transform.position = targetCenter.position + offset;
        transform.LookAt(targetCenter.position);
    }

    void HandleRaycastClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mouseDownPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (Vector3.Distance(mouseDownPos, Input.mousePosition) > clickDragThreshold)
                return;

            Camera activeCam = GetActiveCamera();
            if (activeCam == null) return;

            Ray ray = activeCam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                ShowParticleInfo(hit.collider.gameObject);
            }
            else
            {
                ResetParticleInfo();
            }
        }
    }

    Camera GetActiveCamera()
    {
        if (isCloseUpActive && closeUpCamera != null && closeUpCamera.enabled)
            return closeUpCamera;

        return mainCamera;
    }

    public void ToggleCloseUpCamera()
    {
        SetCameraMode(!isCloseUpActive);
    }

    public void SetCameraMode(bool useCloseUp)
    {
        if (closeUpCamera == null)
        {
            isCloseUpActive = false;
            if (mainCamera != null)
            {
                mainCamera.gameObject.SetActive(true);
                mainCamera.enabled = true;
            }
            return;
        }

        isCloseUpActive = useCloseUp;

        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(true);
            mainCamera.enabled = !isCloseUpActive;
        }

        closeUpCamera.gameObject.SetActive(true);
        closeUpCamera.enabled = isCloseUpActive;
    }

    void ShowParticleInfo(GameObject targetObj)
    {
        string objName = targetObj.name;
        string infoText;

        if (objName.Contains("Proton"))
        {
            infoText = $"<b>{objName}</b>\nJenis: Proton\nMuatan: +1e (Positif)\nLetak: Inti Atom (Nucleus)";
        }
        else if (objName.Contains("Neutron"))
        {
            infoText = $"<b>{objName}</b>\nJenis: Neutron\nMuatan: 0 (Netral)\nLetak: Inti Atom (Nucleus)";
        }
        else if (objName.Contains("Electron"))
        {
            string shellName = targetObj.transform.parent != null ? targetObj.transform.parent.name : "Kulit Orbit";
            infoText = $"<b>{objName}</b>\nJenis: Elektron\nMuatan: -1e (Negatif)\nOrbit: {shellName}";
        }
        else
        {
            infoText = $"<b>{objName}</b>\nObjek terdeteksi Raycast";
        }

        Debug.Log("[Level 2 Raycast] " + infoText.Replace("\n", " | "));

        if (infoPanel != null)
            infoPanel.SetActive(true);

        if (particleInfoText != null)
            particleInfoText.text = infoText;
    }

    void ResetParticleInfo()
    {
        if (particleInfoText != null)
            particleInfoText.text = "Klik partikel untuk melihat informasi.";

        if (infoPanel != null)
            infoPanel.SetActive(false);
    }
}