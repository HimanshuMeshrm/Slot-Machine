
using UnityEngine;

public static class OutcomeGenerator
{
    public static void Generate(
        int[] results, int symbolCount)
    {
        if (results == null || symbolCount <= 0)
            return;

        for (int i = 0; i < results.Length; i++)
        {
            results[i] = Random.Range(0, symbolCount);
        }
    }
}
