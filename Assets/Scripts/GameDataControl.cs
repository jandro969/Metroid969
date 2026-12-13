using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Centro de control del juego. Persiste entre escenas y guarda:
/// vidas, puntuación, tiempo, resultado (victoria/derrota) y navegación entre escenas.
/// Acceso desde cualquier script: GameDataControl.Instance
/// Si no existe en la escena, se crea solo.
/// </summary>
public class GameDataControl : MonoBehaviour
{
    // ---------- Singleton ----------
    private static GameDataControl instance;

    public static GameDataControl Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameDataControl>();
                if (instance == null)
                {
                    GameObject go = new GameObject("GameDataControl");
                    instance = go.AddComponent<GameDataControl>();
                }
            }
            return instance;
        }
    }

    // Por si tienes desactivado el "Domain Reload" en el editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => instance = null;

    // ---------- Configuración (editable en el Inspector) ----------
    [Header("Reglas de la partida")]
    [SerializeField] private int initialLives = 3;
    [SerializeField] private float timeLevel = 120f;
    [SerializeField] private int pointsPerLife = 100;

    [Header("Nombres de escena")]
    [SerializeField] private string menuScene = "Menu";
    [SerializeField] private string levelScene = "Level1";
    [SerializeField] private string level2Scene = "Level2";
    [SerializeField] private string creditsScene = "Credits";
    [SerializeField] private string endScene = "EndLevel";

    // ---------- Estado ----------
    private int lives;
    private int score;
    private bool hasWon;
    private bool isPlaying;
    private bool timeUp;          // la partida terminó porque se acabó el tiempo
    private float timeWasted;
    private int powerUpsCollected;
    private int totalPowerUps;

    public int PowerUpsCollected => powerUpsCollected;
    public int TotalPowerUps => totalPowerUps;
    public bool AllPowerUpsCollected => powerUpsCollected >= totalPowerUps;
    public int Lives => lives;
    public int InitialLives => initialLives;
    public int Score => score;
    public bool HasWon => hasWon;
    public bool IsPlaying => isPlaying;
    public float TimeRemaining => Mathf.Max(0f, timeLevel - timeWasted);

    // ---------- Ciclo de vida ----------
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    private void Update()
    {
        if (!isPlaying) return;

        timeWasted += Time.deltaTime;

        // Se acabó el tiempo: misma pantalla de fin que al perder todas las vidas
        if (TimeRemaining <= 0f)
        {
            timeUp = true;
            LoseGame();
        }
    }

    // Cada vez que entras al nivel empieza una partida nueva (también si lo lanzas directo desde el editor)
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ninguna escena empieza en pausa (por si se salió del juego desde el menú de pausa)
        Time.timeScale = 1f;

        if (scene.name == levelScene)
            BeginRun();
        else if (scene.name == level2Scene)
            BeginNextLevel();
        else
            isPlaying = false;
    }

    // Partida nueva desde el primer nivel
    private void BeginRun()
    {
        lives = initialLives;
        score = 0;
        StartLevel();
    }

    // Siguiente nivel: se conservan las vidas que traía el jugador
    private void BeginNextLevel()
    {
        if (lives <= 0)
            lives = initialLives;   // por si se abre Level2 directamente desde el editor
        StartLevel();
    }

    // Lo que se reinicia en cada nivel: tiempo y orbes
    private void StartLevel()
    {
        hasWon = false;
        timeUp = false;
        timeWasted = 0f;
        powerUpsCollected = 0;
        // Cuenta los power ups que hay en el mapa (objetos con tag "powerup")
        totalPowerUps = GameObject.FindGameObjectsWithTag("powerup").Length;
        isPlaying = true;
        Debug.Log("Power ups en el mapa: " + totalPowerUps);
    }

    // ---------- Reglas del juego ----------
    /// <summary>Recoger un power up: suma una vida y cuenta para el objetivo de victoria.</summary>
    public void CollectPowerUp()
    {
        if (!isPlaying) return;

        powerUpsCollected++;
        lives++;
        Debug.Log("Power ups: " + powerUpsCollected + "/" + totalPowerUps + " | Vidas: " + lives);
    }

    /// <summary>Resta una vida. Si se acaban, termina la partida.</summary>
    public void LoseLife()
    {
        if (!isPlaying) return;

        lives--;
        Debug.Log("Vidas restantes: " + lives);

        if (lives <= 0)
            LoseGame();
    }

    /// <summary>Intenta ganar. Solo funciona si se han recogido todos los power ups. Devuelve true si ganas.</summary>
    public bool WinGame()
    {
        if (!isPlaying) return false;   // evita que el trigger de meta se procese dos veces

        if (!AllPowerUpsCollected)
        {
            Debug.Log("Te faltan " + (totalPowerUps - powerUpsCollected) + " power ups para poder ganar");
            return false;
        }

        score = lives * pointsPerLife + (int)TimeRemaining;
        hasWon = true;
        isPlaying = false;
        SceneManager.LoadScene(endScene);
        return true;
    }

    public void LoseGame()
    {
        if (!isPlaying) return;

        hasWon = false;
        isPlaying = false;
        SceneManager.LoadScene(endScene);
    }

    public string GetEndMessage()
    {
        if (hasWon) return "HAS GANADO!!! PUNTUACIÓN: " + score;
        return timeUp ? "SE ACABÓ EL TIEMPO" : "UPS...HAS PERDIDO";
    }

    // ---------- Navegación entre escenas ----------
    public void StartNewGame() => SceneManager.LoadScene(levelScene);
    public void GoToMenu() => SceneManager.LoadScene(menuScene);
    public void GoToCredits() => SceneManager.LoadScene(creditsScene);

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}