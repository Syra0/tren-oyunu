using System.Collections.Generic;
using TrenOyunu.Runtime;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>Makes the simple shapes that the models are built from.</summary>
    public static class MeshFactory
    {
        /// <summary>A box with rounded edges, centred on its origin.</summary>
        public static Mesh RoundedBox(Vector3 size, float radius)
        {
            const int steps = 3;
            Vector3 half = size * 0.5f;
            radius = Mathf.Min(radius, half.x * 0.95f, half.y * 0.95f, half.z * 0.95f);
            Vector3 inner = half - Vector3.one * radius;

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            const int side = (steps + 1) * 2;

            for (int axis = 0; axis < 3; axis++)
            {
                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int first = vertices.Count;
                    for (int j = 0; j < side; j++)
                        for (int i = 0; i < side; i++)
                        {
                            Vector3 p = default;
                            p[axis] = sign * half[axis];
                            p[u] = EdgeStep(i, half[u], radius, steps);
                            p[v] = EdgeStep(j, half[v], radius, steps);
                            var core = new Vector3(
                                Mathf.Clamp(p.x, -inner.x, inner.x),
                                Mathf.Clamp(p.y, -inner.y, inner.y),
                                Mathf.Clamp(p.z, -inner.z, inner.z));
                            Vector3 normal = (p - core).normalized;
                            vertices.Add(core + normal * radius);
                            normals.Add(normal);
                        }

                    for (int j = 0; j < side - 1; j++)
                        for (int i = 0; i < side - 1; i++)
                        {
                            int a = first + j * side + i, b = a + 1, c = a + side, d = c + 1;
                            if (sign > 0) triangles.AddRange(new[] { a, b, d, a, d, c });
                            else triangles.AddRange(new[] { a, d, b, a, c, d });
                        }
                }
            }

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>A flat side view, given anticlockwise in X and Y, made solid along Z. It must be convex.</summary>
        public static Mesh Extrude(Vector2[] outline, float depth)
        {
            var solid = new FlatMesh();
            float z = depth * 0.5f;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                solid.Quad(new Vector3(a.x, a.y, -z), new Vector3(b.x, b.y, -z),
                    new Vector3(b.x, b.y, z), new Vector3(a.x, a.y, z), 0);
                if (i == 0 || i == outline.Length - 1) continue;
                Vector2 o = outline[0];
                solid.Triangle(new Vector3(o.x, o.y, -z), new Vector3(b.x, b.y, -z), new Vector3(a.x, a.y, -z), 0);
                solid.Triangle(new Vector3(o.x, o.y, z), new Vector3(a.x, a.y, z), new Vector3(b.x, b.y, z), 0);
            }

            return solid.ToMesh(1);
        }

        /// <summary>A pyramid standing on its origin, used for roofs and mountains.</summary>
        public static Mesh Pyramid(float width, float height, float depth)
        {
            var solid = new FlatMesh();
            var top = new Vector3(0f, height, 0f);
            Vector3 a = new Vector3(-width, 0f, -depth) * 0.5f, b = new Vector3(width, 0f, -depth) * 0.5f;
            Vector3 c = -a, d = -b;
            solid.Triangle(a, top, b, 0);
            solid.Triangle(b, top, c, 0);
            solid.Triangle(c, top, d, 0);
            solid.Triangle(d, top, a, 0);
            solid.Quad(a, b, c, d, 0);
            return solid.ToMesh(1);
        }

        /// <summary>Four walls standing on the origin. The picture on them repeats every tile units.</summary>
        public static Mesh Walls(float width, float height, float depth, float tile)
        {
            var solid = new FlatMesh();
            foreach (Vector3 outward in new[] { Vector3.back, Vector3.right, Vector3.forward, Vector3.left })
            {
                Vector3 right = Vector3.Cross(Vector3.up, -outward);
                bool isEnd = outward.x != 0f;
                float length = isEnd ? depth : width;
                Vector3 middle = outward * ((isEnd ? width : depth) * 0.5f), side = right * (length * 0.5f), up = Vector3.up * height;
                solid.Quad(middle - side, middle - side + up, middle + side + up, middle + side, 0,
                    new Vector2(Mathf.Round(length / tile), Mathf.Round(height / tile)));
            }

            return solid.ToMesh(1);
        }

        /// <summary>A flat circle with radius 1 that faces up.</summary>
        public static Mesh Disc(int corners)
        {
            var solid = new FlatMesh();
            for (int i = 0; i < corners; i++)
            {
                float a = Mathf.PI * 2f * i / corners, b = Mathf.PI * 2f * (i + 1) / corners;
                solid.Triangle(Vector3.zero, new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)), new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), 0);
            }

            return solid.ToMesh(1);
        }

        /// <summary>A standing capsule centred on the origin. With length 0 it is a ball.</summary>
        public static Mesh Capsule(float radius, float length, int around, int rings)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            for (int ring = 0; ring <= rings * 2 + 1; ring++) // Two rings lie on the middle, one for each half.
            {
                bool top = ring > rings;
                float angle = Mathf.PI * 0.5f * (top ? (float)(ring - rings - 1) / rings : (float)ring / rings - 1f);
                for (int i = 0; i <= around; i++)
                {
                    float turn = Mathf.PI * 2f * i / around;
                    var normal = new Vector3(Mathf.Cos(angle) * Mathf.Cos(turn), Mathf.Sin(angle), Mathf.Cos(angle) * Mathf.Sin(turn));
                    normals.Add(normal);
                    vertices.Add(normal * radius + Vector3.up * (top ? length * 0.5f : -length * 0.5f));
                }
            }

            for (int ring = 0; ring <= rings * 2; ring++)
                for (int i = 0; i < around; i++)
                {
                    int a = ring * (around + 1) + i, b = a + 1, c = a + around + 1, d = c + 1;
                    triangles.AddRange(new[] { a, c, d, a, d, b });
                }

            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Gravel (material 0), sleepers (1) and rails (2) along a part of a track.</summary>
        public static Mesh Rails(RailTrack track, float from, float to)
        {
            var solid = new FlatMesh();
            const float step = 1.5f;
            int count = Mathf.Max(1, Mathf.RoundToInt((to - from) / step));
            for (int i = 0; i < count; i++)
            {
                float start = Mathf.Lerp(from, to, (float)i / count);
                float end = Mathf.Lerp(from, to, (float)(i + 1) / count);
                Strip(solid, track, start, end, -1.25f, 1.25f, -0.9f, 0.1f, 0);
                Strip(solid, track, start, end, -0.68f, -0.56f, 0.18f, 0.34f, 2);
                Strip(solid, track, start, end, 0.56f, 0.68f, 0.18f, 0.34f, 2);
                foreach (float part in new[] { 0.25f, 0.75f })
                {
                    float middle = Mathf.Lerp(start, end, part);
                    Strip(solid, track, middle - 0.15f, middle + 0.15f, -1f, 1f, 0.08f, 0.2f, 1);
                }
            }

            return solid.ToMesh(3);
        }

        /// <summary>A long box that follows the track. It has no bottom, because nobody sees it.</summary>
        private static void Strip(FlatMesh solid, RailTrack track, float from, float to,
            float left, float right, float bottom, float top, int material)
        {
            track.Evaluate(from, out Vector3 a, out Vector3 aForward);
            track.Evaluate(to, out Vector3 b, out Vector3 bForward);
            Vector3 aSide = Vector3.Cross(Vector3.up, aForward).normalized, bSide = Vector3.Cross(Vector3.up, bForward).normalized;
            Vector3 low = Vector3.up * bottom, high = Vector3.up * top;
            Vector3 aLeft = a + aSide * left, aRight = a + aSide * right;
            Vector3 bLeft = b + bSide * left, bRight = b + bSide * right;
            solid.Quad(aLeft + high, bLeft + high, bRight + high, aRight + high, material);
            solid.Quad(bLeft + low, bLeft + high, aLeft + high, aLeft + low, material);
            solid.Quad(aRight + low, aRight + high, bRight + high, bRight + low, material);
            if (material != 1) return; // Only sleepers show their ends.
            solid.Quad(aLeft + low, aLeft + high, aRight + high, aRight + low, material);
            solid.Quad(bRight + low, bRight + high, bLeft + high, bLeft + low, material);
        }

        private static float EdgeStep(int index, float half, float radius, int steps)
        {
            return index <= steps
                ? -half + radius * index / steps
                : half - radius + radius * (index - steps - 1) / steps;
        }
    }
}
