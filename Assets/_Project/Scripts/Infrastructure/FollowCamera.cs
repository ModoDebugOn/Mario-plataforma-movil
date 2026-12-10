using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>
    /// Side camera, like a platformer: orthographic, looking along -X, so the course runs to the right (+Z) and up is Y.
    /// It follows the character smoothly. Its near plane hides whatever is in front of the plane the character lives in
    /// (the decoration is thin, so nothing in front hides the action).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Tooltip("Half the height of what the camera sees, in metres.")]
        [SerializeField] private float orthographicSize = 7f;
        [Tooltip("How far in front of the action plane the camera stands (metres).")]
        [SerializeField] private float distance = 20f;
        [Tooltip("Anything closer to the camera than (distance - this) is not drawn.")]
        [SerializeField] private float visibleDepth = 1.75f;
        [Tooltip("The camera looks this far ahead of the character along the course (metres).")]
        [SerializeField] private float lookAhead = 3f;
        [Tooltip("Height of the point the camera looks at, above the character's feet.")]
        [SerializeField] private float lookHeight = 2.5f;
        [Tooltip("Higher = follows more tightly.")]
        [SerializeField] private float smoothing = 8f;

        private Camera _camera;
        private float _planeX;

        private void Awake() { Configure(); }

        private void Start()
        {
            transform.position = Wanted();
            Face();
        }

        private void LateUpdate()
        {
            transform.position = Vector3.Lerp(transform.position, Wanted(), 1f - Mathf.Exp(-smoothing * Time.deltaTime));
            Face();
        }

        /// <summary>Change the framing (zoom), e.g. for the vertical version.</summary>
        public void SetSize(float size)
        {
            orthographicSize = size;
            if (_camera != null) _camera.orthographicSize = size;
        }

        private void Configure()
        {
            _camera = GetComponent<Camera>();
            _planeX = target.position.x;
            _camera.orthographic = true;
            _camera.orthographicSize = orthographicSize;
            _camera.nearClipPlane = Mathf.Max(0.1f, distance - visibleDepth);
            _camera.farClipPlane = distance + 400f;
        }

        private Vector3 Wanted()
        {
            return new Vector3(_planeX + distance, target.position.y + lookHeight, target.position.z + lookAhead);
        }

        private void Face() { transform.rotation = Quaternion.Euler(0f, -90f, 0f); }
    }
}
