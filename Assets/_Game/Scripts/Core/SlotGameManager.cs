
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotGameManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private ReelController[] reels;

    [Header("Manager References")]
    [SerializeField] private CreditManager creditManager;
    [SerializeField] private SlotUIController uiController;

    [SerializeField] private GameOverController gameOverController;

    [Header("Symbol Data")]
    [SerializeField] private SymbolData[] symbols;

    [Header("UI References")]
    [SerializeField] private Button spinButton;

    [Header("Spin Settings")]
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

        if (!creditManager.CanAffordBet)
        {
            uiController.ShowStatus(
                "Insufficient credits!");

            return;
        }

        StartCoroutine(SpinSequence());
    }

    private IEnumerator SpinSequence()
    {
        IsSpinning = true;

        // Store the bet for this specific spin.
        int spinBet = creditManager.CurrentBet;

        spinButton.interactable = false;
        uiController.SetBetButtonsInteractable(false);

        creditManager.TryDeductBet();

        uiController.ShowWin(0);
        uiController.ShowStatus("Spinning...");

        // Determine results before animation begins.
        OutcomeGenerator.Generate(
            spinResults, symbols.Length);

        for (int i = 0; i < reels.Length; i++)
        {
            float duration =
                baseSpinDuration + i * reelStopDelay;

            reels[i].Spin(spinResults[i], duration);
        }

        for (int i = 0; i < reels.Length; i++)
        {
            while (reels[i].IsSpinning)
            {
                yield return null;
            }
        }

        EvaluateResult(spinBet);

        IsSpinning = false;

        spinButton.interactable = true;
        uiController.SetBetButtonsInteractable(true);

        gameOverController.CheckBalance();


    }

    private void EvaluateResult(int spinBet)
    {
        int payout = PayoutCalculator.CalculatePayout(
            spinResults, symbols, spinBet);

        uiController.ShowWin(payout);

        if (payout > 0)
        {
            creditManager.AddCredits(payout);

            string winningSymbol =
                symbols[spinResults[0]].SymbolName;

            uiController.ShowStatus(
                $"{winningSymbol} WIN! +{payout} CR");
        }
        else
        {
            uiController.ShowStatus("No match. Try again!");
        }
    }
}
