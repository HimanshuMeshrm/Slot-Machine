
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Symbol References")]
    [SerializeField] private Image[] symbolImages;
    [SerializeField] private Sprite[] availableSymbols;

    [Header("Spin Settings")]
    [SerializeField] private float symbolSpacing = 66.66667f;
    [SerializeField] private float spinDuration = 2f;
    [SerializeField] private int spinSteps = 24;

    private RectTransform[] symbolRects;

    public bool IsSpinning { get; private set; }
    public int ResultIndex { get; private set; } = -1;

    private void Awake()
    {
        symbolRects = new RectTransform[symbolImages.Length];

        for (int i = 0; i < symbolImages.Length; i++)
        {
            symbolRects[i] = symbolImages[i].rectTransform;
        }

        SettleSymbols();

        // Randomize the initial visual appearance.
        for (int i = 0; i < symbolImages.Length; i++)
        {
            symbolImages[i].sprite =
                availableSymbols[Random.Range(
                    0, availableSymbols.Length)];
        }
    }

    private void SettleSymbols()
    {
        for (int i = 0; i < symbolRects.Length; i++)
        {
            symbolRects[i].anchoredPosition =
                new Vector2(0f, (i - 1) * symbolSpacing);
        }
    }

    public void Spin(int targetSymbolIndex, float duration = 2f)
    {
        if (IsSpinning)
            return;

        if (targetSymbolIndex < 0 ||
            targetSymbolIndex >= availableSymbols.Length)
            return;

        spinDuration = Mathf.Max(0.1f, duration);

        StartCoroutine(SpinRoutine(targetSymbolIndex));
    }

    private IEnumerator SpinRoutine(int targetSymbolIndex)
    {
        IsSpinning = true;

        float elapsed = 0f;
        float previousDistance = 0f;
        float totalDistance = spinSteps * symbolSpacing;

        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / spinDuration);

            // Smooth acceleration and deceleration.
            float easedProgress = Mathf.SmoothStep(
                0f, 1f, progress);

            float distance = totalDistance * easedProgress;
            float movement = distance - previousDistance;

            MoveSymbols(movement);

            previousDistance = distance;

            yield return null;
        }

        // Snap to the exact final positions.
        SettleSymbols();

        for (int i = 0; i < symbolImages.Length; i++)
        {
            symbolImages[i].sprite =
                availableSymbols[Random.Range(
                    0, availableSymbols.Length)];
        }

        // Index 1 represents the center payline.
        symbolImages[1].sprite =
            availableSymbols[targetSymbolIndex];

        ResultIndex = targetSymbolIndex;
        IsSpinning = false;
    }

    private void MoveSymbols(float movement)
    {
        float recycleBoundary = -2f * symbolSpacing;
        float reelLength = symbolRects.Length * symbolSpacing;

        for (int i = 0; i < symbolRects.Length; i++)
        {
            Vector2 position =
                symbolRects[i].anchoredPosition;

            position.y -= movement;

            // Recycle symbols instead of creating new objects.
            while (position.y <= recycleBoundary)
            {
                position.y += reelLength;

                symbolImages[i].sprite =
                    availableSymbols[Random.Range(
                        0, availableSymbols.Length)];
            }

            symbolRects[i].anchoredPosition = position;
        }
    }

    [ContextMenu("Test Spin")]
    private void TestSpin()
    {
        if (!Application.isPlaying)
            return;

        Spin(Random.Range(0, availableSymbols.Length));
    }
}
