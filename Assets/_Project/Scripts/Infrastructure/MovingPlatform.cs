using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// A platform that goes back and forth (and can also turn). It moves in FixedUpdate, before the player
    /// (execution order -100), and reports how much it moved this step so the carry use case can use it.
    /// The sensor looks at where the surface was before this move (see <see cref="Displacement"/>).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DefaultExecutionOrder(-100)]
    public class MovingPlatform : MonoBehaviour, IPlatformMotion
    {
        [SerializeField] private string label = "móvil";
        [SerializeField] private Vector3 axis = Vector3.forward;
        [Tooltip("Total length of the trip.")]
        [SerializeField] private float distance = 8f;
        [SerializeField] private float speed = 2f;
        [Tooltip("Degrees per second the platform rocks around X (the axis pointing at the side camera). 0 = does not turn.")]
        [SerializeField] private float turnDegreesPerSecond;
        [Tooltip("How far it rocks to each side, in degrees. It goes from -amplitude to +amplitude and back.")]
        [SerializeField] private float swingAmplitude = 25f;
        [Tooltip("True: the platform is placed at one end of the trip and starts there. False: it is placed at the middle.")]
        [SerializeField] private bool startsAtEnd;

        private Rigidbody _body;
        private Vector3 _center;
        private Quaternion _startRotation;
        private Vector3 _position;
        private float _traveled;
        private float _swingPhase;
        private float _angle;

        public Transform Transform { get { return transform; } }
        public Collider Shape { get { return GetComponent<Collider>(); } }
        public string Label { get { return label; } }
        public Vector3 CenterBefore { get; private set; }
        public Vector3 Displacement { get; private set; }
        public float TurnDelta { get; private set; }
        public Vector3 SurfaceVelocity { get { return Vector3.zero; } }

        public float Speed
        {
            get { return speed; }
            set { speed = Mathf.Clamp(value, 0f, 10f); }
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.isKinematic = true;
            _body.interpolation = RigidbodyInterpolation.None;
            axis = axis.normalized;
            // The trip is centred on _center. A platform placed at one end has its centre half a trip further along.
            _center = transform.position + (startsAtEnd ? axis * distance * 0.5f : Vector3.zero);
            _startRotation = transform.rotation;
            ResetToStart();
        }

        /// <summary>Back to the start of the trip.</summary>
        public void ResetToStart()
        {
            _traveled = 0f;
            _swingPhase = 0f;
            _angle = 0f;
            _position = _center + axis * Offset();
            CenterBefore = _position;
            Displacement = Vector3.zero;
            TurnDelta = 0f;
            transform.SetPositionAndRotation(_position, _startRotation);
            Physics.SyncTransforms();
            var smoothing = GetComponent<VisualInterpolator>();
            if (smoothing != null) smoothing.SnapToCurrent();
        }

        // Starts at the middle (or at one end), goes towards +axis, then back and forth.
        private float Offset()
        {
            if (distance <= 0f) return 0f;
            float phase = startsAtEnd ? 0f : distance * 0.5f;
            return Mathf.PingPong(_traveled + phase, distance) - distance * 0.5f;
        }

        /// <summary>Degrees per second the platform rocks (0 = does not turn).</summary>
        public float TurnDegreesPerSecond
        {
            get { return turnDegreesPerSecond; }
            set { turnDegreesPerSecond = value; }
        }

        /// <summary>Change the kind of movement and start again from the middle of the trip.</summary>
        public void Configure(Vector3 center, Vector3 direction, float travel, float degreesPerSecond)
        {
            _center = center;
            axis = direction.normalized;
            distance = travel;
            turnDegreesPerSecond = degreesPerSecond;
            startsAtEnd = false;
            ResetToStart();
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            _traveled += speed * dt;
            Vector3 target = _center + axis * Offset();

            CenterBefore = _position;
            Displacement = target - _position;
            _position = target;

            // Rocking: the angle goes back and forth between -amplitude and +amplitude at a steady rate.
            TurnDelta = 0f;
            if (turnDegreesPerSecond > 0f && swingAmplitude > 0f)
            {
                _swingPhase += turnDegreesPerSecond * dt;
                float angle = Mathf.PingPong(_swingPhase + swingAmplitude, 2f * swingAmplitude) - swingAmplitude;
                TurnDelta = angle - _angle;
                _angle = angle;
            }

            // Moved at once (not with MovePosition) so that, in this same step, the player already sees
            // the platform where it is now. The player moves in FixedUpdate without interpolation too.
            transform.SetPositionAndRotation(target, _startRotation * Quaternion.Euler(_angle, 0f, 0f));
            Physics.SyncTransforms();
        }
    }
}
