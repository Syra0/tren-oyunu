using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>Builds the station, the tree and the mountain.</summary>
    public sealed class SceneryModels
    {
        private readonly ModelKit _kit;

        public SceneryModels(ModelKit kit) => _kit = kit;

        /// <summary>The track passes along X through the origin. The platform is south of it, the building north.</summary>
        public GameObject Station()
        {
            var station = new GameObject("Station");
            Transform t = station.transform;
            Material door = _kit.Colour("Wood", "#6F5138");
            Material window = _kit.Colour("Station Window", "#6D93A3");

            _kit.Box(t, new Vector3(16f, 1.4f, 3.2f), new Vector3(0f, 0.1f, -3.35f), _kit.Colour("Platform", "#CBBDA3"), 0.06f);
            _kit.Box(t, new Vector3(16f, 0.1f, 0.3f), new Vector3(0f, 0.8f, -1.95f), _kit.Colour("Platform Edge", "#E3B04B"), 0.03f);

            _kit.Box(t, new Vector3(4.4f, 3f, 2.2f), new Vector3(-3.4f, 0.9f, 4.2f), _kit.Colour("Station Wall", "#E2CFAE"), 0.05f);
            _kit.Part(t, "Roof", _kit.Save("Station Roof", () => MeshFactory.Pyramid(5.3f, 1.3f, 3.1f)),
                new Vector3(-3.4f, 2.4f, 4.2f), _kit.Colour("Station Roof", "#9A4F3C"));
            _kit.Box(t, new Vector3(0.8f, 1.5f, 0.1f), new Vector3(-3.4f, 0.8f, 3.08f), door, 0.03f);
            foreach (float x in new[] { -4.7f, -2.1f })
                _kit.Box(t, new Vector3(0.8f, 0.8f, 0.1f), new Vector3(x, 1.4f, 3.08f), window, 0.03f);

            // The name board stands behind the track, so the train does not hide its top.
            foreach (float x in new[] { 1.9f, 5.1f })
                _kit.Box(t, new Vector3(0.16f, 5f, 0.16f), new Vector3(x, 1.7f, 2.6f), door, 0.03f);
            _kit.Box(t, new Vector3(4.2f, 1.1f, 0.14f), new Vector3(3.5f, 4.3f, 2.6f), _kit.Colour("Train Dark", "#2F3340"), 0.05f);
            return station;
        }

        public GameObject Tree()
        {
            var tree = new GameObject("Tree");
            Transform t = tree.transform;
            Material leaves = _kit.Colour("Leaves", "#5D8A4F");
            _kit.Part(t, "Trunk", _kit.Save("Trunk", () => MeshFactory.Capsule(0.16f, 1.4f, 8, 2)), new Vector3(0f, 0.5f, 0f), _kit.Colour("Wood", "#6F5138"));
            _kit.Part(t, "Leaves", _kit.Save("Leaves", () => MeshFactory.Capsule(0.95f, 0f, 14, 5)), new Vector3(0f, 1.9f, 0f), leaves);
            _kit.Part(t, "Top", _kit.Save("Top Leaves", () => MeshFactory.Capsule(0.65f, 0f, 12, 4)), new Vector3(0.4f, 2.6f, 0.1f), _kit.Colour("Light Leaves", "#6F9C5C"));
            return _kit.Merge(tree, "Tree");
        }

        public GameObject Mountain()
        {
            var mountain = new GameObject("Mountain");
            _kit.Part(mountain.transform, "Rock", _kit.Save("Mountain", () => MeshFactory.Pyramid(20f, 14f, 16f)),
                Vector3.zero, _kit.Colour("Rock", "#8C9384"));
            _kit.Part(mountain.transform, "Snow", _kit.Save("Snow", () => MeshFactory.Pyramid(6.4f, 4.5f, 5.1f)),
                new Vector3(0f, 9.7f, 0f), _kit.Colour("Snow", "#F1F0EA"));
            return mountain;
        }
    }
}
