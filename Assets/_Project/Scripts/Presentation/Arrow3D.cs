using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>A solid arrow (a cylinder and a cone) that goes from a point as far as a vector.</summary>
    internal sealed class Arrow3D
    {
        private readonly Transform _root;
        private readonly Transform _shaft;
        private readonly Transform _head;
        private readonly float _shaftRadius;
        private readonly float _headRadius;
        private readonly float _headLength;

        public Arrow3D(Transform parent, Color color, float shaftRadius, float headRadius, float headLength)
        {
            _shaftRadius = shaftRadius;
            _headRadius = headRadius;
            _headLength = headLength;
            Material material = Gizmo3D.MaterialFor(color);
            _root = new GameObject("Arrow").transform;
            _root.SetParent(parent, false);
            _shaft = Gizmo3D.Create("Shaft", Gizmo3D.Cylinder(), material, _root);
            _head = Gizmo3D.Create("Head", Gizmo3D.Cone(), material, _root);
            Hide();
        }

        public void Hide() { _root.gameObject.SetActive(false); }

        /// <summary>The arrow starts at <paramref name="from"/> and is as long as the vector. Hidden if it is too short to see.</summary>
        public void Set(Vector3 from, Vector3 vector)
        {
            float length = vector.magnitude;
            if (length < 0.05f)
            {
                Hide();
                return;
            }
            _root.gameObject.SetActive(true);
            _root.SetPositionAndRotation(from, Quaternion.LookRotation(vector / length));

            // The head takes at most half of a short arrow.
            float head = Mathf.Min(_headLength, length * 0.5f);
            float headRadius = _headRadius * (head / _headLength);
            _shaft.localPosition = Vector3.zero;
            _shaft.localScale = new Vector3(_shaftRadius, _shaftRadius, length - head);
            _head.localPosition = new Vector3(0f, 0f, length - head);
            _head.localScale = new Vector3(headRadius, headRadius, head);
        }
    }
}
