using LibGameAI.QRNG;
using System.Runtime.CompilerServices;

namespace FunSlot.Simulation.Sampling
{
    public sealed class WeightedSymbolSampler
    {
        private readonly bool useQuasiSampling;
        private readonly Random random = new Random();
        private Halton[] quasiStreams = { new Halton(2) };
        private int quasiStreamIndex;

        public WeightedSymbolSampler(bool useQuasiSampling, int dimensions)
        {
            this.useQuasiSampling = useQuasiSampling;

            if (useQuasiSampling)
            {
                ConfigureQuasiStreams(dimensions);
            }
        }

        public string NextSymbol(string[] symbols, int[] cumulativeWeights)
        {
            int maxWeight = cumulativeWeights[^1];
            if (maxWeight <= 0)
            {
                throw new InvalidOperationException("Cumulative weights must end with a positive value.");
            }

            int randomWeight = useQuasiSampling
                ? NextWeightFromQuasi(maxWeight)
                : random.Next(maxWeight);

            int symbolIndex = FindByCumulativeWeights(cumulativeWeights, randomWeight);
            return symbols[symbolIndex];
        }

        private void ConfigureQuasiStreams(int dimensions)
        {
            int streamCount = Math.Max(1, dimensions);
            int[] primeBases = GenerateFirstPrimes(streamCount);
            quasiStreams = new Halton[streamCount];

            for (int i = 0; i < streamCount; i++)
            {
                quasiStreams[i] = new Halton(primeBases[i]);
            }

            quasiStreamIndex = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int NextWeightFromQuasi(int maxWeight)
        {
            Halton stream = quasiStreams[quasiStreamIndex];
            quasiStreamIndex++;
            if (quasiStreamIndex >= quasiStreams.Length)
            {
                quasiStreamIndex = 0;
            }

            int randomWeight = (int)(stream.NextDouble() * maxWeight);
            if (randomWeight >= maxWeight)
            {
                randomWeight = maxWeight - 1;
            }

            return randomWeight;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int FindByCumulativeWeights(int[] cumulativeWeights, int randomWeight)
        {
            int low = 0;
            int high = cumulativeWeights.Length - 1;

            while (low < high)
            {
                int mid = low + ((high - low) / 2);
                if (randomWeight < cumulativeWeights[mid])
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

        private static int[] GenerateFirstPrimes(int count)
        {
            int[] primes = new int[count];
            int found = 0;
            int candidate = 2;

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
