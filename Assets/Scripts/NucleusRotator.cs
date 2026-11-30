using UnityEngine;

public class NucleusRotator : MonoBehaviour
{
    [Header("Kecepatan Rotasi Inti")]
    public Vector3 rotationSpeed = new Vector3(15f, 35f, 10f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}   