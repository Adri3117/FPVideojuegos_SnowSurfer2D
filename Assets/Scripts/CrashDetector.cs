
using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] private float crashDelay = 1f;
    [SerializeField] private ParticleSystem crashEffect;

    [SerializeField] private float shieldRecoveryProtection = 0.8f;

    private PlayerController playerController;

    private float recoveryTimer = 0f;

    void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
    }

    void Update()
    {
        if (recoveryTimer > 0f)
        {
            recoveryTimer -= Time.deltaTime;
        }
    }

    // DETECCIÓN ORIGINAL DEL SUELO MEDIANTE TRIGGER
    void OnTriggerEnter2D(Collider2D other)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (other.gameObject.layer == layerIndex)
        {
            HandleImpact();
        }
    }

    // DETECCIÓN DE ENEMIGOS MEDIANTE COLISIÓN FÍSICA
    void OnCollisionEnter2D(Collision2D collision)
    {
        bool hitEnemy =
            collision.gameObject.CompareTag("Enemy") ||
            collision.transform.root.CompareTag("Enemy");

        if (hitEnemy)
        {
            HandleImpact();
        }
    }

    // GESTIONAR EL IMPACTO
    private void HandleImpact()
    {
        if (playerController == null)
            return;

        if (recoveryTimer > 0f)
            return;

        // Si tiene escudo, consumirlo y recuperarse
        if (playerController.TryConsumeShield())
        {
            playerController.RecoverFromShieldHit();

            recoveryTimer = shieldRecoveryProtection;

            return;
        }

        // Si no tiene escudo, morir
        playerController.CanControlPlayer = false;

        if (crashEffect != null)
        {
            crashEffect.Play();
        }

        Invoke(nameof(ReloadScene), crashDelay);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
