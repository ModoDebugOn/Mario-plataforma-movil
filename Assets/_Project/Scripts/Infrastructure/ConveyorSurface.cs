using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// A conveyor belt: the platform does not move, only its surface slides. The marks painted on it scroll
    /// along so that the movement can be seen.
    /// </summary>
    public class ConveyorSurface : MonoBehaviour, IPlatformMotion
    {
        [SerializeField] private string label = "cinta transportadora";
        [Tooltip("Direction the surface slides, in the platform's own axes.")]
        [SerializeField] private Vector3 direction = Vector3.forward;
        [SerializeField] private float speed = 3f;
        [Tooltip("Marks that scroll along the belt (only visual).")]
        [SerializeField] private Transform[] marks;

        private Collider _shape;

        public Transform Transform { get { return transform; } }
        public Collider Shape { get { return _shape; } }
        public string Label { get { return label; } }
        public Vector3 CenterBefore { get { return transform.position; } }
        public Vector3 Displacement { get { return Vector3.zero; } }
        public float TurnDelta { get { return 0f; } }
        public Vector3 SurfaceVelocity { get { return transform.TransformDirection(direction.normalized) * speed; } }

        public float Speed
        {
            get { return speed; }
            set { speed = value; }
        }

        private void Awake() { _shape = GetComponent<Collider>(); }

        public void ResetToStart() { }

        private void Update()
        {
            if (marks == null || marks.Length == 0) return;

            Vector3 along = transform.TransformDirection(direction.normalized);
            Bounds bounds = _shape.bounds;
            // Half the length of the belt in the direction it slides.
            float half = Mathf.Abs(Vector3.Dot(bounds.extents, new Vector3(Mathf.Abs(along.x), Mathf.Abs(along.y), Mathf.Abs(along.z))));
            Vector3 center = bounds.center;

            foreach (Transform mark in marks)
            {
                mark.position += along * speed * Time.deltaTime;
                float offset = Vector3.Dot(mark.position - center, along);
                if (offset > half) mark.position -= along * 2f * half;
                else if (offset < -half) mark.position += along * 2f * half;
            }
        }
    }
}
