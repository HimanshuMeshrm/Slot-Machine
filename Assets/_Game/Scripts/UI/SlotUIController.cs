
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotUIController : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField] private CreditManager creditManager;

    [Header("Text References")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text lastWinText;
    [SerializeField] private TMP_Text statusText;

    [Header("Button References")]
    [SerializeField] private Button increaseBetButton;
    [SerializeField] private Button decreaseBetButton;

    private void OnEnable()
    {
        creditManager.OnCreditsChanged += RefreshCredits;

        increaseBetButton.onClick.AddListener(
            creditManager.IncreaseBet);

        decreaseBetButton.onClick.AddListener(
            creditManager.DecreaseBet);
    }

    private void Start()
    {
        RefreshCredits();
        ShowWin(0);
        ShowStatus("Ready to spin!");
    }

    private void OnDisable()
    {
        creditManager.OnCreditsChanged -= RefreshCredits;

        increaseBetButton.onClick.RemoveListener(
            creditManager.IncreaseBet);

        decreaseBetButton.onClick.RemoveListener(
            creditManager.DecreaseBet);
    }

    private void RefreshCredits()
    {
        balanceText.text = $"Balance: {creditManager.Balance}";
        betText.text = $"Bet: {creditManager.CurrentBet}";
    }

    public void ShowWin(int amount)
    {
        lastWinText.text = $"Win: {amount}";
    }

    public void ShowStatus(string message)
    {
        statusText.text = message;
    }

    public void SetBetButtonsInteractable(bool state)
    {
        increaseBetButton.interactable = state;
        decreaseBetButton.interactable = state;
    }
}
