using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;

namespace CircularMotion
{
    [BurstCompile]
    public struct CircularLogarithmJob : IJob
    {
        public struct Result
        {
            public int Input;
            public float Value;
        }

        public uint Seed;
        [WriteOnly] public NativeArray<Result> Results;

        private static readonly ProfilerMarker CalculateMarker = new ProfilerMarker("CircularLogarithm.Calculate");

        public void Execute()
        {
            using (CalculateMarker.Auto())
            {
                Random random = new Random(Seed);

                for (int i = 0; i < Results.Length; i++)
                {
                    int input = random.NextInt(1, 101);
                    Results[i] = new Result { Input = input, Value = math.log(input) };
                }
            }
        }
    }
}
