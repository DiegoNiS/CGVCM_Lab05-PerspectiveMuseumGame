using UnityEngine;
using UnityEngine.InputSystem;

public class Movimiento2D : MonoBehaviour
{
    public float velocidad = 7f;
    public float fuerzaSalto = 12f;
    
    private Rigidbody2D rb;
    private bool enSuelo = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. Leer movimiento horizontal (Teclas A y D, o Flechas)
        float x = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x = 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x = -1f;
        }

        // Aplicar velocidad horizontal sin afectar la caída (gravedad)
        rb.linearVelocity = new Vector2(x * velocidad, rb.linearVelocity.y);

        // 2. Voltear el modelo 3D del fantasma para que mire hacia donde camina
        if (x > 0) transform.rotation = Quaternion.Euler(0, 0, 0); // Mira a la derecha
        else if (x < 0) transform.rotation = Quaternion.Euler(0, 180, 0); // Mira a la izquierda

        // 3. Salto
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            enSuelo = false; // Evita saltar en el aire
        }
    }

    // Detectar si tocamos el piso o un mueble (física 2D)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Comprobamos que chocamos con algo que está debajo de nosotros (el suelo/mueble)
        if (collision.contacts[0].normal.y > 0.5f)
        {
            enSuelo = true;
        }
    }
}