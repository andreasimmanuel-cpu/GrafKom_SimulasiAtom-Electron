using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SimulationHUDController : MonoBehaviour
{
    [Header("UI Components")]
    public Slider speedSlider;
    public Button playPauseButton;
    public Button cameraButton;
    public Button resetButton;

    private bool isPaused = false;
    private bool isCloseUp = false;

    // Referensi ke kamera jika ada di scene
    public Camera mainCamera;
    public Camera closeUpCamera;

    void Start()
    {
        // Set nilai awal slider jika ada
        if (speedSlider != null)
        {
            speedSlider.minValue = 0f;
            speedSlider.maxValue = 5f;
            speedSlider.value = 1f;
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        }

        // Daftarkan fungsi ke tombol-tombol
        if (playPauseButton != null)
            playPauseButton.onClick.AddListener(TogglePlayPause);

        if (cameraButton != null)
            cameraButton.onClick.AddListener(SwitchCamera);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetSimulation);

        // Atur kamera awal
        UpdateCameraView();
    }

    void OnSpeedChanged(float value)
    {
        // Mengatur kecepatan waktu simulasi
        Time.timeScale = value;
    }

    void TogglePlayPause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0f; // Jeda simulasi
        }
        else
        {
            // Kembalikan ke nilai slider saat ini
            Time.timeScale = speedSlider != null ? speedSlider.value : 1f;
        }
    }

    void SwitchCamera()
    {
        isCloseUp = !isCloseUp;
        UpdateCameraView();
    }

    void UpdateCameraView()
    {
        if (mainCamera != null && closeUpCamera != null)
        {
            mainCamera.gameObject.SetActive(!isCloseUp);
            closeUpCamera.gameObject.SetActive(isCloseUp);
        }
    }

    void ResetSimulation()
    {
        // Reset waktu dan kecepatan
        Time.timeScale = 1f;
        if (speedSlider != null)
            speedSlider.value = 1f;

        isPaused = false;
        isCloseUp = false;
        UpdateCameraView();

        // Atau muat ulang scene jika ingin benar-benar bersih dari awal
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}