using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoFantasma : MonoBehaviour
{
    [Header("Configuración de Cuerpo")]
    public CharacterController controller;
    public float velocidad = 5f;
    public float gravedad = -15f; // Fuerza de gravedad
    public float alturaSalto = 2f; // Qué tan alto salta

    [Header("Configuración de Cámara")]
    public Transform camaraTransform;
    public float sensibilidadX = 2f;
    public float sensibilidadY = 2f;
    public float suavizado = 15f; 

    [Header("Límites de Inclinación Vertical")]
    public float inclinacionMinima = -80f;
    public float inclinacionMaxima = 80f;

    private float rotacionXDestino = 0f;
    private float rotacionYDestino = 0f;
    private float rotacionActualX = 0f;
    private float rotacionActualY = 0f;

    private Vector3 velocidadVertical; // Guarda el impacto de la gravedad frame a frame

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        rotacionYDestino = transform.eulerAngles.y;
        rotacionActualY = rotacionYDestino;
    }

    void Update()
    {
        // --- 1. ROTACIÓN FLUIDA (RATÓN) ---
        if (Mouse.current != null)
        {
            Vector2 deltaRaton = Mouse.current.delta.ReadValue();
            float mouseX = deltaRaton.x * sensibilidadX * Time.deltaTime;
            float mouseY = deltaRaton.y * sensibilidadY * Time.deltaTime;

            rotacionYDestino += mouseX;
            rotacionXDestino -= mouseY;
            rotacionXDestino = Mathf.Clamp(rotacionXDestino, inclinacionMinima, inclinacionMaxima);

            rotacionActualX = Mathf.Lerp(rotacionActualX, rotacionXDestino, suavizado * Time.deltaTime);
            rotacionActualY = Mathf.Lerp(rotacionActualY, rotacionYDestino, suavizado * Time.deltaTime);

            transform.localRotation = Quaternion.Euler(0f, rotacionActualY, 0f); 
            camaraTransform.localRotation = Quaternion.Euler(rotacionActualX, 0f, 0f); 
            // Controlar la inclinación vertical de la cámara de manera fluida y suave en Unity
        }

        // --- 2. FÍSICAS DE GRAVEDAD Y SALTO ---
        // Si estamos en el suelo, reseteamos la fuerza de caída
        if (controller.isGrounded && velocidadVertical.y < 0)
        {
            velocidadVertical.y = -2f; // Mantener una pequeña fuerza hacia abajo para no flotar en rampas
        }

        // Detectar Salto (Barra Espaciadora de forma nativa en el New Input System)
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && controller.isGrounded)
        {
            // Fórmula física real para calcular la velocidad necesaria para alcanzar una altura
            velocidadVertical.y = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }

        // Aplicamos la gravedad acumulada a lo largo del tiempo
        velocidadVertical.y += gravedad * Time.deltaTime;

        // --- 3. MOVIMIENTO (TECLADO WASD) ---
        float x = 0f;
        float z = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) z = 1f;
            if (Keyboard.current.sKey.isPressed) z = -1f;
            if (Keyboard.current.dKey.isPressed) x = 1f;
            if (Keyboard.current.aKey.isPressed) x = -1f;
        }

        Vector3 direccion = (transform.right * x + transform.forward * z).normalized;
        
        // Mover horizontalmente
        controller.Move(direccion * velocidad * Time.deltaTime);
        
        // Mover verticalmente (Gravedad / Salto)
        controller.Move(velocidadVertical * Time.deltaTime);
    }
}