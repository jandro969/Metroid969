using UnityEngine;
using UnityEngine.SceneManagement;

// Puerta que lleva al siguiente nivel.
// Necesita un Collider2D marcado como "Is Trigger" en el mismo objeto.
public class LevelDoor : MonoBehaviour
{
    public string nextScene = "Level2";   // nombre EXACTO de la escena a cargar (debe estar en Build Settings)
    public float delay = 0.5f;            // pequeña espera antes de cambiar de escena

    private bool opened = false;          // evita que la puerta se active dos veces

    // Unity llama a este método cuando algo entra en el trigger de la puerta
    void OnTriggerEnter2D(Collider2D other)
    {
        // Solo reacciona al jugador, y solo una vez
        if (!other.CompareTag("Player") || opened) return;

        // Igual que la meta: hay que tener todos los orbes para pasar
        if (!GameDataControl.Instance.AllPowerUpsCollected)
        {
            Debug.Log("La puerta está cerrada: te faltan orbes");
            return;
        }

        opened = true;
        Invoke("LoadNextLevel", delay);   // espera 'delay' segundos y luego llama a LoadNextLevel
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(nextScene);
    }
}
