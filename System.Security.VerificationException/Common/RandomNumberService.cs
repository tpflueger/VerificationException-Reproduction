using System;
using System.Security.Cryptography;

namespace Common
{
    public interface IShuffleConstraints<T>
    {
        int MinShuffles { get; }
        Func<T, T, bool> ConsecutiveTrialConstraint { get; set; }
        Func<T[], bool> FinalizeConstraint { get; set; }
    }

    public class ShuffleConstraints<T> : IShuffleConstraints<T>
    {
        private const int MinimumShuffleCount = 3;

        public int MinShuffles => MinimumShuffleCount;
        public Func<T, T, bool> ConsecutiveTrialConstraint { get; set; }
        public Func<T[], bool> FinalizeConstraint { get; set; }
    }

    public interface IRandomNumberService
    {
        T[] BuildStimulusList<T>(int trialCount, T minimumStimulusInclusive, T maximumStimulusExclusive)
            where T : struct;
    }


    public class RandomNumberService : IRandomNumberService
    {
        private const int AllowedConsecutiveFailures = 5000;
        private const int AllowedFinalizeFailures = 5000;

        private readonly RandomNumberGenerator _random;

        public RandomNumberService()
        {
            _random = RandomNumberGenerator.Create();
        }

        protected internal virtual ulong GetULong()
        {
            var buf = new byte[8];
            _random.GetBytes(buf);

            return (ulong)buf[0]
                | ((ulong)buf[1] << 8)
                | ((ulong)buf[2] << 16)
                | ((ulong)buf[3] << 24)
                | ((ulong)buf[4] << 32)
                | ((ulong)buf[5] << 40)
                | ((ulong)buf[6] << 48)
                | ((ulong)buf[7] << 56);
        }

        public int NextInt(int minInclusive = 0, int maxExclusive = Int32.MaxValue)
        {
            if (minInclusive > maxExclusive)
                throw new ArgumentException("minInclusive must be less than or equal to maxExclusive.");

            if (minInclusive == maxExclusive)
                return minInclusive;

            var ratio = ((decimal)ulong.MaxValue + 1m) / ((decimal)maxExclusive - (decimal)minInclusive);
            return minInclusive + (int)(GetULong() / ratio);
        }

        private void HandleConsectutiveTrialConstraint<T>(IShuffleConstraints<T> constraints, T[] results, int trialCount)
        {
            var idx = 1;
            var consecutiveFailures = 0;
            while (idx < trialCount)
            {
                if (constraints.ConsecutiveTrialConstraint(results[idx - 1], results[idx]))
                {
                    idx++;
                    consecutiveFailures = 0;
                    continue;
                }

                if (consecutiveFailures >= AllowedConsecutiveFailures)
                {
                    throw new Exception(
                        $"Cannot shuffle -- consecutive constraint failed {consecutiveFailures} times");
                }

                var randIndex = idx;
                while (randIndex == idx)
                    randIndex = NextInt(0, trialCount);

                var tmp = results[idx];
                results[idx] = results[randIndex];
                results[randIndex] = tmp;
                idx = Math.Max(1, Math.Min(randIndex, idx));

                consecutiveFailures++;
            }
        }

        public virtual T[] Shuffle<T>(T[] results, IShuffleConstraints<T> constraints, int shuffleNumber)
        {
            var finalizeFailedCount = 0;
            do
            {
                var trialCount = results.Length;
                if (shuffleNumber > constraints.MinShuffles)
                {
                    if (constraints.ConsecutiveTrialConstraint != null)
                    {
                        HandleConsectutiveTrialConstraint(constraints, results, trialCount);
                    }

                    if ((constraints.FinalizeConstraint == null) || constraints.FinalizeConstraint(results))
                        return results;

                    shuffleNumber = 1;
                    finalizeFailedCount++;
                }
                else
                {
                    for (var shuffleIndex = 0; shuffleIndex < trialCount; shuffleIndex++)
                    {
                        var randIndex = NextInt(0, trialCount);
                        var tmp = results[shuffleIndex];
                        results[shuffleIndex] = results[randIndex];
                        results[randIndex] = tmp;
                    }

                    shuffleNumber++;
                }
            }
            while (finalizeFailedCount <= AllowedFinalizeFailures);

            throw new Exception($"Cannot shuffle -- finalize constraint failed {finalizeFailedCount} times");
        }

        public virtual T[] Shuffle<T>(T[] results, IShuffleConstraints<T> constraints = null)
        {
            constraints = constraints ?? new ShuffleConstraints<T>();

            return Shuffle(results, constraints, 1);
        }

        public virtual T[] BuildStimulusList<T>(int trialCount, T minimumStimulusInclusive, T maximumStimulusExclusive)
            where T : struct
        {
            var enumType = typeof(T);
            var start = Convert.ToInt32(minimumStimulusInclusive);
            var end = Convert.ToInt32(maximumStimulusExclusive);
            var range = end - start;
            if ((trialCount % range) != 0)
            {
                throw new Exception($"Unable to properly generate stimulus list.  Trial Count: {trialCount}, Stimulus Range: {range}");
            }

            var results = new T[trialCount];
            var idx = 0;
            for (var s = start; s < end; s++)
            {
                var stimulus = (T)Enum.ToObject(enumType, s);
                for (var n = 0; n < (trialCount / range); n++)
                {
                    results[idx++] = stimulus;
                }
            }

            Shuffle(results);

            return results;
        }
    }
}
