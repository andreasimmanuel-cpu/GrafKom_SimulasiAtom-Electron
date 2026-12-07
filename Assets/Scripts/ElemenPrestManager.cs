using UnityEngine;
using TMPro;

public class ElementPresetManager : MonoBehaviour
{
    [System.Serializable]
    public struct ElementPreset
    {
        public string elementName;
        public int protonCount;
        public int neutronCount;
        public int electronCount;
        public int activeShells;
    }

    [Header("Daftar Preset Unsur")]
    public ElementPreset[] presets;

    [Header("Referensi Objek di Scene")]
    public GameObject[] protonObjects;
    public GameObject[] neutronObjects;
    public GameObject[] electronObjects;
    public GameObject[] orbitShells;

    [Header("Highlight Elektron Valensi")]
    public Material normalElectronMaterial;
    public Material valenceElectronMaterial;
    private bool isValenceHighlighted = false;

    [Header("UI Informasi Unsur")]
    public TMP_Text elementInfoText;

    void Start()
    {
        ShowAllNormal();
    }

    public void ShowAllNormal()
    {
        foreach (var p in protonObjects) if (p != null) p.SetActive(true);
        foreach (var n in neutronObjects) if (n != null) n.SetActive(true);
        foreach (var e in electronObjects) if (e != null) e.SetActive(true);
        foreach (var s in orbitShells) if (s != null) s.SetActive(true);

        isValenceHighlighted = false;
        UpdateValenceHighlight();
        UpdateFullModeHUD();
    }

    public void SetElementPreset(int index)
    {
        if (index < 0 || index >= presets.Length) return;

        ElementPreset selected = presets[index];
        Debug.Log("Unsur diubah ke: " + selected.elementName);

        for (int i = 0; i < protonObjects.Length; i++)
        {
            if (protonObjects[i] != null)
                protonObjects[i].SetActive(i < selected.protonCount);
        }

        for (int i = 0; i < neutronObjects.Length; i++)
        {
            if (neutronObjects[i] != null)
                neutronObjects[i].SetActive(i < selected.neutronCount);
        }

        for (int i = 0; i < electronObjects.Length; i++)
        {
            if (electronObjects[i] != null)
                electronObjects[i].SetActive(i < selected.electronCount);
        }

        for (int i = 0; i < orbitShells.Length; i++)
        {
            if (orbitShells[i] != null)
                orbitShells[i].SetActive(i < selected.activeShells);
        }

        UpdateValenceHighlight();
        UpdateElementHUD(selected);
    }

    public void ToggleValenceHighlight()
    {
        isValenceHighlighted = !isValenceHighlighted;
        UpdateValenceHighlight();
    }

    public void UpdateValenceHighlight()
    {
        if (electronObjects == null || normalElectronMaterial == null) return;

        // Cari kulit aktif terluar yang memiliki minimal 1 elektron aktif
        Transform outermostOccupiedShell = null;
        if (orbitShells != null)
        {
            for (int i = orbitShells.Length - 1; i >= 0; i--)
            {
                if (orbitShells[i] == null || !orbitShells[i].activeInHierarchy) continue;

                bool hasActiveElectron = false;
                foreach (GameObject e in electronObjects)
                {
                    if (e != null && e.activeInHierarchy && e.transform.IsChildOf(orbitShells[i].transform))
                    {
                        hasActiveElectron = true;
                        break;
                    }
                }

                if (hasActiveElectron)
                {
                    outermostOccupiedShell = orbitShells[i].transform;
                    break;
                }
            }
        }

        foreach (GameObject electron in electronObjects)
        {
            if (electron == null || !electron.activeInHierarchy) continue;

            Renderer rend = electron.GetComponentInChildren<Renderer>();
            if (rend == null) continue;

            bool isOuter = (outermostOccupiedShell != null && electron.transform.IsChildOf(outermostOccupiedShell));
            if (isValenceHighlighted && isOuter && valenceElectronMaterial != null)
            {
                rend.material = valenceElectronMaterial;
            }
            else
            {
                rend.material = normalElectronMaterial;
            }
        }
    }

    private void UpdateElementHUD(ElementPreset preset)
    {
        if (elementInfoText == null) return;

        string konfigurasi = BuildElectronConfiguration(preset.electronCount, preset.activeShells);

        elementInfoText.text =
            "Nama Unsur: " + preset.elementName + "\n" +
            "Nomor Atom: " + preset.protonCount + "\n" +
            "Konfigurasi Elektron: " + konfigurasi;
    }

    private void UpdateFullModeHUD()
    {
        if (elementInfoText == null) return;

        elementInfoText.text =
            "Nama Unsur: Mode Penuh\n" +
            "Nomor Atom: -\n" +
            "Konfigurasi Elektron: Semua partikel aktif (10p, 10n, 10e)";
    }

    private string BuildElectronConfiguration(int totalElectrons, int activeShells)
    {
        if (totalElectrons <= 0) return "0 elektron";

        string[] shellNames = { "K", "L", "M", "N", "O" };
        int[] shellCapacities = { 2, 8, 18, 32, 32 };

        int remaining = totalElectrons;
        int maxCount = activeShells > 0 ? Mathf.Min(activeShells, shellNames.Length) : shellNames.Length;
        string result = "";

        for (int i = 0; i < maxCount; i++)
        {
            if (remaining <= 0) break;

            int electronsInShell = Mathf.Min(remaining, shellCapacities[i]);
            remaining -= electronsInShell;

            if (result.Length > 0) result += ", ";
            result += shellNames[i] + " = " + electronsInShell;
        }

        if (remaining > 0)
        {
            if (result.Length > 0) result += ", ";
            result += "Sisa = " + remaining;
        }

        return result;
    }
}