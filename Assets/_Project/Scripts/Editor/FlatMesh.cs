using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrenOyunu.EditorTools
{
    /// <summary>Collects flat faces and turns them into a mesh. Corners are given clockwise as seen from outside.</summary>
    public sealed class FlatMesh
    {
        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<int>[] _triangles = { new List<int>(), new List<int>(), new List<int>() };

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, int material)
        {
            foreach (Vector3 corner in new[] { a, b, c })
            {
                _triangles[material].Add(_vertices.Count);
                _vertices.Add(corner); // Corners are not shared between faces, so every face keeps a sharp edge.
                _uvs.Add(Vector2.zero);
            }
        }

        /// <param name="picture">How many times the material's picture repeats across and up the face.</param>
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int material, Vector2 picture = default)
        {
            int first = _vertices.Count;
            _vertices.AddRange(new[] { a, b, c, d });
            _uvs.AddRange(new[] { Vector2.zero, new Vector2(0f, picture.y), picture, new Vector2(picture.x, 0f) });
            _triangles[material].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }

        public Mesh ToMesh(int materialCount)
        {
            var mesh = new Mesh { indexFormat = _vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(_vertices);
            mesh.SetUVs(0, _uvs);
            mesh.subMeshCount = materialCount;
            for (int i = 0; i < materialCount; i++) mesh.SetTriangles(_triangles[i], i);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
