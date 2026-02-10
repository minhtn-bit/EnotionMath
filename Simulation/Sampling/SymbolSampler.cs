using LibGameAI.QRNG;
using System.Runtime.CompilerServices;

namespace FunSlot.Simulation.Sampling
{
    public sealed class SymbolSampler
    {
        private readonly bool useQuasiSequence;
        private readonly Random randomNumberGenerator = new Random();
        private Halton[] haltonStreams = { new Halton(2) };
        private int haltonStreamPosition;

        public SymbolSampler(bool useQuasiSequence, int dimensionCount)
        {
            this.useQuasiSequence = useQuasiSequence;

            if (useQuasiSequence)
            {
                InitializeHaltonStreams(dimensionCount);
            }
        }

        public string SelectSymbol(string[] symbolCodes, int[] cumulativeWeights)
        {
            int maxWeight = cumulativeWeights[^1];
            if (maxWeight <= 0)
            {
                throw new InvalidOperationException("Cumulative weights must end with a positive value.");
            }

            int selectedWeight = useQuasiSequence
                ? NextWeightFromHalton(maxWeight)
                : randomNumberGenerator.Next(maxWeight);

            int symbolPosition = FindIndexByCumulativeWeights(cumulativeWeights, selectedWeight);
            return symbolCodes[symbolPosition];
        }

        private void InitializeHaltonStreams(int dimensionCount)
        {
            int streamCount = Math.Max(1, dimensionCount);
            int[] primeNumbers = GeneratePrimeNumbers(streamCount);
            haltonStreams = new Halton[streamCount];

            for (int i = 0; i < streamCount; i++)
            {
                haltonStreams[i] = new Halton(primeNumbers[i]);
            }

            haltonStreamPosition = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int NextWeightFromHalton(int maxWeight)
        {
            Halton stream = haltonStreams[haltonStreamPosition];
            haltonStreamPosition++;
            if (haltonStreamPosition >= haltonStreams.Length)
            {
                haltonStreamPosition = 0;
            }

            int selectedWeight = (int)(stream.NextDouble() * maxWeight);
            if (selectedWeight >= maxWeight)
            {
                selectedWeight = maxWeight - 1;
            }

            return selectedWeight;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int FindIndexByCumulativeWeights(
            int[] cumulativeWeights,
            int selectedWeight
        )
        {
            int low = 0;
            int high = cumulativeWeights.Length - 1;

            while (low < high)
            {
                int middleIndex = low + ((high - low) / 2);
                if (selectedWeight < cumulativeWeights[middleIndex])
                {
                    high = middleIndex;
                }
                else
                {
                    low = middleIndex + 1;
                }
            }

            return low;
        }

        private static int[] GeneratePrimeNumbers(int count)
        {
            int[] primeNumbers = new int[count];
            int foundPrimeCount = 0;
            int candidate = 2;

            while (foundPrimeCount < count)
            {
                if (IsPrimeNumber(candidate))
                {
                    primeNumbers[foundPrimeCount] = candidate;
                    foundPrimeCount++;
                }

                candidate++;
            }

            return primeNumbers;
        }

        private static bool IsPrimeNumber(int value)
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

            int limit = (int)Math.Sqrt(value);
            for (int i = 3; i <= limit; i += 2)
            {
                if (value % i == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
