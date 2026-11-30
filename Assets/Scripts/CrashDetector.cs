
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] private float crashDelay = 1f;
    [SerializeField] private ParticleSystem crashEffect;

    // NUEVO: Tiempo de protección después de consumir el escudo
    [SerializeField] private float shieldRecoveryProtection = 0.8f;

    PlayerController playerController;

    // Contador de protección
    private float recoveryTimer = 0f;

    void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
    }

    // NUEVO: Controlar el tiempo de recuperación
    void Update()
    {
        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.deltaTime;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (other.gameObject.layer == layerIndex)
        {
            // Evitar impactos durante la recuperación del escudo
            if (recoveryTimer > 0f)
            {
                return;
            }

            // Si tiene escudo, absorbe el impacto
            if (playerController.TryConsumeShield())
            {
                // Aplicar recuperación únicamente al consumir el escudo
                playerController.RecoverFromShieldHit();

                // Activar protección temporal
                recoveryTimer = shieldRecoveryProtection;

                return;
            }

            // FUNCIONALIDAD ORIGINAL: morir si no tiene escudo
            playerController.CanControlPlayer = false;
            crashEffect.Play();

            Invoke(nameof(ReloadScene), crashDelay);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
