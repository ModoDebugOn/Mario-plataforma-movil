using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>
    /// Layer 4: the ray that goes down from the feet (a thin solid bar), an upright ring around the feet, and the
    /// platform it has found (outlined). Yellow if it found a platform, red if not.
    /// </summary>
    public class FootRayView : MonoBehaviour
    {
        // The outline of the platform is a line: it has to use the vertex colours (the DebugLine shader does).
        [SerializeField] private Material material;
        [SerializeField] private Color found = new Color(1f, 0.95f, 0.1f);
        [SerializeField] private Color lost = new Color(1f, 0.1f, 0.1f);
        [SerializeField] private float rayWidth = 0.07f;
        [SerializeField] private float rayRadius = 0.035f;
        [SerializeField] private float ringRadius = 0.7f;

        private Transform _ray;
        private Transform _ring;
        private MeshRenderer _rayRenderer;
        private MeshRenderer _ringRenderer;
        private LineRenderer _outline;

        /// <param name="feet">Where the ray starts.</param>
        /// <param name="end">Where the ray stops.</param>
        /// <param name="foundPlatform">True if there is a platform under the feet.</param>
        /// <param name="outline">Corners of the platform's top face (used only if a platform was found).</param>
        public void Show(Vector3 feet, Vector3 end, bool foundPlatform, Vector3[] outline)
        {
            if (_ray == null) Build();

            Material colour = Gizmo3D.MaterialFor(foundPlatform ? found : lost);
            _rayRenderer.sharedMaterial = colour;
            _ringRenderer.sharedMaterial = colour;

            // The ray: a bar from the feet to its end (it is short on purpose).
            Vector3 along = end - feet;
            float length = along.magnitude;
            _ray.gameObject.SetActive(length > 0.001f);
            if (length > 0.001f)
            {
                _ray.SetPositionAndRotation(feet, Quaternion.LookRotation(along / length));
                _ray.localScale = new Vector3(rayRadius, rayRadius, length);
            }

            // The ring goes at foot height: the ray's end is usually inside the platform's top, where it would be hidden.
            // It stands upright facing the side camera (it is a disc of contact seen from the side).
            _ring.SetPositionAndRotation(new Vector3(end.x, feet.y + 0.02f, end.z), Quaternion.Euler(0f, 0f, 90f));
            _ring.localScale = new Vector3(ringRadius, 1f, ringRadius);

            if (foundPlatform && outline != null) Lines.Set(_outline, outline);
            else Lines.Hide(_outline);
        }

        private void Build()
        {
            Material colour = Gizmo3D.MaterialFor(found);
            _ray = Gizmo3D.Create("Ray", Gizmo3D.Cylinder(), colour, transform);
            _ring = Gizmo3D.Create("Ring", Gizmo3D.Ring(), colour, transform);
            _rayRenderer = _ray.GetComponent<MeshRenderer>();
            _ringRenderer = _ring.GetComponent<MeshRenderer>();
            _outline = Lines.Create(material, transform, found, rayWidth, true);
        }
    }
}
