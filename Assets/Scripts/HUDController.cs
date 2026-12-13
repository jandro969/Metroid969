using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;   // el mismo sistema de teclado que usa PlayerController

// HUD de la partida: muestra las vidas, los orbes y el tiempo.
// Este script solo ENSEÑA los datos. Las reglas del juego están en GameDataControl.
public class HUDController : MonoBehaviour
{
    [Header("Vidas")]
    public RectTransform heartsContainer;   // panel LivesPanel, donde van los corazones
    public Image heartTemplate;             
    public Sprite heartFull;                // dibujo de corazón lleno
    public Sprite heartEmpty;               // dibujo de corazón vacío
    public float heartSpacing = 21f;        // distancia entre un corazón y el siguiente

    [Header("Orbes")]
    public TextMeshProUGUI orbsText;
    public string orbsLabel = "<color=#68EEF2>ORBES</color> ";

    [Header("Tiempo")]
    public TextMeshProUGUI timerText;
    public float warningTime = 20f;         // segundos a partir de los que el reloj parpadea
    public float blinkSpeed = 6f;
    public Color normalColor = new Color(0.957f, 0.890f, 0.816f);   // crema
    public Color warningColor = new Color(0.910f, 0.110f, 0.612f);  // magenta

    [Header("Textos")]
    public Color outlineColor = new Color(0.231f, 0.067f, 0.345f);  // índigo

    [Header("Pausa")]
    public GameObject pausePanel;           // menú de pausa (PausePanel)

    private List<Image> hearts = new List<Image>();   // corazones creados
    private GameDataControl gameData;                 // de aquí leemos vidas, orbes y tiempo
    private bool isPaused = false;                    // true mientras el juego está en pausa

    void Start()
    {
        gameData = GameDataControl.Instance;

        // Al entrar en el nivel el juego siempre empieza sin pausa
        Time.timeScale = 1f;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // El corazón de ejemplo no se ve: solo sirve para hacer copias
        if (heartTemplate != null)
            heartTemplate.gameObject.SetActive(false);

        // Borde oscuro en los textos para que se lean bien sobre el escenario
        if (orbsText != null)
        {
            orbsText.outlineWidth = 0.2f;
            orbsText.outlineColor = outlineColor;
        }
        if (timerText != null)
        {
            timerText.outlineWidth = 0.2f;
            timerText.outlineColor = outlineColor;
        }
    }

    void Update()
    {
        // ESC pausa el juego, y si ya está pausado lo reanuda
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        UpdateLives();
        UpdateOrbs();
        UpdateTimer();
    }

    // ---------- Pausa ----------
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;               // el tiempo del juego se para: físicas, enemigos, reloj y animaciones
        if (pausePanel != null)
            pausePanel.SetActive(true);    // se enseña el menú de pausa
    }

    // Lo llama la tecla ESC y también el botón CONTINUAR
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;               // el tiempo vuelve a su velocidad normal
        if (pausePanel != null)
            pausePanel.SetActive(false);   // se esconde el menú de pausa
    }

    void UpdateLives()
    {
        if (heartsContainer == null || heartTemplate == null) return;

        int lives = gameData.Lives;
        // Huecos: las vidas iniciales, o más si los orbes han dado vidas extra
        int slots = Mathf.Max(gameData.InitialLives, lives);

        // Si faltan corazones, copiamos el de ejemplo y lo colocamos a la derecha del anterior
        while (hearts.Count < slots)
        {
            Image newHeart = Instantiate(heartTemplate, heartsContainer);
            RectTransform heartRect = newHeart.GetComponent<RectTransform>();
            heartRect.anchoredPosition = new Vector2(8f + hearts.Count * heartSpacing, 0f);
            hearts.Add(newHeart);
        }

        // Lleno si es una vida que tenemos, vacío si es una vida perdida
        for (int i = 0; i < hearts.Count; i++)
        {
            hearts[i].gameObject.SetActive(i < slots);

            if (i < lives)
                hearts[i].sprite = heartFull;
            else
                hearts[i].sprite = heartEmpty;
        }

        // El panel se hace más ancho o más estrecho según los corazones
        float width = 16f + slots * heartSpacing - 3f;
        heartsContainer.sizeDelta = new Vector2(width, heartsContainer.sizeDelta.y);
    }

    void UpdateOrbs()
    {
        if (orbsText == null) return;

        orbsText.text = orbsLabel + gameData.PowerUpsCollected + "/" + gameData.TotalPowerUps;
    }

    void UpdateTimer()
    {
        if (timerText == null) return;

        float timeLeft = gameData.TimeRemaining;

        // Redondeamos hacia arriba: se ve 02:00 al empezar y 00:00 al acabar
        int totalSeconds = Mathf.CeilToInt(timeLeft);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");

        // Color del reloj
        if (timeLeft <= 0f)
        {
            timerText.color = warningColor;
        }
        else if (timeLeft <= warningTime)
        {
            // Mathf.Sin va de -1 a 1; lo pasamos a 0..1 para mezclar los dos colores poco a poco
            float blink = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;
            timerText.color = Color.Lerp(normalColor, warningColor, blink);
        }
        else
        {
            timerText.color = normalColor;
        }
    }
}
