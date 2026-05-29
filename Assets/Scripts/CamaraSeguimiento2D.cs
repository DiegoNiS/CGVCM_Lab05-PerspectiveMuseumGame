using UnityEngine;

public class CamaraSeguimiento2D : MonoBehaviour
{
    public Transform objetivo; // Arrastra a tu fantasma aquí
    public Vector3 offset = new Vector3(0, 2, -10); // Distancia de la cámara
    public float suavizado = 5f;

    void LateUpdate()
    {
        if (objetivo != null)
        {
            Vector3 posicionDeseada = objetivo.position + offset;
            // Lerp hace que el movimiento sea fluido como en juegos profesionales
            transform.position = Vector3.Lerp(transform.position, posicionDeseada, suavizado * Time.deltaTime);
        }
    }
}