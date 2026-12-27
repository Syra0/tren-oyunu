using TMPro;
using TrenOyunu.Runtime;
using UnityEditor;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>Builds the front car and the passenger wagon. Both point along +X and stand on the rails at y = 0.</summary>
    public sealed class TrainModels
    {
        /// <summary>The middle of each seat in a passenger wagon.</summary>
        public static readonly Vector3[] Seats =
        {
            new Vector3(-1.55f, 1.62f, -0.42f), new Vector3(-1.55f, 1.62f, 0.42f), new Vector3(-0.85f, 1.62f, -0.42f), new Vector3(-0.85f, 1.62f, 0.42f),
            new Vector3(0.85f, 1.62f, -0.42f), new Vector3(0.85f, 1.62f, 0.42f), new Vector3(1.55f, 1.62f, -0.42f), new Vector3(1.55f, 1.62f, 0.42f)
        };

        private readonly ModelKit _kit;
        private readonly Material _white, _red, _dark, _window, _glass, _grey, _gold, _seat, _light;

        public TrainModels(ModelKit kit)
        {
            _kit = kit;
            _white = kit.Colour("Train White", "#E9E7E1");
            _red = kit.Colour("Train Red", "#B8413C");
            _dark = kit.Colour("Train Dark", "#2F3340");
            _window = kit.CanGlow(kit.Colour("Train Window", "#7FA9BB"));
            _glass = kit.Colour("Train Glass", "#9CC4D4", 0.2f);
            _grey = kit.Colour("Train Grey", "#A9ADB3");
            _gold = kit.Colour("Train Gold", "#C8A35A");
            _seat = kit.Colour("Train Seat", "#3F6F9A");
            _light = kit.CanGlow(kit.Colour("Train Light", "#FFF0B8"));
        }

        /// <summary>True for windows and lamps, which shine at night.</summary>
        public bool Glows(Renderer part) => part.sharedMaterial == _window || part.sharedMaterial == _light;

        public GameObject FrontCar()
        {
            var car = new GameObject("Front Car");
            Transform t = car.transform;
            Shape(t, "Front Body", _white, 1.8f, -2f, 0.9f, 2.4f, 0.9f, 2.7f, 1.2f, 2.35f, 1.8f, -2f, 1.8f);
            Shape(t, "Front Windows", _dark, 1.7f, -2f, 1.8f, 2.35f, 1.8f, 1.65f, 2.75f, -2f, 2.75f);
            Shape(t, "Front Roof", _white, 1.8f, -2f, 2.75f, 1.65f, 2.75f, 1.25f, 2.98f, -2f, 2.98f);
            Shape(t, "Front Stripe", _red, 1.83f, -2.02f, 1.2f, 2.71f, 1.2f, 2.58f, 1.42f, -2.02f, 1.42f);

            Transform windshield = _kit.Box(t, new Vector3(0.05f, 1f, 1.4f), new Vector3(2.02f, 2.28f, 0f), _window, 0.02f);
            windshield.localRotation = Quaternion.Euler(0f, 0f, 36.4f);
            foreach (float z in new[] { -0.55f, 0.55f })
                _kit.Box(t, new Vector3(0.1f, 0.14f, 0.3f), new Vector3(2.66f, 1.12f, z), _light, 0.04f);

            foreach (float z in new[] { -0.86f, 0.86f })
            {
                foreach (float x in new[] { -0.35f, 0.65f })
                    _kit.Box(t, new Vector3(0.8f, 0.6f, 0.04f), new Vector3(x, 2.28f, z), _window, 0.02f);
                float outside = Mathf.Sign(z) * 0.91f;
                _kit.Box(t, new Vector3(0.75f, 1.75f, 0.05f), new Vector3(-1.35f, 1.85f, outside), _red, 0.02f);
                _kit.Box(t, new Vector3(0.4f, 0.6f, 0.07f), new Vector3(-1.35f, 2.28f, outside), _window, 0.02f);
            }

            _kit.Box(t, new Vector3(1.2f, 0.18f, 0.9f), new Vector3(-0.5f, 3.03f, 0f), _grey, 0.05f);
            Wheels(t, -1.2f, 1.3f);

            Light headlight = AddLight(t, "Headlight", LightType.Spot, new Vector3(2.8f, 1.5f, 0f), 45f, 260f);
            headlight.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(9f, 0f, 0f); // Ahead and a little down.
            headlight.spotAngle = 60f;
            headlight.innerSpotAngle = 25f;
            return car;
        }

        public GameObject PassengerWagon()
        {
            var wagon = new GameObject("Passenger Wagon");
            Transform t = wagon.transform;
            _kit.Box(t, new Vector3(4.1f, 0.55f, 1.8f), new Vector3(0f, 1.2f, 0f), _white, 0.1f);
            _kit.Box(t, new Vector3(4.12f, 0.2f, 1.83f), new Vector3(0f, 1.2f, 0f), _red, 0.02f);
            _kit.Box(t, new Vector3(3.8f, 0.06f, 1.6f), new Vector3(0f, 1.48f, 0f), _grey, 0.01f);
            _kit.Box(t, new Vector3(4.1f, 0.28f, 1.8f), new Vector3(0f, 2.84f, 0f), _white, 0.13f);
            _kit.Box(t, new Vector3(1.3f, 0.16f, 0.9f), new Vector3(0f, 3.03f, 0f), _grey, 0.05f);
            foreach (float x in new[] { -1.98f, 1.98f })
                _kit.Box(t, new Vector3(0.1f, 1.25f, 1.6f), new Vector3(x, 2.08f, 0f), _dark, 0.02f);

            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float x in new[] { -1.97f, -0.5f, 0.5f, 1.97f })
                    _kit.Box(t, new Vector3(0.12f, 1.25f, 0.12f), new Vector3(x, 2.08f, side * 0.82f), _dark, 0.02f);
                foreach (float x in new[] { -1.23f, 1.23f })
                    _kit.Primitive(t, PrimitiveType.Cube, new Vector3(1.36f, 1.25f, 0.03f), new Vector3(x, 2.08f, side * 0.84f), _glass);
                foreach (float x in new[] { -0.24f, 0.24f })
                {
                    _kit.Box(t, new Vector3(0.45f, 1.65f, 0.05f), new Vector3(x, 1.86f, side * 0.9f), _red, 0.02f);
                    _kit.Box(t, new Vector3(0.26f, 0.75f, 0.07f), new Vector3(x, 2.1f, side * 0.9f), _window, 0.02f);
                }
            }

            foreach (Vector3 seat in Seats)
            {
                _kit.Box(t, new Vector3(0.5f, 0.14f, 0.62f), seat, _seat, 0.05f);
                _kit.Box(t, new Vector3(0.13f, 0.7f, 0.62f), seat + new Vector3(-0.27f, 0.33f, 0f), _seat, 0.05f);
            }

            AddDestinationSign(wagon);
            Wheels(t, -1.3f, 1.3f);
            AddLight(t, "Wagon Light", LightType.Point, new Vector3(0f, 2.5f, 0f), 7f, 10f);
            return wagon;
        }

        private static Light AddLight(Transform parent, string name, LightType type, Vector3 position, float range, float intensity)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = position;
            light.type = type;
            light.range = range;
            light.intensity = intensity;
            light.color = new Color(1f, 0.92f, 0.78f);
            light.shadows = LightShadows.None;
            light.enabled = false; // TrainLights turns it on.
            return light;
        }

        private void AddDestinationSign(GameObject wagon)
        {
            var texts = new TMP_Text[2];
            for (int i = 0; i < 2; i++)
            {
                bool north = i == 1;
                float side = north ? 1f : -1f;
                _kit.Box(wagon.transform, new Vector3(2.9f, 0.56f, 0.07f), new Vector3(0f, 2.86f, side * 0.95f), _dark, 0.03f);
                texts[i] = _kit.Text(wagon.transform, new Vector2(2.7f, 0.54f), new Vector3(0f, 2.86f, side * 0.995f),
                    north, "", new Color(1f, 0.8f, 0.3f));
            }

            var sign = new SerializedObject(wagon.AddComponent<DestinationSign>());
            SceneBuilder.SetArray(sign.FindProperty("boards"), texts);
            sign.ApplyModifiedPropertiesWithoutUndo();
        }

        private void Wheels(Transform parent, float back, float front)
        {
            foreach (float x in new[] { back, front })
            {
                _kit.Box(parent, new Vector3(1.25f, 0.28f, 1.1f), new Vector3(x, 0.76f, 0f), _dark, 0.05f);
                foreach (float dx in new[] { -0.36f, 0.36f })
                    foreach (float z in new[] { -0.62f, 0.62f })
                    {
                        var turned = Quaternion.Euler(90f, 0f, 0f);
                        _kit.Primitive(parent, PrimitiveType.Cylinder, new Vector3(0.5f, 0.07f, 0.5f), new Vector3(x + dx, 0.59f, z), _dark).localRotation = turned;
                        _kit.Primitive(parent, PrimitiveType.Cylinder, new Vector3(0.2f, 0.09f, 0.2f), new Vector3(x + dx, 0.59f, z), _gold).localRotation = turned;
                    }
            }
        }

        private void Shape(Transform parent, string name, Material material, float depth, params float[] xy)
        {
            var outline = new Vector2[xy.Length / 2];
            for (int i = 0; i < outline.Length; i++) outline[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
            _kit.Part(parent, name, _kit.Save(name, () => MeshFactory.Extrude(outline, depth)), Vector3.zero, material);
        }
    }
}
