using System.Runtime.CompilerServices;
using Core.Contracts;
using LibGameAI.QRNG;

namespace Infrastructure.Sampling;

public sealed class WeightedSymbolSelector : ISymbolSelector
{
    private readonly bool isQuasiEnabled;
    private readonly Random random = new Random();
    private Halton[] quasiStreams = { new Halton(2) };
    private int streamIndex;

    public WeightedSymbolSelector(bool useQuasi, int dimensions)
    {
        isQuasiEnabled = useQuasi;

        if (useQuasi)
        {
            InitializeQuasiStreams(dimensions);
        }
    }

    public string Select(string[] symbols, int[] cumulativeWeights)
    {
        var maxWeight = cumulativeWeights[^1];

        var randomWeight = isQuasiEnabled
            ? GetQuasiWeight(maxWeight)
            : random.Next(maxWeight);

        var symbolIndex = FindIndex(cumulativeWeights, randomWeight);
        return symbols[symbolIndex];
    }

    private void InitializeQuasiStreams(int dimensions)
    {
        var streamCount = Math.Max(1, dimensions);
        var primes = GetPrimes(streamCount);
        quasiStreams = new Halton[streamCount];

        for (var index = 0; index < streamCount; index++)
        {
            quasiStreams[index] = new Halton(primes[index]);
        }

        streamIndex = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetQuasiWeight(int maxWeight)
    {
        var stream = quasiStreams[streamIndex];
        streamIndex++;
        if (streamIndex >= quasiStreams.Length)
        {
            streamIndex = 0;
        }

        var randomWeight = (int)(stream.NextDouble() * maxWeight);
        if (randomWeight >= maxWeight)
        {
            randomWeight = maxWeight - 1;
        }

        return randomWeight;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int FindIndex(int[] weights, int randomWeight)
    {
        var low = 0;
        var high = weights.Length - 1;

        while (low < high)
        {
            var mid = low + ((high - low) / 2);
            if (randomWeight < weights[mid])
            {
                high = mid;
            }
            else
            {
                low = mid + 1;
            }
        }

        return low;
    }

    private static int[] GetPrimes(int count)
    {
        var primes = new int[count];
        var found = 0;
        var candidate = 2;

        while (found < count)
        {
            if (IsPrime(candidate))
            {
                primes[found] = candidate;
                found++;
            }

            candidate++;
        }

        return primes;
    }

    private static bool IsPrime(int value)
    {
        if (value < 2)
        {
            return false;
        }

        if (value == 2)
        {
            return true;
        }

        if ((value & 1) == 0)
        {
            return false;
        }

        var limit = (int)Math.Sqrt(value);
        for (var number = 3; number <= limit; number += 2)
        {
            if (value % number == 0)
            {
                return false;
            }
        }

        return true;
    }
}