using System.Text;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace CircularMotion
{
    public class CircularObjectSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject objectPrefab;
        [SerializeField] private int objectCount;
        [SerializeField] private int ringCount;
        [SerializeField] private float radius;
        [SerializeField] private float ringSpacing;
        [SerializeField] private float angularSpeed;
        [SerializeField] private bool useJobSystem = true;
        [SerializeField] private bool logPositions;

        private static readonly ProfilerMarker ScheduleMarker = new ProfilerMarker("CircularMotion.Schedule");
        private static readonly ProfilerMarker CompleteMarker = new ProfilerMarker("CircularMotion.Complete");
        private static readonly ProfilerMarker MainThreadMarker = new ProfilerMarker("CircularMotion.MainThread");
        private static readonly ProfilerMarker LogPositionsMarker = new ProfilerMarker("CircularMotion.LogPositions");

        private Transform[] _objects;
        private TransformAccessArray _transforms;
        private JobHandle _movementHandle;
        private bool _isMovementScheduled;
        private float _angle;
        private float _nextLogTime;

        public int SpawnedObjectCount => _objects?.Length ?? 0;

        private void Start()
        {
            if (objectPrefab == null)
            {
                Debug.LogError("Assign an object prefab to the circular spawner.", this);
                enabled = false;
                return;
            }

            SpawnObjects();
        }

        private void Update()
        {
            _angle = Mathf.Repeat(_angle + angularSpeed * Time.deltaTime, 360f);
            CircularMovementJob job = CreateMovementJob();

            if (useJobSystem)
            {
                using (ScheduleMarker.Auto())
                {
                    _movementHandle = job.Schedule(_transforms);
                    _isMovementScheduled = true;
                    JobHandle.ScheduleBatchedJobs();
                }

                return;
            }

            using (MainThreadMarker.Auto())
            {
                for (int i = 0; i < _objects.Length; i++)
                {
                    if (_objects[i] != null)
                        _objects[i].position = job.GetPosition(i);
                }
            }
        }

        private void LateUpdate()
        {
            CompleteMovement();

            if (logPositions && Time.unscaledTime >= _nextLogTime)
            {
                _nextLogTime = Time.unscaledTime + 1f;
                LogPositions();
            }
        }

        private void OnDisable()
        {
            CompleteMovement();
        }

        private void OnDestroy()
        {
            if (_transforms.isCreated)
                _transforms.Dispose();

            if (_objects == null)
                return;

            foreach (Transform instance in _objects)
            {
                if (instance != null)
                    Destroy(instance.gameObject);
            }
        }

        private void SpawnObjects()
        {
            _objects = new Transform[Mathf.Max(1, objectCount)];
            _transforms = new TransformAccessArray(_objects.Length);
            CircularMovementJob job = CreateMovementJob();
            InstantiateParameters parameters = new InstantiateParameters { scene = gameObject.scene };

            for (int i = 0; i < _objects.Length; i++)
            {
                GameObject instance = Instantiate(objectPrefab, job.GetPosition(i), objectPrefab.transform.rotation,
                    parameters);
                _objects[i] = instance.transform;
                _transforms.Add(instance.transform);
            }
        }

        private CircularMovementJob CreateMovementJob()
        {
            return new CircularMovementJob
            {
                Center = transform.position,
                ObjectCount = _objects.Length,
                RingCount = Mathf.Clamp(ringCount, 1, _objects.Length),
                Radius = radius,
                RingSpacing = ringSpacing,
                Angle = _angle * Mathf.Deg2Rad
            };
        }

        private void CompleteMovement()
        {
            if (!_isMovementScheduled)
                return;

            using (CompleteMarker.Auto())
            {
                _movementHandle.Complete();
                _isMovementScheduled = false;
            }
        }

        private void LogPositions()
        {
            using (LogPositionsMarker.Auto())
            {
                StringBuilder message = new StringBuilder("Circular object positions:");

                for (int i = 0; i < _objects.Length; i++)
                {
                    if (_objects[i] != null)
                        message.Append(' ').Append(i).Append('=').Append(_objects[i].position.ToString("F2"));
                }

                Debug.Log(message.ToString(), this);
            }
        }
    }
}
