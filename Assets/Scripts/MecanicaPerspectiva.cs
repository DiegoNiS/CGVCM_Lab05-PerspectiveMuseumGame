using UnityEngine;
using UnityEngine.InputSystem;

public class MecanicaPerspectiva : MonoBehaviour
{
    [Header("Configuración Base")]
    public Transform camaraPrincipal;
    public LayerMask capaEntorno; // Asegúrate de asignar las capas de paredes/piso aquí
    public float distanciaMaximaRaycast = 100f;
    
    [Header("Ajustes de Soltado")]
    [Tooltip("Fuerza hacia adelante para romper el rozamiento al soltar")]
    public float fuerzaDespegue = 2f; 

    private GameObject objetoSujetado;
    private Rigidbody rbObjeto;
    
    // Referencias al Quick Outline
    private Outline outlineActual;
    private Outline outlineSujetado;

    // Variables matemáticas
    private float distanciaOriginal;
    private Vector3 escalaOriginal;
    private float volumenObjeto; // Usado para calcular el empuje

    void Update()
    {
        ManejarHoverOutline();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (objetoSujetado == null) IntentarAgarrar();
            else SoltarObjeto();
        }

        if (objetoSujetado != null) ManejarPerspectiva();
    }

    void ManejarHoverOutline()
    {
        if (objetoSujetado != null) return;

        RaycastHit hit;
        if (Physics.Raycast(camaraPrincipal.position, camaraPrincipal.forward, out hit, distanciaMaximaRaycast))
        {
            Outline outline = hit.collider.GetComponentInParent<Outline>();

            if (outline != null)
            {
                if (outlineActual != null && outlineActual != outline) outlineActual.enabled = false;
                
                outlineActual = outline;
                outlineActual.enabled = true;
                outlineActual.OutlineColor = Color.white;
                outlineActual.OutlineWidth = 3f; 
            }
            else ApagarOutlineActual();
        }
        else ApagarOutlineActual();
    }

    void IntentarAgarrar()
    {
        RaycastHit hit;
        if (Physics.Raycast(camaraPrincipal.position, camaraPrincipal.forward, out hit, distanciaMaximaRaycast))
        {
            if (hit.collider.CompareTag("Interactivo"))
            {
                objetoSujetado = hit.collider.gameObject;
                rbObjeto = objetoSujetado.GetComponent<Rigidbody>();

                if (rbObjeto != null)
                {
                    rbObjeto.isKinematic = true;
                    // Desactivamos la detección de colisiones mientras lo sostenemos para optimizar
                    rbObjeto.detectCollisions = false; 
                }

                distanciaOriginal = Vector3.Distance(camaraPrincipal.position, objetoSujetado.transform.position);
                escalaOriginal = objetoSujetado.transform.localScale;
                
                // Calculamos el volumen para saber cuánto empujar (esferas funcionan mejor)
                Collider col = objetoSujetado.GetComponent<Collider>();
                volumenObjeto = col != null ? col.bounds.extents.magnitude : 1f;

                outlineSujetado = objetoSujetado.GetComponentInParent<Outline>();
                if (outlineSujetado != null)
                {
                    outlineSujetado.enabled = true;
                    outlineSujetado.OutlineColor = Color.cyan; 
                    outlineSujetado.OutlineWidth = 8f; 
                }
            }
        }
    }

    void ManejarPerspectiva()
    {
        RaycastHit hit;
        float distanciaFinal = distanciaMaximaRaycast * 0.5f; // Distancia por defecto si no choca
        Vector3 puntoImpacto = camaraPrincipal.position + camaraPrincipal.forward * distanciaFinal;
        Vector3 vectorNormal = Vector3.up; // Normal por defecto hacia arriba

        // 1. Lanzamos el Raycast
        if (Physics.Raycast(camaraPrincipal.position, camaraPrincipal.forward, out hit, distanciaMaximaRaycast, capaEntorno))
        {
            puntoImpacto = hit.point;
            distanciaFinal = hit.distance;
            vectorNormal = hit.normal; // Usamos la normal real de la pared/piso
        }

        // 2. LA MAGIA: Calculamos Escala Dinámica (siempre se ejecuta)
        float multiplicadorEscala = distanciaFinal / distanciaOriginal;
        // Limitamos para que no se haga invisible o infinitamente grande
        multiplicadorEscala = Mathf.Clamp(multiplicadorEscala, 0.01f, 50f); 
        objetoSujetado.transform.localScale = escalaOriginal * multiplicadorEscala;

        // 3. LA SOLUCIÓN: Posicionamiento con Empuje de Normal
        // Usamos el volumen escalado para empujar
        float empujeFinal = volumenObjeto * multiplicadorEscala * 0.51f; // 0.51 para asegurar separación
        objetoSujetado.transform.position = puntoImpacto + (vectorNormal * empujeFinal);

        // Opcional: Mantener rotación (ayuda con la ilusión en prismas)
        objetoSujetado.transform.rotation = camaraPrincipal.rotation;
    }

    void SoltarObjeto()
    {
        if (rbObjeto != null)
        {
            rbObjeto.isKinematic = false;
            rbObjeto.detectCollisions = true; // Reactivamos colisiones

            // --- LA SOLUCIÓN AL PEGADO: Un minipatadón hacia adelante ---
            // Esto rompe cualquier rozamiento estático instantáneamente.
            Vector3 direccionEmpuje = camaraPrincipal.forward;
            rbObjeto.AddForce(direccionEmpuje * fuerzaDespegue, ForceMode.Impulse);
        }
        
        if (outlineSujetado != null)
        {
            outlineSujetado.enabled = false;
            outlineSujetado = null;
        }

        objetoSujetado = null;
        ApagarOutlineActual();
    }

    void ApagarOutlineActual()
    {
        if (outlineActual != null)
        {
            outlineActual.enabled = false;
            outlineActual = null;
        }
    }
}