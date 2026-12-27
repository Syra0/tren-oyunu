using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrenOyunu.EditorTools
{
    /// <summary>Shared tools for building models: coloured materials, saved meshes, parts and prefabs.</summary>
    public sealed class ModelKit
    {
        private const string Root = "Assets/_Project";
        private const string MeshFile = Root + "/Art/Models.asset";

        private readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();
        private readonly Dictionary<string, Mesh> _meshes = new Dictionary<string, Mesh>();

        public ModelKit()
        {
            foreach (string folder in new[] { "Art/Materials", "Prefabs", "Scenes" })
                Directory.CreateDirectory(Root + "/" + folder);
            AssetDatabase.Refresh();
            AssetDatabase.DeleteAsset(MeshFile);
            AssetDatabase.CreateAsset(new Mesh { name = "Models" }, MeshFile);
        }

        public Material Colour(string name, string hex, float alpha = 1f)
        {
            if (_materials.TryGetValue(name, out Material material)) return material;

            string path = $"{Root}/Art/Materials/{name}.mat";
            material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }

            ColorUtility.TryParseHtmlString(hex, out Color colour);
            colour.a = alpha;
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", alpha < 1f ? 0.85f : 0.2f);
            if (alpha < 1f) MakeTransparent(material);
            EditorUtility.SetDirty(material);
            return _materials[name] = material;
        }

        /// <summary>
        /// Lets a material shine. The default glow is too weak to see, so it stays dark until a script changes it.
        /// Without the direct emission flag Unity switches the shine off again when it loads the material.
        /// </summary>
        public Material CanGlow(Material material, Color? glow = null)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", glow ?? new Color(0.004f, 0.004f, 0.004f));
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Saves a mesh once under its name and reuses it after that.</summary>
        public Mesh Save(string name, System.Func<Mesh> create)
        {
            if (_meshes.TryGetValue(name, out Mesh mesh)) return mesh;
            mesh = create();
            mesh.name = name;
            AssetDatabase.AddObjectToAsset(mesh, MeshFile);
            return _meshes[name] = mesh;
        }

        public Transform Box(Transform parent, Vector3 size, Vector3 position, Material material, float radius = 0.08f)
        {
            Mesh mesh = Save(FormattableString($"Box {size.x} {size.y} {size.z} {radius}"),
                () => MeshFactory.RoundedBox(size, radius));
            return Part(parent, "Box", mesh, position, material);
        }

        public Transform Part(Transform parent, string name, Mesh mesh, Vector3 position, params Material[] materials)
        {
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterials = materials;
            return part.transform;
        }

        public Transform Primitive(Transform parent, PrimitiveType type, Vector3 size, Vector3 position, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        /// <summary>A line of text in the world that can be read from the south, or from the north when turned.</summary>
        public TMP_Text Text(Transform parent, Vector2 size, Vector3 position, bool turned, string content, Color colour)
        {
            var label = new GameObject("Text").AddComponent<TextMeshPro>();
            label.transform.SetParent(parent, false);
            label.transform.localPosition = position;
            label.transform.localRotation = Quaternion.Euler(0f, turned ? 180f : 0f, 0f);
            label.rectTransform.sizeDelta = size;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true;
            label.fontSizeMin = 1f;
            label.fontSizeMax = 40f;
            label.fontStyle = FontStyles.Bold;
            label.color = colour;
            label.text = content;
            return label;
        }

        /// <summary>
        /// Joins all parts of a model into one mesh with one part per material, so Unity draws it with little work.
        /// The mesh is saved under the name and reused. Returns a new object in place of the model.
        /// </summary>
        public GameObject Merge(GameObject model, string name)
        {
            var parts = new Dictionary<Material, List<CombineInstance>>();
            foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>())
            {
                Material[] materials = filter.GetComponent<MeshRenderer>().sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (!parts.TryGetValue(materials[i], out List<CombineInstance> list))
                        parts.Add(materials[i], list = new List<CombineInstance>());
                    list.Add(new CombineInstance
                    {
                        mesh = filter.sharedMesh, subMeshIndex = i,
                        transform = model.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix
                    });
                }
            }

            Mesh mesh = Save("Merged " + name, () => MergeMeshes(parts.Values));
            var merged = new GameObject(model.name, typeof(MeshFilter), typeof(MeshRenderer));
            merged.GetComponent<MeshFilter>().sharedMesh = mesh;
            merged.GetComponent<MeshRenderer>().sharedMaterials = new List<Material>(parts.Keys).ToArray();
            Object.DestroyImmediate(model);
            return merged;
        }

        /// <summary>Saves a picture as a PNG file in the project and loads it as a texture.</summary>
        public Texture2D SavePicture(string name, Texture2D picture)
        {
            string path = $"{Root}/Art/{name}.png";
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public void SetPicture(Material material, Texture2D picture)
        {
            material.SetTexture("_BaseMap", picture);
            EditorUtility.SetDirty(material);
        }

        public GameObject SavePrefab(GameObject model, string name)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(model, $"{Root}/Prefabs/{name}.prefab");
            Object.DestroyImmediate(model);
            return prefab;
        }

        private static Mesh MergeMeshes(ICollection<List<CombineInstance>> parts)
        {
            var joined = new List<CombineInstance>();
            foreach (List<CombineInstance> part in parts)
            {
                var mesh = new Mesh();
                mesh.CombineMeshes(part.ToArray(), true, true);
                joined.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.identity });
            }

            var result = new Mesh();
            result.CombineMeshes(joined.ToArray(), false, false);
            foreach (CombineInstance part in joined) Object.DestroyImmediate(part.mesh);
            result.RecalculateBounds();
            return result;
        }

        private static string FormattableString(System.FormattableString text) =>
            text.ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static void MakeTransparent(Material material)
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.One);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
        }
    }
}
