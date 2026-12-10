using UnityEngine;
using UnityEngine.Rendering;

namespace Platform.Presentation
{
    /// <summary>Lines, arrows and rings for the debug layers.</summary>
    internal static class Lines
    {
        /// <summary>Extra width of the dark outline under every line, so it reads on any background (grass, sky, brick).</summary>
        private const float OutlineExtra = 0.04f;
        private static readonly Color OutlineColor = new Color(0.04f, 0.04f, 0.1f, 1f);

        /// <summary>Creates a line with a dark, wider copy under it (its first child) that follows it.</summary>
        public static LineRenderer Create(Material material, Transform parent, Color color, float width, bool loop)
        {
            var line = Build("Line", material, parent, color, width, loop, 10);
            Build("Outline", material, line.transform, OutlineColor, width + OutlineExtra, loop, 9);
            return line;
        }

        private static LineRenderer Build(string name, Material material, Transform parent, Color color, float width, bool loop, int order)
        {
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(parent, false);
            line.sharedMaterial = material;
            line.startColor = color;
            line.endColor = color;
            line.widthMultiplier = width;
            line.loop = loop;
            line.useWorldSpace = true;
            line.numCapVertices = 6;
            line.numCornerVertices = 4;
            line.sortingOrder = order;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            return line;
        }

        private static LineRenderer OutlineOf(LineRenderer line)
        {
            return line.transform.childCount > 0 ? line.transform.GetChild(0).GetComponent<LineRenderer>() : null;
        }

        /// <summary>Every line is lifted a little so it does not share depth with the surface it lies on.</summary>
        private const float Lift = 0.02f;

        public static void Set(LineRenderer line, params Vector3[] points)
        {
            points = (Vector3[])points.Clone();
            for (int i = 0; i < points.Length; i++) points[i] += Vector3.up * Lift;
            line.positionCount = points.Length;
            line.SetPositions(points);
            var outline = OutlineOf(line);
            if (outline == null) return;
            outline.positionCount = points.Length;
            outline.SetPositions(points);
        }

        public static void SetColor(LineRenderer line, Color color)
        {
            line.startColor = color;
            line.endColor = color;
        }

        public static void Hide(LineRenderer line)
        {
            line.positionCount = 0;
            var outline = OutlineOf(line);
            if (outline != null) outline.positionCount = 0;
        }

        /// <summary>A horizontal ring.</summary>
        public static void SetRing(LineRenderer line, Vector3 center, float radius, int points)
        {
            var ring = new Vector3[points];
            for (int i = 0; i < points; i++)
            {
                float angle = i * Mathf.PI * 2f / points;
                ring[i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            }
            Set(line, ring);
        }
    }
}
