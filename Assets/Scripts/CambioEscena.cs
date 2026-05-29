using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    [Tooltip("El nombre exacto de la escena a la que quieres ir (ej: Escena2 o Fin)")]
    public string nombreSiguienteEscena;

    // Detectar el portal en la Escena 1 (Físicas 3D)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
    }

    // Detectar el portal en la Escena 2 (Físicas 2D)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
    }
}