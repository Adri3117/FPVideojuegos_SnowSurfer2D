
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float torqueAmount = 1f;
    [SerializeField] private float jumpForce = 5.5f;

    [SerializeField] private ParticleSystem snowEffect;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Escudo")]
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float shieldRecoveryVerticalSpeed = 2.5f;
    [SerializeField] private float shieldRecoveryTorque = 1.5f;

    [Header("Pluma")]
    [SerializeField] private float featherGravityMultiplier = 0.45f;

    [Header("HUD")]
    [SerializeField] private PowerUpHUD powerUpHUD;

    private SurfaceEffector2D surfaceEffector2D;
    private Rigidbody2D rb;

    private float baseSpeed;
    private float originalGravityScale;

    private InputAction moveAction;
    private Vector2 moveInput;

    private float previousVerticalInput;

    private float previousRotation;
    private float totalRotation;
    private int flipCount;

    private int activePowerUpsCount;

    private bool hasShield = false;
    private bool hasX2 = false;
    private bool hasFeather = false;

    private bool canControlPlayer = true;
    private bool isGrounded = false;

    private HashSet<Collider2D> floorContacts =
        new HashSet<Collider2D>();

    public bool CanControlPlayer
    {
        get => canControlPlayer;
        set => canControlPlayer = value;
    }

    void Start()
    {
        // SELECCIONAR PERSONAJE
        Transform charactersParent = transform.GetChild(0);

        int selectedCharacter =
            PlayerPrefs.GetInt("SelectedCharacter", 0);

        if (selectedCharacter < 0 ||
            selectedCharacter >= charactersParent.childCount)
        {
            selectedCharacter = 0;
        }

        for (int i = 0; i < charactersParent.childCount; i++)
        {
            bool isSelected = (i == selectedCharacter);

            charactersParent.GetChild(i).gameObject.SetActive(isSelected);
        }

        Debug.Log("Personaje seleccionado: " + selectedCharacter);

        // INPUT
        moveAction = InputSystem.actions.FindAction("Move");

        rb = GetComponent<Rigidbody2D>();

        surfaceEffector2D =
            FindAnyObjectByType<SurfaceEffector2D>();

        baseSpeed = surfaceEffector2D.speed;

        originalGravityScale = rb.gravityScale;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (!canControlPlayer) return;

        // LEER INPUT
        moveInput = moveAction.ReadValue<Vector2>();

        JumpPlayer();
        CalculateFlips();
    }

    // FÍSICAS A FRECUENCIA FIJA
    void FixedUpdate()
    {
        if (!canControlPlayer) return;

        PlayerTorque();
    }

    // SALTO
    void JumpPlayer()
    {
        bool jumpPressed =
            moveInput.y > 0 && previousVerticalInput <= 0;

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            isGrounded = false;
            floorContacts.Clear();

            if (snowEffect != null)
            {
                snowEffect.Stop();
            }
        }

        previousVerticalInput = moveInput.y;
    }

    // PUNTUACIÓN POR VOLTERETAS
    private void CalculateFlips()
    {
        float currentRotation =
            transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(
            previousRotation,
            currentRotation
        );

        if (Math.Abs(totalRotation) > 340)
        {
            flipCount++;

            int points = flipCount * 100;

            if (hasX2)
            {
                points *= 2;
            }

            scoreManager.AddScore(points);

            totalRotation = 0;
        }

        previousRotation = currentRotation;
    }

    // CONTROL DE VOLTERETAS
    void PlayerTorque()
    {
        if (moveInput.x < 0)
        {
            rb.AddTorque(torqueAmount);
        }
        else if (moveInput.x > 0)
        {
            rb.AddTorque(-torqueAmount);
        }
    }

    // COLISIONES CON EL SUELO
    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            floorContacts.Add(collision.collider);
            isGrounded = true;

            if (snowEffect != null)
            {
                snowEffect.Play();
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            floorContacts.Add(collision.collider);
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            floorContacts.Remove(collision.collider);

            isGrounded = floorContacts.Count > 0;

            if (!isGrounded && snowEffect != null)
            {
                snowEffect.Stop();
            }
        }
    }

    // ACTIVAR POWER-UPS
    public void ApplyPowerUp(PowerUpScriptableObject powerUpData)
    {
        if (powerUpData.PowerUpType == "Shield")
        {
            hasShield = true;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(true);
            }

            return;
        }

        if (powerUpData.PowerUpType == "X2")
        {
            hasX2 = true;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetX2Active(true);
            }

            return;
        }

        if (powerUpData.PowerUpType == "Feather")
        {
            hasFeather = true;

            rb.gravityScale =
                originalGravityScale * featherGravityMultiplier;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetFeatherActive(true);
            }

            return;
        }

        activePowerUpsCount++;

        if (powerUpData.PowerUpType == "Speed")
        {
            baseSpeed += powerUpData.PowerUpValue;
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    // DESACTIVAR POWER-UPS
    public void DeactivatePowerUp(PowerUpScriptableObject powerUpData)
    {
        if (powerUpData.PowerUpType == "Shield")
        {
            hasShield = false;

            if (shieldVisual != null)
            {
                shieldVisual.SetActive(false);
            }

            return;
        }

        if (powerUpData.PowerUpType == "X2")
        {
            hasX2 = false;

            if (powerUpHUD != null)
            {
                powerUpHUD.SetX2Active(false);
            }

            return;
        }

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

        activePowerUpsCount--;

        if (activePowerUpsCount == 0)
        {
            if (powerUpData.PowerUpType == "Speed")
            {
                baseSpeed -= powerUpData.PowerUpValue;
                surfaceEffector2D.speed = baseSpeed;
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

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            shieldRecoveryVerticalSpeed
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
