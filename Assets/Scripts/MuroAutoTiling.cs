using UnityEngine;

// Esta etiqueta de arriba es magia pura: hace que el script funcione 
// mientras diseñas en la pestaña Scene, ¡sin necesidad de darle al botón Play!
[ExecuteInEditMode] 
public class MuroAutoTiling : MonoBehaviour
{
    [Tooltip("Ajusta esto si la textura se ve muy grande o muy pequeña por defecto")]
    public float tamañoTextura = 1f;

    private Vector3 escalaAnterior;

    void Update()
    {
        // Solo recalculamos las matemáticas si detectamos que estiraste el muro.
        // Así ahorramos muchísimos recursos del procesador.
        if (transform.localScale != escalaAnterior)
        {
            ActualizarTiling();
            escalaAnterior = transform.localScale;
        }
    }

    void ActualizarTiling()
    {
        Renderer render = GetComponent<Renderer>();
        if (render == null) return;

        // El PropertyBlock nos permite cambiar el Tiling de este muro en específico
        // sin alterar el material original de tu carpeta Project ni duplicarlo en memoria.
        MaterialPropertyBlock propBlock = new MaterialPropertyBlock();
        render.GetPropertyBlock(propBlock);

        // Tomamos la escala actual de tu muro (X para el ancho, Y para el alto)
        float tilingX = transform.localScale.x / tamañoTextura;
        float tilingY = transform.localScale.y / tamañoTextura; 

        // En URP (Universal Render Pipeline), la textura principal se llama "_BaseMap" 
        // y se le añade "_ST" (Scale/Translate) para modificar su Tiling.
        propBlock.SetVector("_BaseMap_ST", new Vector4(tilingX, tilingY, 0, 0));
        
        // Si tu muro tiene Normal Maps (relieve), también los escalamos para que coincidan
        propBlock.SetVector("_BumpMap_ST", new Vector4(tilingX, tilingY, 0, 0));

        // Aplicamos los cambios visuales
        render.SetPropertyBlock(propBlock);
    }
}