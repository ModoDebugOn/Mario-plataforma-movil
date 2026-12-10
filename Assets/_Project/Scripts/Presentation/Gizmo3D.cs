using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Platform.Presentation
{
    /// <summary>
    /// Solid 3D pieces for the debug layers (arrows, the foot ray and its ring). They are real objects in the scene,
    /// lit like the rest of the world, so they read from any camera angle and can be hidden by what is in front of them.
    /// The meshes are built here once; nothing is imported.
    /// </summary>
    internal static class Gizmo3D
    {
        private const int Sides = 16;

        private static Mesh _cylinder;
        private static Mesh _cone;
        private static Mesh _ring;
        private static readonly Dictionary<Color, Material> Materials = new Dictionary<Color, Material>();

        /// <summary>A flat-shaded colour with a bit of emission so it holds under any light. Cached per colour.</summary>
        public static Material MaterialFor(Color color)
        {
            Material material;
            if (Materials.TryGetValue(color, out material) && material != null) return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = "Gizmo3D";
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.25f);
            material.SetFloat("_Cull", 0f); // the ring is a flat piece: visible from both sides
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.6f);
            Materials[color] = material;
            return material;
        }

        /// <summary>An object with a mesh and a material, without collider or shadows.</summary>
        public static Transform Create(string name, Mesh mesh, Material material, Transform parent)
        {
            var piece = new GameObject(name);
            piece.transform.SetParent(parent, false);
            piece.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = piece.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return piece.transform;
        }

        /// <summary>Radius 1, from z = 0 to z = 1, closed at the start.</summary>
        public static Mesh Cylinder()
        {
            if (_cylinder != null) return _cylinder;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i <= Sides; i++)
            {
                float angle = i * Mathf.PI * 2f / Sides;
                Vector3 radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                vertices.Add(radial); normals.Add(radial);
                vertices.Add(radial + Vector3.forward); normals.Add(radial);
            }
            for (int i = 0; i < Sides; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                triangles.AddRange(new[] { a, b, c, c, b, d });
            }
            // Cap at z = 0.
            int centre = vertices.Count;
            vertices.Add(Vector3.zero); normals.Add(Vector3.back);
            for (int i = 0; i <= Sides; i++)
            {
                float angle = i * Mathf.PI * 2f / Sides;
                vertices.Add(new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f)); normals.Add(Vector3.back);
            }
            for (int i = 0; i < Sides; i++) triangles.AddRange(new[] { centre, centre + 2 + i, centre + 1 + i });
            _cylinder = Build("Gizmo cylinder", vertices, normals, triangles);
            return _cylinder;
        }

        /// <summary>Base of radius 1 at z = 0, apex at z = 1.</summary>
        public static Mesh Cone()
        {
            if (_cone != null) return _cone;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i <= Sides; i++)
            {
                float angle = i * Mathf.PI * 2f / Sides;
                Vector3 radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                Vector3 normal = (radial + Vector3.forward * 0.5f).normalized;
                vertices.Add(radial); normals.Add(normal);
                vertices.Add(Vector3.forward); normals.Add(normal);
            }
            for (int i = 0; i < Sides; i++) triangles.AddRange(new[] { i * 2, i * 2 + 1, i * 2 + 2 });
            // Base.
            int centre = vertices.Count;
            vertices.Add(Vector3.zero); normals.Add(Vector3.back);
            for (int i = 0; i <= Sides; i++)
            {
                float angle = i * Mathf.PI * 2f / Sides;
                vertices.Add(new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f)); normals.Add(Vector3.back);
            }
            for (int i = 0; i < Sides; i++) triangles.AddRange(new[] { centre, centre + 2 + i, centre + 1 + i });
            _cone = Build("Gizmo cone", vertices, normals, triangles);
            return _cone;
        }

        /// <summary>A flat ring on the XZ plane, outer radius 1, inner radius 0.88.</summary>
        public static Mesh Ring()
        {
            if (_ring != null) return _ring;
            const int segments = 48;
            const float inner = 0.88f;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                vertices.Add(direction); normals.Add(Vector3.up);
                vertices.Add(direction * inner); normals.Add(Vector3.up);
            }
            for (int i = 0; i < segments; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                triangles.AddRange(new[] { a, c, b, b, c, d });
            }
            _ring = Build("Gizmo ring", vertices, normals, triangles);
            return _ring;
        }

        private static Mesh Build(string name, List<Vector3> vertices, List<Vector3> normals, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
