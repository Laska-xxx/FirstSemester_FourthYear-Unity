using System.Text;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;

namespace CircularMotion
{
    [RequireComponent(typeof(CircularObjectSpawner))]
    public class CircularLogarithmCalculator : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float calculationInterval = 2f;
        [SerializeField] private bool logResults;

        private static readonly ProfilerMarker ScheduleMarker = new ProfilerMarker("CircularLogarithm.Schedule");
        private static readonly ProfilerMarker CompleteMarker = new ProfilerMarker("CircularLogarithm.Complete");
        private static readonly ProfilerMarker LogResultsMarker = new ProfilerMarker("CircularLogarithm.LogResults");

        private CircularObjectSpawner _spawner;
        private NativeArray<CircularLogarithmJob.Result> _results;
        private JobHandle _calculationHandle;
        private bool _isCalculationScheduled;
        private double _lastCalculationTime;

        private void Awake()
        {
            _spawner = GetComponent<CircularObjectSpawner>();
        }

        private void OnEnable()
        {
            _lastCalculationTime = Time.timeAsDouble;
        }

        private void Update()
        {
            if (_isCalculationScheduled)
            {
                if (!_calculationHandle.IsCompleted)
                    return;

                CompleteCalculation();
                if (logResults)
                    LogResults();
            }

            double time = Time.timeAsDouble;
            if (time - _lastCalculationTime < Mathf.Max(0.01f, calculationInterval))
                return;

            int objectCount = _spawner.SpawnedObjectCount;
            if (!_spawner.isActiveAndEnabled || objectCount == 0)
                return;

            _lastCalculationTime = time;
            ScheduleCalculation(objectCount);
        }

        private void OnDisable()
        {
            CompleteCalculation();

            if (_results.IsCreated)
                _results.Dispose();
        }

        private void ScheduleCalculation(int objectCount)
        {
            using (ScheduleMarker.Auto())
            {
                if (!_results.IsCreated)
                {
                    _results = new NativeArray<CircularLogarithmJob.Result>(objectCount, Allocator.Persistent,
                        NativeArrayOptions.UninitializedMemory);
                }

                CircularLogarithmJob job = new CircularLogarithmJob
                {
                    Seed = (uint)Random.Range(1, int.MaxValue),
                    Results = _results
                };
                _calculationHandle = job.Schedule();
                _isCalculationScheduled = true;
                JobHandle.ScheduleBatchedJobs();
            }
        }

        private void CompleteCalculation()
        {
            if (!_isCalculationScheduled)
                return;

            using (CompleteMarker.Auto())
            {
                _calculationHandle.Complete();
                _isCalculationScheduled = false;
            }
        }

        private void LogResults()
        {
            using (LogResultsMarker.Auto())
            {
                StringBuilder message = new StringBuilder("Circular object logarithms:");

                for (int i = 0; i < _results.Length; i++)
                {
                    CircularLogarithmJob.Result result = _results[i];
                    message.Append(' ').Append(i).Append(": ln(").Append(result.Input).Append(")=")
                        .Append(result.Value.ToString("F3"));
                }

                Debug.Log(message.ToString(), this);
            }
        }
    }
}
