
using System;
using UnityEngine;

public class CreditManager : MonoBehaviour
{
    [Header("Credit Settings")]
    [SerializeField] private int startingBalance = 1000;

    [Header("Bet Settings")]
    [SerializeField] private int minimumBet = 10;
    [SerializeField] private int maximumBet = 100;
    [SerializeField] private int betIncrement = 10;

    public int Balance { get; private set; }
    public int CurrentBet { get; private set; }

    public bool CanAffordBet => Balance >= CurrentBet;

    public int MinimumBet => minimumBet;

    public bool CanAffordMinimumBet =>
        Balance >= minimumBet;

    public event Action OnCreditsChanged;

    private void Awake()
    {
        Balance = startingBalance;
        CurrentBet = minimumBet;
    }

    public void IncreaseBet()
    {
        CurrentBet = Mathf.Clamp(
            CurrentBet + betIncrement,
            minimumBet,
            maximumBet);

        OnCreditsChanged?.Invoke();
    }

    public void DecreaseBet()
    {
        CurrentBet = Mathf.Clamp(
            CurrentBet - betIncrement,
            minimumBet,
            maximumBet);

        OnCreditsChanged?.Invoke();
    }

    public bool TryDeductBet()
    {
        if (!CanAffordBet)
            return false;

        Balance -= CurrentBet;

        OnCreditsChanged?.Invoke();

        return true;
    }

    public void AddCredits(int amount)
    {
        if (amount <= 0)
            return;

        Balance += amount;

        OnCreditsChanged?.Invoke();
    }

    public void ResetCredits()
    {
        Balance = startingBalance;
        CurrentBet = minimumBet;

        OnCreditsChanged?.Invoke();
    }
}
