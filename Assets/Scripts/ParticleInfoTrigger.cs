using UnityEngine;
using TMPro; // Wajib ada jika menggunakan TextMeshPro

public class ParticleInfoTrigger : MonoBehaviour
{
    [Header("Pengaturan Informasi")]
    [TextArea(3, 10)]
    public string informasiPartikel = "Ini adalah Inti Atom (Nucleus) yang terdiri dari proton dan neutron.";

    [Header("Referensi UI")]
    // Seret objek ParticleInfoText dari Hierarchy ke kotak ini di Inspector
    public TextMeshProUGUI targetInfoText;

    // Fungsi bawaan Unity yang otomatis terpanggil saat objek diklik mouse
    private void OnMouseDown()
    {
        if (targetInfoText != null)
        {
            // Mengubah teks di layar menjadi informasi partikel ini
            targetInfoText.text = informasiPartikel;
        }
        else
        {
            Debug.LogWarning("Target Info Text belum diisi di Inspector!");
        }
    }
}