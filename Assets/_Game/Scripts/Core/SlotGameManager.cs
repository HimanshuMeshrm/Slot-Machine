
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotGameManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("UI References")]
    [SerializeField] private Button spinButton;

    [Header("Game Settings")]
    [SerializeField] private int symbolCount = 4;
    [SerializeField] private float baseSpinDuration = 2f;
    [SerializeField] private float reelStopDelay = 0.5f;

    private int[] spinResults;

    public bool IsSpinning { get; private set; }

    private void Awake()
    {
        spinResults = new int[reels.Length];
    }

    private void OnEnable()
    {
        spinButton.onClick.AddListener(StartSpin);
    }

    private void OnDisable()
    {
        spinButton.onClick.RemoveListener(StartSpin);
    }

    public void StartSpin()
    {
        if (IsSpinning)
            return;

        StartCoroutine(SpinSequence());
    }

    private IEnumerator SpinSequence()
    {
        IsSpinning = true;
        spinButton.interactable = false;

        // Generate outcomes before starting animations.
        for (int i = 0; i < reels.Length; i++)
        {
            spinResults[i] = Random.Range(0, symbolCount);
        }

        // Start all reels with different stopping times.
        for (int i = 0; i < reels.Length; i++)
        {
            float duration =
                baseSpinDuration + (i * reelStopDelay);

            reels[i].Spin(spinResults[i], duration);
        }

        // Wait until every reel has finished.
        for (int i = 0; i < reels.Length; i++)
        {
            while (reels[i].IsSpinning)
            {
                yield return null;
            }
        }

        EvaluateResult();

        IsSpinning = false;
        spinButton.interactable = true;
    }

    private void EvaluateResult()
    {
        bool isWin = true;

        for (int i = 1; i < spinResults.Length; i++)
        {
            if (spinResults[i] != spinResults[0])
            {
                isWin = false;
                break;
            }
        }

        if (isWin)
        {
            Debug.Log("WIN! All symbols match.");
        }
        else
        {
            Debug.Log("No match. Try again!");
        }
    }
}
