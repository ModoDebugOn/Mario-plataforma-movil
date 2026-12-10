using System.Collections.Generic;
using UnityEngine;

namespace Platform.Presentation
{
    /// <summary>
    /// A solid tube along a list of points, with a ball at the start and a cone at the end (the direction it goes).
    /// The mesh is rebuilt on every call: the trails are short (a few seconds), so it stays small.
    /// </summary>
    internal sealed class TubeTrail
    {
        private const int Sides = 8;

        private readonly float _radius;
        private readonly Mesh _mesh = new Mesh { name = "Trail tube" };
        private readonly GameObject _tube;
        private readonly Transform _start;
        private readonly Transform _end;
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<int> _triangles = new List<int>();

        public TubeTrail(Transform parent, Color color, float radius)
        {
            _radius = radius;
            _mesh.MarkDynamic();
            Material material = Gizmo3D.MaterialFor(color);
            _tube = Gizmo3D.Create("Tube", _mesh, material, parent).gameObject;
            _start = Gizmo3D.Create("Start", Resources.GetBuiltinResource<Mesh>("Sphere.fbx"), material, parent);
            _end = Gizmo3D.Create("End", Gizmo3D.Cone(), material, parent);
            Hide();
        }

        public void Hide()
        {
            _tube.SetActive(false);
            _start.gameObject.SetActive(false);
            _end.gameObject.SetActive(false);
        }

        /// <param name="points">The trail, oldest first.</param>
        /// <param name="side">A horizontal direction across the trail; the tube is moved along it by <paramref name="offset"/>.</param>
        public void Set(IList<Vector3> points, Vector3 side, float offset)
        {
            if (points.Count < 2)
            {
                Hide();
                return;
            }

            _vertices.Clear();
            _normals.Clear();
            _triangles.Clear();

            // Also lifted a little, so a trail that began at foot level lies on the surface and not inside it.
            Vector3 shift = side * offset + Vector3.up * (_radius + 0.05f);
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 before = points[Mathf.Max(i - 1, 0)];
                Vector3 after = points[Mathf.Min(i + 1, points.Count - 1)];
                Vector3 tangent = (after - before).normalized;
                if (tangent.sqrMagnitude < 0.5f) tangent = Vector3.forward;

                Vector3 across = Vector3.Cross(Vector3.up, tangent);
                if (across.sqrMagnitude < 0.01f) across = Vector3.right;
                across.Normalize();
                Vector3 vertical = Vector3.Cross(tangent, across);

                for (int s = 0; s < Sides; s++)
                {
                    float angle = s * Mathf.PI * 2f / Sides;
                    Vector3 radial = across * Mathf.Cos(angle) + vertical * Mathf.Sin(angle);
                    _vertices.Add(points[i] + shift + radial * _radius);
                    _normals.Add(radial);
                }
            }

            for (int i = 0; i < points.Count - 1; i++)
            {
                for (int s = 0; s < Sides; s++)
                {
                    int a = i * Sides + s, b = i * Sides + (s + 1) % Sides;
                    int c = a + Sides, d = b + Sides;
                    _triangles.AddRange(new[] { a, c, b, b, c, d });
                }
            }

            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetNormals(_normals);
            _mesh.SetTriangles(_triangles, 0);
            _mesh.RecalculateBounds();
            _tube.SetActive(true);

            // A ball where it began.
            _start.gameObject.SetActive(true);
            _start.position = points[0] + shift;
            _start.localScale = Vector3.one * _radius * 4f;

            // A cone where it is now, pointing the way it goes.
            Vector3 last = points[points.Count - 1] + shift;
            Vector3 heading = last - (points[Mathf.Max(points.Count - 6, 0)] + shift);
            if (heading.sqrMagnitude < 0.0001f) heading = Vector3.forward;
            _end.gameObject.SetActive(true);
            _end.SetPositionAndRotation(last, Quaternion.LookRotation(heading.normalized));
            _end.localScale = new Vector3(_radius * 3.5f, _radius * 3.5f, 0.4f);
        }
    }
}
