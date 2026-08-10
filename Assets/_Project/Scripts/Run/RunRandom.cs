using System;

namespace Vassalia.Run
{
    public sealed class RunRandom
    {
        private uint state;

        public RunRandom(int seed)
        {
            state = unchecked((uint)seed);
            if (state == 0)
            {
                state = 0x9E3779B9u;
            }
        }

        public uint NextUInt()
        {
            var value = state;
            value ^= value << 13;
            value ^= value >> 17;
            value ^= value << 5;
            state = value;
            return value;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            }

            return minInclusive + (int)(NextUInt() % (uint)(maxExclusive - minInclusive));
        }

        public float Value() => (NextUInt() & 0x00FFFFFFu) / 16777216f;

        public int WeightedIndex(System.Collections.Generic.IReadOnlyList<int> weights)
        {
            var total = 0;
            for (var i = 0; i < weights.Count; i++)
            {
                total += Math.Max(0, weights[i]);
            }

            if (total <= 0)
            {
                return -1;
            }

            var roll = Range(0, total);
            for (var i = 0; i < weights.Count; i++)
            {
                roll -= Math.Max(0, weights[i]);
                if (roll < 0)
                {
                    return i;
                }
            }

            return weights.Count - 1;
        }
    }
}
