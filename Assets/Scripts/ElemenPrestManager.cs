using UnityEngine;

public class ElementPresetManager : MonoBehaviour
{
    [System.Serializable]
    public struct ElementPreset
    {
        public string elementName;
        public int protonCount;
        public int neutronCount;
        public int activeShells; // Jumlah kulit orbit aktif (1 sampai 5)
    }

    [Header("Daftar Preset Unsur")]
    public ElementPreset[] presets;

    [Header("Referensi Objek di Scene")]
    public GameObject[] protonObjects;   // Masukkan semua objek proton inti di sini
    public GameObject[] neutronObjects;  // Masukkan semua objek neutron inti di sini
    public GameObject[] orbitShells;     // Masukkan Shell_1_K sampai Shell_5_MO di sini

    void Start()
    {
        // Otomatis aktifkan preset pertama saat game dimulai
        if (presets.Length > 0)
        {
            SetElementPreset(0);
        }
    }

    // Fungsi utama untuk mengubah unsur secara dinamis
    public void SetElementPreset(int index)
    {
        if (index < 0 || index >= presets.Length) return;

        ElementPreset selected = presets[index];
        Debug.Log("Unsur diubah ke: " + selected.elementName);

        // 1. Atur keaktifan Proton
        for (int i = 0; i < protonObjects.Length; i++)
        {
            if (protonObjects[i] != null)
            {
                protonObjects[i].SetActive(i < selected.protonCount);
            }
        }

        // 2. Atur keaktifan Neutron
        for (int i = 0; i < neutronObjects.Length; i++)
        {
            if (neutronObjects[i] != null)
            {
                neutronObjects[i].SetActive(i < selected.neutronCount);
            }
        }

        // 3. Atur keaktifan Kulit Orbit (Shell)
        for (int i = 0; i < orbitShells.Length; i++)
        {
            if (orbitShells[i] != null)
            {
                orbitShells[i].SetActive(i < selected.activeShells);
            }
        }
    }
}