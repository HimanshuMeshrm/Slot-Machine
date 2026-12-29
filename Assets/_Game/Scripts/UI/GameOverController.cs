
using UnityEngine;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private CreditManager creditManager;
    [SerializeField] private SlotUIController uiController;
    [SerializeField] private SlotGameManager gameManager;

    [Header("Popup References")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        restartButton.onClick.RemoveListener(RestartGame);
    }

    public void CheckBalance()
    {
        // Wait until the current spin has finished.
        if (gameManager.IsSpinning)
            return;

        // Show the popup when the player cannot
        // afford the minimum bet.
        gameOverPanel.SetActive(
            !creditManager.CanAffordMinimumBet);
    }

    private void RestartGame()
    {
        if (gameManager.IsSpinning)
            return;

        creditManager.ResetCredits();

        uiController.ShowWin(0);
        uiController.ShowStatus("Ready to spin!");

        gameOverPanel.SetActive(false);
    }
}
