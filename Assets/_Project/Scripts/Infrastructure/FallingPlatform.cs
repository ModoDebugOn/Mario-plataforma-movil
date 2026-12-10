using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// A platform that falls shortly after the character steps on it, and comes back some seconds later.
    /// While it falls it reports its downward displacement like any other platform.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DefaultExecutionOrder(-100)]
    public class FallingPlatform : MonoBehaviour, IPlatformMotion, IStepTrigger
    {
        private enum State { Waiting, Armed, Falling, Gone }

        [SerializeField] private string label = "cae al pisarla";
        [Tooltip("Seconds between the first step on it and the fall.")]
        [SerializeField] private float delay = 0.4f;
        [SerializeField] private float gravity = -25f;
        [Tooltip("Seconds falling before it disappears.")]
        [SerializeField] private float fallTime = 1.2f;
        [Tooltip("Seconds it stays gone before coming back.")]
        [SerializeField] private float respawnTime = 3f;

        private Rigidbody _body;
        private Collider _shape;
        private Renderer[] _renderers;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private State _state = State.Waiting;
        private float _timer;
        private float _fallSpeed;
        private bool _pressed;

        public Transform Transform { get { return transform; } }
        public Collider Shape { get { return _shape; } }
        public string Label { get { return label; } }
        public Vector3 CenterBefore { get; private set; }
        public Vector3 Displacement { get; private set; }
        public float TurnDelta { get { return 0f; } }
        public Vector3 SurfaceVelocity { get { return Vector3.zero; } }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _shape = GetComponent<Collider>();
            _renderers = GetComponentsInChildren<Renderer>();
            _startPosition = transform.position;
            _startRotation = transform.rotation;
            CenterBefore = _startPosition;
        }

        public void Press() { _pressed = true; }

        public void ResetToStart()
        {
            _state = State.Waiting;
            _timer = 0f;
            _fallSpeed = 0f;
            _pressed = false;
            Displacement = Vector3.zero;
            transform.SetPositionAndRotation(_startPosition, _startRotation);
            SetPresent(true);
            Physics.SyncTransforms();
            CenterBefore = _startPosition;
            var smoothing = GetComponent<VisualInterpolator>();
            if (smoothing != null) smoothing.SnapToCurrent();
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            CenterBefore = transform.position;
            Displacement = Vector3.zero;

            switch (_state)
            {
                case State.Waiting:
                    if (_pressed) { _state = State.Armed; _timer = 0f; }
                    break;
                case State.Armed:
                    _timer += dt;
                    if (_timer >= delay) { _state = State.Falling; _timer = 0f; _fallSpeed = 0f; }
                    break;
                case State.Falling:
                    _timer += dt;
                    _fallSpeed += gravity * dt;
                    Displacement = new Vector3(0f, _fallSpeed * dt, 0f);
                    transform.position += Displacement;
                    Physics.SyncTransforms();
                    if (_timer >= fallTime) { _state = State.Gone; _timer = 0f; SetPresent(false); }
                    break;
                case State.Gone:
                    _timer += dt;
                    if (_timer >= respawnTime) ResetToStart();
                    break;
            }
            _pressed = false;
        }

        private void SetPresent(bool present)
        {
            _shape.enabled = present;
            foreach (Renderer r in _renderers) r.enabled = present;
        }
    }
}
