using UnityEngine;

public class ObjetoInteractivo : MonoBehaviour
{
    [Tooltip("Arrastra aquí el objeto hijo que hace de outline")]
    public GameObject glowOutline;
    
    private MeshRenderer outlineRenderer;

    void Start()
    {
        if (glowOutline != null)
        {
            outlineRenderer = glowOutline.GetComponent<MeshRenderer>();
            glowOutline.SetActive(false); // Empezamos invisible
        }
    }

    // El objeto se encarga de cambiar su propio estado de forma segura
    public void ControlarOutline(bool activar, Material mat = null)
    {
        if (glowOutline != null)
        {
            glowOutline.SetActive(activar);
            if (activar && mat != null && outlineRenderer != null)
            {
                outlineRenderer.material = mat;
            }
        }
    }
}