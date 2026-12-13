using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float vulnerableTime = 2f;          // segundos en rojo (los golpes en este tiempo sí hacen daño)
    [SerializeField] private float damageCooldown = 0.5f;        // margen tras recibir daño para no perder varias vidas de golpe
    [SerializeField] private Color vulnerableColor = Color.red;

    [Header("Sonidos (arrastra aquí los WAV/OGG de Bfxr)")]
    [SerializeField] private AudioClip jumpSound;      // al saltar
    [SerializeField] private AudioClip powerUpSound;   // al recoger un power up
    [SerializeField] private AudioClip hitSound;       // al chocar con un enemigo

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Animator animator;
    private AudioSource audioSource;   // el AudioSource del jugador, para los efectos

    private float horizontalInput;
    private bool jumpPressed;
    private float vulnerableTimer = 0f;
    private float damageCooldownTimer = 0f;
    private Color normalColor;

    // Los nombres deben coincidir EXACTAMENTE con los parámetros del Animator
    private static readonly int IsGroundedHash = Animator.StringToHash("isGrounded");
    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        normalColor = spriteRenderer.color;

        // Asegura que GameDataControl existe y ha contado los power ups antes de recoger ninguno
        _ = GameDataControl.Instance;
    }

    void Update()
    {
        // En pausa (Time.timeScale = 0) no leemos teclas: así no se gira ni guarda saltos
        if (Time.timeScale == 0f) return;

        ReadInput();

        if (damageCooldownTimer > 0f)
            damageCooldownTimer -= Time.deltaTime;

        if (vulnerableTimer > 0f)
        {
            vulnerableTimer -= Time.deltaTime;
            if (vulnerableTimer <= 0f)
                spriteRenderer.color = normalColor;   // pasan los 2s: vuelve a su color
        }

        AnimarJugador();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            if (TouchingGround())
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                PlaySound(jumpSound);
            }

            jumpPressed = false;
        }
    }

    void LateUpdate()
    {
        if (horizontalInput > 0f)
            spriteRenderer.flipX = false;
        else if (horizontalInput < 0f)
            spriteRenderer.flipX = true;
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            horizontalInput = 1f;
        else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            horizontalInput = -1f;

        if (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.wKey.wasPressedThisFrame ||
            keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }
    }

    private bool TouchingGround()
    {
        Vector2 origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y - 0.02f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.1f);

        return hit.collider != null && hit.collider.CompareTag("Ground");
    }

    private void AnimarJugador()
    {
        if (animator == null) return;

        animator.SetBool(IsGroundedHash, TouchingGround());
        animator.SetBool(IsRunningHash, horizontalInput != 0f);
    }

    // ---------- Colisiones: el jugador solo avisa, las reglas las lleva GameDataControl ----------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;

        PlaySound(hitSound);   // suena en cada choque con un enemigo

        if (vulnerableTimer <= 0f)
        {
            // Primer golpe: sin daño, pero te pones rojo y quedas vulnerable
            vulnerableTimer = vulnerableTime;
            spriteRenderer.color = vulnerableColor;
        }
        else if (damageCooldownTimer <= 0f)
        {
            // Golpes durante la vulnerabilidad: sí hacen daño
            damageCooldownTimer = damageCooldown;
            GameDataControl.Instance.LoseLife();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Goal"))
        {
            GameDataControl.Instance.WinGame();
        }
        else if (collision.CompareTag("powerup"))
        {
            GameDataControl.Instance.CollectPowerUp();
            PlaySound(powerUpSound);
            Destroy(collision.gameObject);   // el power up desaparece al tocarlo
        }
    }

    // ---------- Sonido ----------
    // PlayOneShot reproduce el efecto encima de lo que ya suene, sin cortarlo.
    // Si falta el AudioSource o el clip (aún no asignado en el Inspector), simplemente no suena.
    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}