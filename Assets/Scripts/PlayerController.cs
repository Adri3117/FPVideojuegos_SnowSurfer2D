
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float torqueAmount = 1f;
    [SerializeField] private float bootsSpeed = 35f;
    [SerializeField] private ParticleSystem snowEffect;
    [SerializeField] private ScoreManager scoreManager;

    // Escudo
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float shieldRecoveryForce = 3.5f;
    [SerializeField] private float shieldRecoveryTorque = 1.5f;

    // NUEVO: Power-up Pluma
    [SerializeField] private float featherGravityMultiplier = 0.45f;

    // NUEVO: HUD
    [SerializeField] private PowerUpHUD powerUpHUD;

    SurfaceEffector2D surfaceEffector2D;
    Rigidbody2D rb;

    float baseSpeed;
    float originalGravityScale;

    InputAction moveAction;
    Vector2 moveInput;

    float previousRotation;
    float totalRotation;
    int flipCount;

    int activePowerUpsCount;

    private bool hasShield = false;
    private bool hasX2 = false;
    private bool hasFeather = false;

    private bool canControlPlayer = true;

    public bool CanControlPlayer
    {
        get => canControlPlayer;
        set => canControlPlayer = value;
    }

    void Start()
    {
        // Activar personaje seleccionado
        transform.GetChild(0)
            .GetChild(PlayerPrefs.GetInt("SelectedCharacter", 0))
            .gameObject.SetActive(true);

        moveAction = InputSystem.actions.FindAction("Move");

        rb = GetComponent<Rigidbody2D>();

        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();

        baseSpeed = surfaceEffector2D.speed;

        // Guardar gravedad original
        originalGravityScale = rb.gravityScale;

        // El escudo empieza desactivado
        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (!canControlPlayer) return;

        PlayerTorque();
        BoostPlayer();
        CalculateFlips();
    }

    private void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);

        if (Math.Abs(totalRotation) > 340)
        {
            flipCount++;

            int points = flipCount * 100;

            // NUEVO: Multiplicador X2
            if (hasX2)
            {
                points *= 2;
            }

            scoreManager.AddScore(points);

            totalRotation = 0;
        }

        previousRotation = currentRotation;
    }

    void PlayerTorque()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        if (moveInput.x < 0)
        {
            rb.AddTorque(torqueAmount);
        }
        else if (moveInput.x > 0)
        {
            rb.AddTorque(-torqueAmount);
        }
    }

    void BoostPlayer()
    {
        if (moveInput.y > 0)
        {
            surfaceEffector2D.speed = bootsSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            snowEffect.Play();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            snowEffect.Stop();
        }
    }

    public void ApplyPowerUp(PowerUpScriptableObject powerUpData)
    {
        // ESCUDO
        if (powerUpData.PowerUpType == "Shield")
        {
            hasShield = true;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(true);
            }

            return;
        }

        // X2 DE PUNTUACIÓN
        if (powerUpData.PowerUpType == "X2")
        {
            hasX2 = true;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetX2Active(true);
            }

            return;
        }

        // PLUMA: REDUCIR GRAVEDAD
        if (powerUpData.PowerUpType == "Feather")
        {
            hasFeather = true;

            rb.gravityScale = originalGravityScale * featherGravityMultiplier;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetFeatherActive(true);
            }

            return;
        }

        // POWER-UP ORIGINAL: SPEED
        activePowerUpsCount++;

        if (powerUpData.PowerUpType == "Speed")
        {
            baseSpeed += powerUpData.PowerUpValue;
            bootsSpeed += powerUpData.PowerUpValue;
        }
    }

    public void DeactivatePowerUp(PowerUpScriptableObject powerUpData)
    {
        // DESACTIVAR ESCUDO
        if (powerUpData.PowerUpType == "Shield")
        {
            hasShield = false;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(false);
            }

            return;
        }

        // DESACTIVAR X2
        if (powerUpData.PowerUpType == "X2")
        {
            hasX2 = false;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetX2Active(false);
            }

            return;
        }

        // RESTAURAR GRAVEDAD DE LA PLUMA
        if (powerUpData.PowerUpType == "Feather")
        {
            hasFeather = false;

            rb.gravityScale = originalGravityScale;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetFeatherActive(false);
            }

            return;
        }

        // POWER-UP ORIGINAL: SPEED
        activePowerUpsCount--;

        if (activePowerUpsCount == 0)
        {
            if (powerUpData.PowerUpType == "Speed")
            {
                baseSpeed -= powerUpData.PowerUpValue;
                bootsSpeed -= powerUpData.PowerUpValue;
            }
        }
    }

    // CONSUMIR ESCUDO
    public bool TryConsumeShield()
    {
        if (!hasShield)
        {
            return false;
        }

        hasShield = false;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        return true;
    }

    // RECUPERACIÓN TRAS IMPACTO CON ESCUDO
    public void RecoverFromShieldHit()
    {
        if (rb == null) return;

        rb.AddForce(
            Vector2.up * shieldRecoveryForce,
            ForceMode2D.Impulse
        );

        float rotationDirection;

        if (moveInput.x < 0)
        {
            rotationDirection = 1f;
        }
        else if (moveInput.x > 0)
        {
            rotationDirection = -1f;
        }
        else if (Mathf.Abs(rb.angularVelocity) > 0.1f)
        {
            rotationDirection = Mathf.Sign(rb.angularVelocity);
        }
        else
        {
            rotationDirection = 1f;
        }

        rb.AddTorque(
            rotationDirection * shieldRecoveryTorque,
            ForceMode2D.Impulse
        );
    }
}
