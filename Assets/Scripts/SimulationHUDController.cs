using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SimulationHUDController : MonoBehaviour
{
    [Header("UI Components")]
    public Slider speedSlider;
    public Button playPauseButton;
    public Button cameraButton;
    public Button resetButton;

    [Header("Referensi Kamera & Controller")]
    public AtomCameraController cameraController;
    public Camera mainCamera;
    public Camera closeUpCamera;

    private bool isPaused = false;

    void Start()
    {
        if (cameraController == null && mainCamera != null)
            cameraController = mainCamera.GetComponent<AtomCameraController>();

        if (speedSlider != null)
        {
            speedSlider.minValue = 0f;
            speedSlider.maxValue = 5f;
            speedSlider.value = 1f;
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        }

        if (playPauseButton != null)
            playPauseButton.onClick.AddListener(TogglePlayPause);

        if (cameraButton != null)
            cameraButton.onClick.AddListener(SwitchCamera);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetSimulation);
    }

    void OnSpeedChanged(float value)
    {
        if (!isPaused)
            Time.timeScale = value;
    }

    void TogglePlayPause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : (speedSlider != null ? speedSlider.value : 1f);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    void SwitchCamera()
    {
        Debug.Log("Tombol CameraButton berhasil diklik! Controller: " + cameraController); // <-- CUKUP TAMBAHKAN BARIS INI
        if (cameraController != null)
            cameraController.ToggleCloseUpCamera();
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }


    void ResetSimulation()
    {
        Time.timeScale = 1f;
        if (speedSlider != null)
            speedSlider.value = 1f;

        isPaused = false;

        if (cameraController != null)
            cameraController.SetCameraMode(false);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }
}