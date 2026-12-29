
using System.Collections;
using UnityEngine;

public class WinEffectsController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject highlightContainer;
    [SerializeField] private CanvasGroup highlightCanvasGroup;

    [Header("Animation Settings")]
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float minimumAlpha = 0.3f;

    private Coroutine pulseCoroutine;

    private void Awake()
    {
        HideWin();
    }

    public void ShowWin()
    {
        HideWin();

        highlightContainer.SetActive(true);

        pulseCoroutine = StartCoroutine(PulseRoutine());
    }

    public void HideWin()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }

        highlightCanvasGroup.alpha = 1f;
        highlightContainer.SetActive(false);
    }

    private IEnumerator PulseRoutine()
    {
        float elapsed = 0f;

        while (true)
        {
            elapsed += Time.deltaTime;

            float pulse =
                (Mathf.Sin(elapsed * pulseSpeed) + 1f) * 0.5f;

            highlightCanvasGroup.alpha =
                Mathf.Lerp(minimumAlpha, 1f, pulse);

            yield return null;
        }
    }

    private void OnDisable()
    {
        HideWin();
    }
}
