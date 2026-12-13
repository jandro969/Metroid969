using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// Pantalla de presentación: enseña el logo unos segundos y pasa al menú.
// Va en la escena "Logo", que es la primera del Build Settings.
public class LogoScreen : MonoBehaviour
{
    public float showTime = 3f;          // segundos que se ve el logo
    public string nextScene = "Menu";    // escena a la que se pasa después

    private bool loading = false;        // para no cargar la escena dos veces

    void Start()
    {
        // Dentro de 'showTime' segundos, Unity llamará a LoadNextScene
        Invoke("LoadNextScene", showTime);
    }

    void Update()
    {
        // Si el jugador pulsa cualquier tecla o clic, se salta el logo
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            LoadNextScene();
    }

    void LoadNextScene()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextScene);
    }
}
