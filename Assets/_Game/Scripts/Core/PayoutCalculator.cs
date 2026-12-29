
public static class PayoutCalculator
{
    public static bool IsWinningCombination(int[] results)
    {
        if (results == null || results.Length != 3)
            return false;

        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != results[0])
                return false;
        }

        return true;
    }

    public static int CalculatePayout(
        int[] results,
        SymbolData[] symbols,
        int betAmount)
    {
        if (!IsWinningCombination(results))
            return 0;

        if (symbols == null || betAmount <= 0)
            return 0;

        int winningIndex = results[0];

        if (winningIndex < 0 ||
            winningIndex >= symbols.Length)
            return 0;

        SymbolData winningSymbol = symbols[winningIndex];

        if (winningSymbol == null)
            return 0;

        return betAmount * winningSymbol.PayoutMultiplier;
    }
}
