
using UnityEngine;
using UnityEngine.UI;

public class PaytableController : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField] private SlotGameManager gameManager;

    [Header("Panel References")]
    [SerializeField] private GameObject paytablePanel;
    [SerializeField] private Transform payoutRows;

    [Header("Button References")]
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;

    [Header("Payout Data")]
    [SerializeField] private PayoutRowUI payoutRowPrefab;
    [SerializeField] private SymbolData[] symbols;

    private void Awake()
    {
        GeneratePaytable();
        paytablePanel.SetActive(false);
    }

    private void OnEnable()
    {
        openButton.onClick.AddListener(OpenPaytable);
        closeButton.onClick.AddListener(ClosePaytable);
    }

    private void OnDisable()
    {
        openButton.onClick.RemoveListener(OpenPaytable);
        closeButton.onClick.RemoveListener(ClosePaytable);
    }

    private void GeneratePaytable()
    {
        // Generate rows once instead of every time
        // the player opens the paytable.
        foreach (SymbolData symbol in symbols)
        {
            if (symbol == null)
                continue;

            PayoutRowUI row = Instantiate(
                payoutRowPrefab, payoutRows);

            row.Initialize(symbol);
        }
    }

    private void OpenPaytable()
    {
        if (gameManager.IsSpinning)
            return;

        paytablePanel.SetActive(true);
    }

    private void ClosePaytable()
    {
        paytablePanel.SetActive(false);
    }
}
