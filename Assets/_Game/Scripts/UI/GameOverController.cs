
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
        Debug.Log("CheckBalance called");
        Debug.Log("Balance: " + creditManager.Balance);
        Debug.Log("Minimum Bet: " + creditManager.MinimumBet);
        Debug.Log("Is Spinning: " + gameManager.IsSpinning);

        if (gameManager.IsSpinning)
            return;

        if (!creditManager.CanAffordMinimumBet)
        {
            Debug.Log("Showing Game Over Panel");
            gameOverPanel.SetActive(true);
        }
        else
        {
            gameOverPanel.SetActive(false);
        }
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
