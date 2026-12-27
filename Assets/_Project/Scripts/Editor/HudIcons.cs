using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// Draws the pictures of the screen with maths: rounded panels, dots and icons. All are white, so any colour can be
    /// put on them. Each shape is a function that says how far a point is from its edge: below zero is inside.
    /// </summary>
    public sealed class HudIcons
    {
        private const string Folder = "Assets/_Project/Art/Hud";
        private readonly Dictionary<string, Sprite> _saved = new Dictionary<string, Sprite>();

        public HudIcons() => Directory.CreateDirectory(Folder);

        /// <summary>Its corners keep their size when it is stretched.</summary>
        public Sprite Rounded => Save("Rounded", 64, 24, p => Box(p, Vector2.zero, Vector2.one, 0.62f));

        public Sprite Dot => Save("Dot", 64, 0, p => p.magnitude - 0.96f);

        public Sprite Coin => Save("Coin", 128, 0, p =>
            Cut(p.magnitude - 0.95f, Mathf.Min(Mathf.Abs(p.magnitude - 0.74f) - 0.05f, Box(p, Vector2.zero, new Vector2(0.09f, 0.42f), 0.08f))));

        public Sprite Person => Save("Person", 128, 0, p => Mathf.Min((p - new Vector2(0f, 0.48f)).magnitude - 0.4f,
            Mathf.Max(Box(p, new Vector2(0f, -0.72f), new Vector2(0.72f, 0.72f), 0.6f), -0.92f - p.y)));

        public Sprite Wagon => Save("Wagon", 128, 0, p =>
        {
            float body = Box(p, new Vector2(0f, 0.1f), new Vector2(0.96f, 0.52f), 0.2f);
            for (int i = -1; i <= 1; i++) body = Cut(body, Box(p, new Vector2(i * 0.56f, 0.22f), new Vector2(0.2f, 0.2f), 0.06f));
            float wheels = Mathf.Min((p - new Vector2(-0.5f, -0.56f)).magnitude, (p - new Vector2(0.5f, -0.56f)).magnitude) - 0.2f;
            return Mathf.Min(body, wheels);
        });

        public Sprite Speed => Save("Speed", 128, 0, p => Mathf.Min(Arrow(p + new Vector2(0.4f, 0f)), Arrow(p - new Vector2(0.4f, 0f))));

        public Sprite Warning => Save("Warning", 128, 0, p =>
        {
            float side = 0.87f * Mathf.Abs(p.x) + 0.5f * (p.y + 0.08f) - 0.42f;
            float triangle = Mathf.Max(side, -0.66f - p.y) - 0.1f;
            float mark = Mathf.Min(Box(p, new Vector2(0f, 0.06f), new Vector2(0.09f, 0.3f), 0.08f), (p - new Vector2(0f, -0.46f)).magnitude - 0.11f);
            return Cut(triangle, mark);
        });

        public Sprite Triangle => Save("Triangle", 64, 0, p => Mathf.Max(0.87f * Mathf.Abs(p.x) + 0.5f * p.y - 0.42f, -0.7f - p.y));

        public Sprite Undo => Save("Undo", 128, 0, p =>
        {
            float ring = Mathf.Abs((p - new Vector2(0.1f, -0.1f)).magnitude - 0.58f) - 0.12f;
            float half = Mathf.Max(ring, -0.1f - p.y); // The upper half of a ring, with an arrow at its left end.
            float head = Mathf.Max(0.8f * Mathf.Abs(p.x + 0.48f) - 0.6f * (p.y + 0.58f), p.y + 0.06f);
            return Mathf.Min(half, head);
        });

        private static float Arrow(Vector2 p)
        {
            var tip = new Vector2(0.28f, 0f);
            return Mathf.Min(Line(p, new Vector2(-0.24f, 0.55f), tip), Line(p, new Vector2(-0.24f, -0.55f), tip)) - 0.15f;
        }

        private static float Cut(float shape, float hole) => Mathf.Max(shape, -hole);

        private static float Box(Vector2 p, Vector2 centre, Vector2 half, float radius)
        {
            float x = Mathf.Abs(p.x - centre.x) - half.x + radius, y = Mathf.Abs(p.y - centre.y) - half.y + radius;
            return new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude + Mathf.Min(Mathf.Max(x, y), 0f) - radius;
        }

        private static float Line(Vector2 p, Vector2 from, Vector2 to)
        {
            Vector2 along = to - from;
            return (p - from - along * Mathf.Clamp01(Vector2.Dot(p - from, along) / along.sqrMagnitude)).magnitude;
        }

        /// <summary>The middle of the picture is 0, its edges are -1 and 1.</summary>
        private Sprite Save(string name, int size, int border, Func<Vector2, float> shape)
        {
            if (_saved.TryGetValue(name, out Sprite sprite)) return sprite;

            var picture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float distance = shape(new Vector2(x + 0.5f, y + 0.5f) * 2f / size - Vector2.one);
                    picture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - distance * size * 0.5f))); // Soft for one pixel.
                }

            string path = $"{Folder}/{name}.png";
            File.WriteAllBytes(path, picture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = Vector4.one * border;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = border == 0; // Icons are drawn smaller than they are.
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return _saved[name] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
