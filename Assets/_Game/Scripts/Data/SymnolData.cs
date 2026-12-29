
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewSymbol",
    menuName = "Slot Machine/Symbol Data")]
public class SymbolData : ScriptableObject
{
    [Header("Symbol Information")]
    [SerializeField] private string symbolName;
    [SerializeField] private Sprite symbolSprite;

    [Header("Payout Settings")]
    [SerializeField, Min(0)]
    private int payoutMultiplier = 1;

    public string SymbolName => symbolName;
    public Sprite SymbolSprite => symbolSprite;
    public int PayoutMultiplier => payoutMultiplier;
}
