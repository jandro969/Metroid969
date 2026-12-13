using UnityEngine;

// Caballero: NPC ambiental. Está "apagado" y, cuando el jugador se acerca,
// se le encienden los ojos y empieza su animación de llamas.
// Necesita en el mismo objeto: Animator (con Caballero.controller) y un Collider2D con "Is Trigger".
public class CaballeroNPC : MonoBehaviour
{
    private Animator animator;       // el Animator del Caballero
    private bool encendido = false;  // para encenderlo solo una vez

    // Awake se ejecuta al crear el objeto, antes que Start: así la referencia ya está lista
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // El jugador ha entrado en la zona (el círculo del CircleCollider2D)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (encendido || !other.CompareTag("Player")) return;

        encendido = true;
        if (animator != null)
            animator.SetTrigger("encender");   // Apagado -> Encendido -> Idle (llamas en bucle)
    }
}
