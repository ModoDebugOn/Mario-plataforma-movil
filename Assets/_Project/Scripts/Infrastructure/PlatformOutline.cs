using UnityEngine;

namespace Platform.Infrastructure
{
    /// <summary>Outline and sample points of the top face of a platform, whatever its shape (box or round).</summary>
    public static class PlatformOutline
    {
        private const int RoundPoints = 32;

        /// <summary>The top face's border, in order, to draw it as a closed line.</summary>
        public static Vector3[] Outline(Collider shape)
        {
            var box = shape as BoxCollider;
            if (box != null) return BoxCorners(box);
            return Circle(shape);
        }

        /// <summary>
        /// Four points along the top face, from end to end (each one moves differently on a platform that rocks).
        /// The platforms are thin slabs seen from the side, so what matters is the position along Z.
        /// </summary>
        public static Vector3[] SamplePoints(Collider shape)
        {
            var box = shape as BoxCollider;
            Transform t = shape.transform;
            if (box != null)
            {
                Vector3 h = box.size * 0.5f, c = box.center;
                float top = c.y + h.y;
                return new[]
                {
                    t.TransformPoint(new Vector3(c.x, top, c.z - h.z * 0.85f)), t.TransformPoint(new Vector3(c.x, top, c.z - h.z * 0.3f)),
                    t.TransformPoint(new Vector3(c.x, top, c.z + h.z * 0.3f)), t.TransformPoint(new Vector3(c.x, top, c.z + h.z * 0.85f))
                };
            }

            Bounds b = shape.bounds;
            float radius = RoundRadius(shape) * 0.95f;
            Vector3 center = new Vector3(b.center.x, b.max.y, b.center.z);
            Vector3 right = Flat(t.right), forward = Flat(t.forward);
            return new[] { center - forward * radius, center + right * radius, center + forward * radius, center - right * radius };
        }

        /// <summary>
        /// The platform's profile seen from the side (the face that looks at the camera), as a closed line.
        /// A touch in front of the face so it is not hidden by it.
        /// </summary>
        private static Vector3[] BoxCorners(BoxCollider box)
        {
            Vector3 h = box.size * 0.5f, c = box.center;
            float front = c.x + h.x + 0.02f;
            Transform t = box.transform;
            return new[]
            {
                t.TransformPoint(new Vector3(front, c.y + h.y, c.z - h.z)), t.TransformPoint(new Vector3(front, c.y + h.y, c.z + h.z)),
                t.TransformPoint(new Vector3(front, c.y - h.y, c.z + h.z)), t.TransformPoint(new Vector3(front, c.y - h.y, c.z - h.z))
            };
        }

        private static Vector3[] Circle(Collider shape)
        {
            Bounds b = shape.bounds;
            float radius = RoundRadius(shape);
            Vector3 center = new Vector3(b.center.x, b.max.y, b.center.z);
            var points = new Vector3[RoundPoints];
            for (int i = 0; i < RoundPoints; i++)
            {
                float angle = i * Mathf.PI * 2f / RoundPoints;
                points[i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            }
            return points;
        }

        /// <summary>
        /// Radius of a round platform. The world bounds of a turning collider grow with its angle (they are a box around
        /// it), so for a mesh collider the radius comes from the mesh's own size and the platform's scale.
        /// </summary>
        private static float RoundRadius(Collider shape)
        {
            var mesh = shape as MeshCollider;
            if (mesh != null && mesh.sharedMesh != null)
            {
                Vector3 extents = mesh.sharedMesh.bounds.extents;
                Vector3 scale = shape.transform.lossyScale;
                return Mathf.Max(extents.x * Mathf.Abs(scale.x), extents.z * Mathf.Abs(scale.z));
            }
            Bounds b = shape.bounds;
            return Mathf.Max(b.extents.x, b.extents.z);
        }

        private static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v.normalized;
        }
    }
}
