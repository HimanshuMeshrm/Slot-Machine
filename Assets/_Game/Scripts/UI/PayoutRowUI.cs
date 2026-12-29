
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PayoutRowUI : MonoBehaviour
{
    [Header("Symbol References")]
    [SerializeField] private Image[] symbolImages;

    [Header("Text Reference")]
    [SerializeField] private TMP_Text multiplierText;

    public void Initialize(SymbolData symbol)
    {
        // Display three matching symbols.
        foreach (Image image in symbolImages)
        {
            image.sprite = symbol.SymbolSprite;
        }

        multiplierText.text =
            $"{symbol.PayoutMultiplier}x";
    }
}
