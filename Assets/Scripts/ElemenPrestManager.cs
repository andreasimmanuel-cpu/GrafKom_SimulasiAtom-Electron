using UnityEngine;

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
    }

    
    public void SetElementPreset(int index)
    {
        if (index < 0 || index >= presets.Length) return;

        ElementPreset selected = presets[index];
        Debug.Log("Unsur diubah ke: " + selected.elementName);

       
        for (int i = 0; i < protonObjects.Length; i++)
        {
            if (protonObjects[i] != null)
            {
                protonObjects[i].SetActive(i < selected.protonCount);
            }
        }

       
        for (int i = 0; i < neutronObjects.Length; i++)
        {
            if (neutronObjects[i] != null)
            {
                neutronObjects[i].SetActive(i < selected.neutronCount);
            }
        }

        
        for (int i = 0; i < electronObjects.Length; i++)
        {
            if (electronObjects[i] != null)
            {
                electronObjects[i].SetActive(i < selected.electronCount);
            }
        }

       
        for (int i = 0; i < orbitShells.Length; i++)
        {
            if (orbitShells[i] != null)
            {
                orbitShells[i].SetActive(i < selected.activeShells);
            }
        }
    }
}