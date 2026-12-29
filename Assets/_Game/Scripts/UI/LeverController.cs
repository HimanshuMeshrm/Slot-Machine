
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LeverController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SlotGameManager gameManager;
    [SerializeField] private CreditManager creditManager;
    [SerializeField] private Button leverButton;
    [SerializeField] private Image leverImage;

    [Header("Lever Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite pulledSprite;

    [Header("Animation Settings")]
    [SerializeField] private float pullDuration = 0.2f;

    private bool isAnimating;

    private void OnEnable()
    {
        leverButton.onClick.AddListener(PullLever);
    }

    private void OnDisable()
    {
        leverButton.onClick.RemoveListener(PullLever);

        StopAllCoroutines();
        isAnimating = false;
        leverImage.sprite = idleSprite;
    }

    private void PullLever()
    {
        if (isAnimating || gameManager.IsSpinning)
            return;

        if (!creditManager.CanAffordBet)
        {
            gameManager.StartSpin();
            return;
        }

        StartCoroutine(PullRoutine());
    }

    private IEnumerator PullRoutine()
    {
        isAnimating = true;

        // Display the pulled lever and start the game.
        leverImage.sprite = pulledSprite;

        gameManager.StartSpin();

        yield return new WaitForSeconds(pullDuration);

        // Return the lever to its original position.
        leverImage.sprite = idleSprite;

        isAnimating = false;
    }
}
