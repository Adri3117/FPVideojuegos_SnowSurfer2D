
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpHUD : MonoBehaviour
{
    [Header("Iconos del HUD")]
    [SerializeField] private Image x2Icon;
    [SerializeField] private Image featherIcon;

    private CanvasGroup x2CanvasGroup;
    private CanvasGroup featherCanvasGroup;

    private Coroutine x2BlinkCoroutine;
    private Coroutine featherBlinkCoroutine;

    private int collectionCounter = 0;
    private int x2Order = 0;
    private int featherOrder = 0;

    private bool x2Active = false;
    private bool featherActive = false;

    private void Awake()
    {
        if (x2Icon != null)
            x2CanvasGroup = GetOrAddCanvasGroup(x2Icon);

        if (featherIcon != null)
            featherCanvasGroup = GetOrAddCanvasGroup(featherIcon);
    }

    private CanvasGroup GetOrAddCanvasGroup(Image icon)
    {
        CanvasGroup group = icon.GetComponent<CanvasGroup>();

        if (group == null)
            group = icon.gameObject.AddComponent<CanvasGroup>();

        group.alpha = 1f;
        return group;
    }

    private void Start()
    {
        if (x2Icon != null)
            x2Icon.gameObject.SetActive(false);

        if (featherIcon != null)
            featherIcon.gameObject.SetActive(false);
    }

    public void SetX2Active(bool active)
    {
        if (x2Icon == null) return;

        if (active)
        {
            if (x2Active) return;

            x2Active = true;
            x2Order = ++collectionCounter;

            x2Icon.gameObject.SetActive(true);
            x2CanvasGroup.alpha = 1f;

            x2BlinkCoroutine = StartCoroutine(BlinkIcon(x2CanvasGroup));

            ArrangeIcons();
        }
        else
        {
            if (!x2Active) return;

            x2Active = false;

            if (x2BlinkCoroutine != null)
            {
                StopCoroutine(x2BlinkCoroutine);
                x2BlinkCoroutine = null;
            }

            x2Icon.gameObject.SetActive(false);
            ArrangeIcons();
        }
    }

    public void SetFeatherActive(bool active)
    {
        if (featherIcon == null) return;

        if (active)
        {
            if (featherActive) return;

            featherActive = true;
            featherOrder = ++collectionCounter;

            featherIcon.gameObject.SetActive(true);
            featherCanvasGroup.alpha = 1f;

            featherBlinkCoroutine = StartCoroutine(BlinkIcon(featherCanvasGroup));

            ArrangeIcons();
        }
        else
        {
            if (!featherActive) return;

            featherActive = false;

            if (featherBlinkCoroutine != null)
            {
                StopCoroutine(featherBlinkCoroutine);
                featherBlinkCoroutine = null;
            }

            featherIcon.gameObject.SetActive(false);
            ArrangeIcons();
        }
    }

    private void ArrangeIcons()
    {
        if (x2Active && featherActive)
        {
            if (x2Order < featherOrder)
            {
                x2Icon.transform.SetSiblingIndex(0);
                featherIcon.transform.SetSiblingIndex(1);
            }
            else
            {
                featherIcon.transform.SetSiblingIndex(0);
                x2Icon.transform.SetSiblingIndex(1);
            }
        }
        else if (x2Active)
        {
            x2Icon.transform.SetSiblingIndex(0);
        }
        else if (featherActive)
        {
            featherIcon.transform.SetSiblingIndex(0);
        }
    }

    private IEnumerator BlinkIcon(CanvasGroup group)
    {
        while (true)
        {
            yield return new WaitForSeconds(0.85f);
            group.alpha = 0f;

            yield return new WaitForSeconds(0.15f);
            group.alpha = 1f;
        }
    }
}
