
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

    [SerializeField] private WinEffectsController winEffectsController;

    [SerializeField] private SlotAudioManager audioManager;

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

        audioManager.PlayMusic();

        if (!creditManager.CanAffordBet)
        {
            uiController.ShowStatus("Insufficient credits!");
            return;
        }

        audioManager.PlayButtonClick();

        StartCoroutine(SpinSequence());
    }


    private IEnumerator SpinSequence()
    {
        IsSpinning = true;

        winEffectsController.HideWin();

        int spinBet = creditManager.CurrentBet;

        spinButton.interactable = false;
        uiController.SetBetButtonsInteractable(false);

        creditManager.TryDeductBet();

        uiController.ShowWin(0);
        uiController.ShowStatus("Spinning...");

        // Generate outcomes before animation.
        OutcomeGenerator.Generate(
            spinResults, symbols.Length);

        audioManager.StartReelSound();

        // Start all reels with staggered stopping times.
        for (int i = 0; i < reels.Length; i++)
        {
            float duration =
                baseSpinDuration + i * reelStopDelay;

            reels[i].Spin(spinResults[i], duration);
        }

        // Play a mechanical sound as each reel stops.
        for (int i = 0; i < reels.Length; i++)
        {
            while (reels[i].IsSpinning)
            {
                yield return null;
            }

            audioManager.PlayReelStop();
        }

        audioManager.StopReelSound();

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

            SymbolData winningSymbol =
                symbols[spinResults[0]];

            bool isJackpot =
                winningSymbol.SymbolName == "Seven";

            uiController.ShowStatus(
                $"{winningSymbol.SymbolName} WIN! +{payout} CR");

            winEffectsController.ShowWin();

            audioManager.PlayWin(isJackpot);
        }
        else
        {
            winEffectsController.HideWin();

            uiController.ShowStatus("No match. Try again!");
        }
    }

}
