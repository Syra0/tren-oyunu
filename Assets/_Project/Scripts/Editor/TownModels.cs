using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>Builds what stands around the stations: people, buildings, houses and harbour and beach things.</summary>
    public sealed class TownModels
    {
        private static readonly string[] Shirts = { "#B5533C", "#4F7F6D", "#D6A441", "#5B6FA3", "#A8557A", "#D9D2C3", "#6F8F5F", "#34506E" };
        private static readonly string[] Trousers = { "#3D4A5C", "#574A42", "#2F3340" };
        private static readonly string[] Skins = { "#E2B48F", "#9C6A48", "#EDC3A0", "#C98F68" };
        private static readonly string[] Hairs = { "#3A2C24", "#241D1A", "#A5673A", "#8B5A33" };
        private static readonly string[] Facades = { "#C9D3DC", "#D8C7AC", "#A9B7C4", "#C49A82", "#E2DED2" };
        private static readonly string[] Walls = { "#EADBC0", "#D9B99B", "#C9D2C0" };
        private static readonly string[] Boxes = { "#B5533C", "#3F6F9A", "#D6A441", "#4F7F6D" };

        private readonly ModelKit _kit;
        private readonly Texture2D _windows;

        public TownModels(ModelKit kit)
        {
            _kit = kit;
            _windows = kit.SavePicture("Windows", WindowPicture());
        }

        public const int PersonKinds = 8;

        /// <summary>A person with arms, legs and hair, standing at the origin and looking along +Z.</summary>
        public GameObject Person(int kind) => Person(kind, false);

        /// <summary>The same person sitting on the origin, with the legs forward.</summary>
        public GameObject SittingPerson(int kind) => Person(kind, true);

        private GameObject Person(int kind, bool sits)
        {
            var person = new GameObject("Person");
            Transform t = person.transform;
            Material shirt = Pick("Shirt", Shirts, kind), leg = Pick("Trousers", Trousers, kind);
            Material skin = Pick("Skin", Skins, kind), hair = Pick("Hair", Hairs, kind / 2);
            float down = sits ? 0.42f : 0f; // The same as sittingDrop in PassengerView.

            foreach (float side in new[] { -1f, 1f })
            {
                Transform thigh = Ball(t, 0.085f, 0.3f, sits ? new Vector3(side * 0.12f, 0.09f, 0.2f) : new Vector3(side * 0.12f, 0.27f, 0f), leg);
                if (sits) thigh.localRotation = Quaternion.Euler(90f, 0f, 0f);
                Ball(t, 0.065f, 0.36f, new Vector3(side * 0.31f, 0.79f - down, 0f), shirt).localRotation = Quaternion.Euler(0f, 0f, side * 13f);
                Ball(t, 0.075f, 0f, new Vector3(side * 0.37f, 0.52f - down, 0f), skin);
            }

            Ball(t, 0.2f, 0.34f, new Vector3(0f, 0.8f - down, 0f), shirt);
            Ball(t, 0.21f, 0f, new Vector3(0f, 1.32f - down, 0f), skin);
            Ball(t, 0.225f, 0f, new Vector3(0f, 1.38f - down, -0.045f), hair);
            return _kit.Merge(person, (sits ? "Sitting " : "Person ") + kind);
        }

        /// <summary>A golden hat, so VIPs can be seen in the crowd.</summary>
        public GameObject VipHat()
        {
            var hat = new GameObject("Vip Hat");
            Material gold = _kit.CanGlow(_kit.Colour("Vip Gold", "#F2BE3C"), new Color(0.35f, 0.22f, 0.03f));
            _kit.Primitive(hat.transform, PrimitiveType.Cylinder, new Vector3(0.62f, 0.02f, 0.62f), Vector3.zero, gold);
            _kit.Primitive(hat.transform, PrimitiveType.Cylinder, new Vector3(0.36f, 0.12f, 0.36f), new Vector3(0f, 0.12f, 0f), gold);
            return _kit.Merge(hat, "Vip Hat");
        }

        /// <summary>A red exclamation mark for angry people.</summary>
        public GameObject AngryMark()
        {
            var mark = new GameObject("Angry Mark");
            Material red = _kit.CanGlow(_kit.Colour("Angry Red", "#E0382E"), new Color(0.6f, 0.05f, 0.03f));
            Ball(mark.transform, 0.09f, 0.32f, new Vector3(0f, 0.38f, 0f), red);
            Ball(mark.transform, 0.09f, 0f, Vector3.zero, red);
            return _kit.Merge(mark, "Angry Mark");
        }

        /// <summary>A block with rows of windows. Heights are in floors of 3 units.</summary>
        public GameObject Building(int width, int floors, int depth, int kind)
        {
            var building = new GameObject("Building");
            Transform t = building.transform;
            Material wall = Pick("Facade", Facades, kind);
            _kit.SetPicture(wall, _windows);
            Material roof = _kit.Colour("Flat Roof", "#8E9096");
            float height = floors * 3f;

            AddWalls(t, width, height, depth, wall, 0f);
            _kit.Box(t, new Vector3(width + 0.4f, 0.5f, depth + 0.4f), new Vector3(0f, height + 0.1f, 0f), roof, 0.05f);
            if (floors >= 10) // Tall ones get a narrower top.
            {
                AddWalls(t, width - 3, 6f, depth - 3, wall, height + 0.3f);
                _kit.Box(t, new Vector3(width - 2.6f, 0.4f, depth - 2.6f), new Vector3(0f, height + 6.4f, 0f), roof, 0.05f);
                _kit.Box(t, new Vector3(0.25f, 5f, 0.25f), new Vector3(0f, height + 8.8f, 0f), roof, 0.05f);
            }
            else
                _kit.Box(t, new Vector3(2f, 1.2f, 2f), new Vector3(width * 0.2f, height + 0.9f, 0f), roof, 0.05f);

            GameObject merged = _kit.Merge(building, $"Building {width} {floors} {depth} {kind % Facades.Length}");
            Bounds bounds = merged.GetComponent<MeshFilter>().sharedMesh.bounds;
            var solid = merged.AddComponent<BoxCollider>(); // Keeps the camera out.
            solid.center = bounds.center;
            solid.size = bounds.size;
            return merged;
        }

        public GameObject House(int kind, bool wooden)
        {
            var house = new GameObject("House");
            Transform t = house.transform;
            Material wall = wooden ? _kit.Colour("Log Wall", "#9A7250") : Pick("House Wall", Walls, kind);
            Material roof = wooden ? _kit.Colour("Dark Roof", "#5B4A44") : _kit.Colour("Station Roof", "#9A4F3C");
            Material door = _kit.Colour("Wood", "#6F5138"), window = _kit.Colour("Station Window", "#6D93A3");
            float width = 4.4f + kind % 3 * 0.6f;

            _kit.Box(t, new Vector3(width, 3.4f, 4f), new Vector3(0f, 1.2f, 0f), wall, 0.05f); // Partly in the ground.
            _kit.Part(t, "Roof", _kit.Save("House Roof " + kind % 3, () => MeshFactory.Pyramid(width + 0.9f, 2.1f, 4.9f)),
                new Vector3(0f, 2.9f, 0f), roof);
            _kit.Box(t, new Vector3(0.5f, 1.7f, 0.5f), new Vector3(width * 0.25f, 4f, 0.7f), _kit.Colour("Chimney", "#8A6F62"), 0.04f);
            _kit.Box(t, new Vector3(0.9f, 1.7f, 0.1f), new Vector3(0f, 0.85f, -2.02f), door, 0.03f);
            foreach (float x in new[] { -width * 0.31f, width * 0.31f })
                _kit.Box(t, new Vector3(0.8f, 0.8f, 0.1f), new Vector3(x, 1.7f, -2.02f), window, 0.03f);
            foreach (float z in new[] { -1f, 1f })
                _kit.Box(t, new Vector3(0.1f, 0.8f, 0.8f), new Vector3(width * 0.5f, 1.7f, z), window, 0.03f);
            return _kit.Merge(house, $"House {kind % 3} {wooden}");
        }

        public GameObject Containers(int kind)
        {
            var stack = new GameObject("Containers");
            for (int i = 0; i < 3; i++)
                _kit.Box(stack.transform, new Vector3(6f, 2.4f, 2.4f), new Vector3(i == 2 ? 0.8f : 0f, i == 2 ? 3.6f : 1.2f, i == 1 ? 2.6f : 0f),
                    Pick("Container", Boxes, kind + i), 0.08f);
            return _kit.Merge(stack, "Containers " + kind);
        }

        public GameObject Crane()
        {
            var crane = new GameObject("Crane");
            Transform t = crane.transform;
            Material steel = _kit.Colour("Crane", "#D08A35");
            foreach (float x in new[] { -2.5f, 2.5f })
                foreach (float z in new[] { -2f, 2f })
                    _kit.Box(t, new Vector3(0.5f, 13f, 0.5f), new Vector3(x, 6f, z), steel, 0.05f);
            _kit.Box(t, new Vector3(6f, 0.7f, 5f), new Vector3(0f, 12f, 0f), steel, 0.05f);
            _kit.Box(t, new Vector3(0.8f, 0.8f, 20f), new Vector3(0f, 12.9f, 5f), steel, 0.05f);
            _kit.Box(t, new Vector3(1.8f, 1.6f, 1.8f), new Vector3(0f, 11f, 1f), _kit.Colour("Train White", "#E9E7E1"), 0.1f);
            _kit.Box(t, new Vector3(0.12f, 6f, 0.12f), new Vector3(0f, 9.6f, 12f), _kit.Colour("Train Dark", "#2F3340"), 0.02f);
            return _kit.Merge(crane, "Crane");
        }

        /// <summary>A ship that floats with its waterline at y = 0.</summary>
        public GameObject Ship()
        {
            var ship = new GameObject("Ship");
            Transform t = ship.transform;
            var side = new[] { new Vector2(-8f, -1f), new Vector2(8f, -1f), new Vector2(11f, 2.4f), new Vector2(-9f, 2.2f) };
            _kit.Part(t, "Hull", _kit.Save("Hull", () => MeshFactory.Extrude(side, 5f)), Vector3.zero, _kit.Colour("Hull", "#A8443A"));
            _kit.Box(t, new Vector3(4f, 3.6f, 3.6f), new Vector3(-5.5f, 3.8f, 0f), _kit.Colour("Train White", "#E9E7E1"), 0.1f);
            _kit.Box(t, new Vector3(1.2f, 2.4f, 1.2f), new Vector3(-6f, 6.4f, 0f), _kit.Colour("Train Dark", "#2F3340"), 0.1f);
            for (int i = 0; i < 3; i++)
                _kit.Box(t, new Vector3(3.6f, 2f, 2.2f), new Vector3(-0.8f + i * 3.8f, 3.2f, 0f), Pick("Container", Boxes, i), 0.08f);
            return _kit.Merge(ship, "Ship");
        }

        public GameObject RowingBoat()
        {
            var boat = new GameObject("Rowing Boat");
            var side = new[] { new Vector2(-1.4f, -0.3f), new Vector2(1.4f, -0.3f), new Vector2(1.9f, 0.4f), new Vector2(-1.8f, 0.4f) };
            _kit.Part(boat.transform, "Hull", _kit.Save("Small Hull", () => MeshFactory.Extrude(side, 1.2f)), Vector3.zero, _kit.Colour("Wood", "#6F5138"));
            _kit.Box(boat.transform, new Vector3(2.4f, 0.1f, 0.9f), new Vector3(0f, 0.42f, 0f), _kit.Colour("Pier", "#A88860"), 0.02f);
            return _kit.Merge(boat, "Rowing Boat");
        }

        /// <summary>A wooden pier that runs along +Z from the origin.</summary>
        public GameObject Pier()
        {
            var pier = new GameObject("Pier");
            Material wood = _kit.Colour("Pier", "#A88860");
            _kit.Box(pier.transform, new Vector3(2f, 0.25f, 16f), new Vector3(0f, 0.7f, 8f), wood, 0.03f);
            for (float z = 1f; z < 16f; z += 4.5f)
                foreach (float x in new[] { -0.9f, 0.9f })
                    _kit.Box(pier.transform, new Vector3(0.25f, 5f, 0.25f), new Vector3(x, -1.4f, z), wood, 0.03f);
            return _kit.Merge(pier, "Pier");
        }

        public GameObject Umbrella(int kind)
        {
            var umbrella = new GameObject("Umbrella");
            Transform t = umbrella.transform;
            _kit.Box(t, new Vector3(0.1f, 2.4f, 0.1f), new Vector3(0f, 1f, 0f), _kit.Colour("Train White", "#E9E7E1"), 0.02f);
            _kit.Part(t, "Top", _kit.Save("Umbrella Top", () => MeshFactory.Pyramid(3f, 0.8f, 3f)), new Vector3(0f, 2.1f, 0f), Pick("Container", Boxes, kind));
            _kit.Box(t, new Vector3(0.9f, 0.12f, 2.2f), new Vector3(1.4f, 0.12f, 0f), Pick("Shirt", Shirts, kind + 5), 0.04f);
            return _kit.Merge(umbrella, "Umbrella " + kind);
        }

        public GameObject Palm()
        {
            var palm = new GameObject("Palm");
            Transform t = palm.transform;
            _kit.Box(t, new Vector3(0.35f, 5.4f, 0.35f), new Vector3(0f, 2.4f, 0f), _kit.Colour("Palm Trunk", "#A07F56"), 0.1f);
            for (int i = 0; i < 7; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 360f / 7f, -24f);
                _kit.Box(t, new Vector3(2.6f, 0.12f, 0.6f), new Vector3(0f, 5.1f, 0f) + turn * Vector3.right * 1.3f,
                    _kit.Colour("Palm Leaves", "#5E9A55"), 0.05f).localRotation = turn;
            }

            return _kit.Merge(palm, "Palm");
        }

        private void AddWalls(Transform parent, float width, float height, float depth, Material wall, float bottom)
        {
            Mesh mesh = _kit.Save($"Walls {width} {height} {depth}", () => MeshFactory.Walls(width, height, depth, 3f));
            _kit.Part(parent, "Walls", mesh, Vector3.up * bottom, wall);
        }

        private Transform Ball(Transform parent, float radius, float length, Vector3 position, Material material)
        {
            Mesh mesh = _kit.Save(CapsuleName(radius, length), () => MeshFactory.Capsule(radius, length, 10, 3));
            return _kit.Part(parent, "Ball", mesh, position, material);
        }

        private static string CapsuleName(float radius, float length) =>
            string.Format(System.Globalization.CultureInfo.InvariantCulture, "Capsule {0} {1}", radius, length);

        private Material Pick(string name, string[] colours, int kind)
        {
            int index = kind % colours.Length;
            return _kit.Colour($"{name} {index + 1}", colours[index]);
        }

        private static Texture2D WindowPicture()
        {
            const int size = 64; // One floor high and one window wide.
            var picture = new Texture2D(size, size, TextureFormat.RGB24, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool glass = x > 11 && x < 52 && y > 16 && y < 52;
                    bool bar = Mathf.Abs(x - 32) < 2;
                    picture.SetPixel(x, y, !glass ? Color.white : bar ? new Color(0.8f, 0.82f, 0.85f) : new Color(0.36f, 0.47f, 0.58f));
                }

            return picture;
        }
    }
}
