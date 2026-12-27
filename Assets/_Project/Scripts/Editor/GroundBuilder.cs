using UnityEngine;
using UnityEngine.Rendering;

namespace TrenOyunu.EditorTools
{
    /// <summary>Turns a Landscape into a mesh and paints its picture: grass, sand, rock and city streets.</summary>
    public sealed class GroundBuilder
    {
        public const float BlockSize = 20f;

        private const float Cell = 4f;
        private const int PictureSize = 1024;

        private readonly Landscape _land;
        private readonly Vector3 _city, _forest;
        private readonly int _columns, _rows;
        private readonly float[,] _heights;

        public GroundBuilder(Landscape land, Vector3 city, Vector3 forest)
        {
            _land = land;
            _city = city;
            _forest = forest;
            _columns = Mathf.RoundToInt((Landscape.East - Landscape.West) / Cell);
            _rows = Mathf.RoundToInt((Landscape.North - Landscape.South) / Cell);
            _heights = new float[_columns + 1, _rows + 1];
            for (int i = 0; i <= _columns; i++)
                for (int j = 0; j <= _rows; j++)
                    _heights[i, j] = land.Height(Landscape.West + i * Cell, Landscape.South + j * Cell);
        }

        public Mesh Mesh()
        {
            var vertices = new Vector3[(_columns + 1) * (_rows + 1)];
            var uvs = new Vector2[vertices.Length];
            for (int i = 0; i <= _columns; i++)
                for (int j = 0; j <= _rows; j++)
                {
                    int index = i * (_rows + 1) + j;
                    vertices[index] = new Vector3(Landscape.West + i * Cell, _heights[i, j], Landscape.South + j * Cell);
                    uvs[index] = new Vector2((float)i / _columns, (float)j / _rows);
                }

            var triangles = new int[_columns * _rows * 6];
            int t = 0;
            for (int i = 0; i < _columns; i++)
                for (int j = 0; j < _rows; j++)
                {
                    int a = i * (_rows + 1) + j, b = a + 1, d = a + _rows + 1, c = d + 1;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                    triangles[t++] = a; triangles[t++] = c; triangles[t++] = d;
                }

            var mesh = new Mesh { indexFormat = IndexFormat.UInt32, vertices = vertices, uv = uvs, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public Texture2D Picture()
        {
            var pixels = new Color[PictureSize * PictureSize];
            for (int row = 0; row < PictureSize; row++)
                for (int column = 0; column < PictureSize; column++)
                    pixels[row * PictureSize + column] = ColourAt((column + 0.5f) / PictureSize, (row + 0.5f) / PictureSize);

            var picture = new Texture2D(PictureSize, PictureSize, TextureFormat.RGB24, false);
            picture.SetPixels(pixels);
            return picture;
        }

        /// <summary>True inside the built-up part of the city, where streets are painted.</summary>
        public static bool IsCity(Vector3 city, float x, float z)
        {
            float dx = (x - city.x + 45f) / 125f, dz = (z - city.z - 60f) / 115f;
            return dx * dx + dz * dz < 1f && z > city.z + 6f;
        }

        private Color ColourAt(float u, float v)
        {
            float x = Mathf.Lerp(Landscape.West, Landscape.East, u), z = Mathf.Lerp(Landscape.South, Landscape.North, v);
            float i = u * _columns, j = v * _rows;
            int i0 = Mathf.Min((int)i, _columns - 1), j0 = Mathf.Min((int)j, _rows - 1);
            float height = Mathf.Lerp(
                Mathf.Lerp(_heights[i0, j0], _heights[i0, j0 + 1], j - j0),
                Mathf.Lerp(_heights[i0 + 1, j0], _heights[i0 + 1, j0 + 1], j - j0), i - i0);
            float slope = Mathf.Max(
                Mathf.Abs(_heights[i0 + 1, j0] - _heights[i0, j0]), Mathf.Abs(_heights[i0, j0 + 1] - _heights[i0, j0])) / Cell;

            Color colour = Color.Lerp(Hex("#93B873"), Hex("#7FA862"), Mathf.PerlinNoise(x / 28f + 90f, z / 28f + 90f));
            float forest = Vector2.Distance(new Vector2(x, z), new Vector2(_forest.x, _forest.z));
            colour = Color.Lerp(Hex("#6E9455"), colour, Landscape.Smooth(60f, 140f, forest));
            colour = Color.Lerp(colour, Hex("#A3A48F"), Landscape.Smooth(30f, 48f, height) * 0.8f);
            colour = Color.Lerp(colour, Hex("#9B9A86"), Landscape.Smooth(0.6f, 1.1f, slope));
            colour = Color.Lerp(colour, Hex("#E6D3A3"), _land.Shore(x, z, height));

            if (IsCity(_city, x, z))
            {
                float across = Mathf.Repeat(x - _city.x, BlockSize), along = Mathf.Repeat(z - _city.z, BlockSize);
                colour = across < 5f || along < 5f ? Hex("#7C7F86") : Hex("#C3C0B6");
            }

            return colour;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color colour);
            return colour;
        }
    }
}
