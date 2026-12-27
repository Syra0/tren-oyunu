using System.Collections.Generic;
using TMPro;
using TrenOyunu.Runtime;
using TrenOyunu.Simulation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// Builds the whole World scene: ground, stations, tracks, towns, train, passengers, camera, sounds, screen and menu.
    /// Menu: Tren Oyunu > Sahneyi Yeniden Kur. Building again replaces changes made to the scene by hand.
    /// </summary>
    public static class SceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/World.unity";

        // X goes east, Y up and Z north. The order is the order of the Station enum.
        private static readonly Vector3[] Places =
        {
            new Vector3(-325f, 4f, 0f), new Vector3(-130f, 9f, -55f), new Vector3(-80f, 30f, 170f),
            new Vector3(100f, -4f, -10f), new Vector3(70f, 1f, -160f), new Vector3(325f, 1f, 20f)
        };

        private static readonly Landscape.Water[] Waters =
        {
            new Landscape.Water(105f, 44f, 48f, 20f, -5.6f),    // The lake at Göl.
            new Landscape.Water(72f, -112f, 50f, 24f, -0.8f),   // The harbour bay at Liman.
            new Landscape.Water(410f, 172f, 160f, 112f, -0.8f), // The sea north of Sahil.
            new Landscape.Water(390f, -260f, 180f, 130f, -0.8f), new Landscape.Water(130f, -300f, 260f, 80f, -0.8f)
        };

        private static readonly (Station West, Station East)[] Tracks =
        {
            (Station.Merkez, Station.Orman), (Station.Merkez, Station.Dag),
            (Station.Orman, Station.Gol), (Station.Orman, Station.Liman),
            (Station.Dag, Station.Gol), (Station.Dag, Station.Sahil),
            (Station.Gol, Station.Sahil), (Station.Liman, Station.Sahil)
        };

        [MenuItem("Tren Oyunu/Sahneyi Yeniden Kur")]
        private static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (EditorUtility.DisplayDialog("Sahneyi yeniden kur",
                    "World sahnesi baştan kurulacak. Bu sahnede ve hazır modellerde elle yaptığın değişiklikler silinir.",
                    "Yeniden kur", "Vazgeç"))
                Build();
        }

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new ModelKit();
            var scenery = new SceneryModels(kit);
            var trainModels = new TrainModels(kit);
            var markers = new List<GameObject>();

            Light sun = AddLight();
            Transform map = new GameObject("Map").transform;
            Dictionary<Station, StationView> stations = AddStations(kit, scenery, map);
            RailNetwork network = AddTracks(kit, map, stations);
            Landscape land = AddGround(kit, map, network);
            var townModels = new TownModels(kit);
            AddTowns(kit, townModels, map, land);
            AddMountainsAndTrees(kit, scenery, map, land);
            TrainController train = AddTrain(kit, trainModels, network, out List<Transform> wagons);
            PassengerBuilder.Build(kit, townModels, train, new List<StationView>(stations.Values), wagons);
            AddMapMarkers(kit, train.transform, markers);
            Camera camera = AddCamera(train, markers);
            AddDayNight(sun, train, camera);
            SoundBuilder.Build(train);
            Canvas hud = HudBuilder.Build(train);
            MenuBuilder.Build(train, camera.GetComponent<CameraRig>(), hud);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static readonly Color Sky = new Color(0.78f, 0.87f, 0.92f);

        private static Light AddLight()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, 35f, 0f);

            RenderSettings.skybox = null;
            RenderSettings.fog = true; // Hides the edge of the world and makes far things look far.
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Sky;
            RenderSettings.fogStartDistance = 90f;
            RenderSettings.fogEndDistance = 380f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.72f, 0.76f, 0.8f);
            RenderSettings.ambientEquatorColor = new Color(0.56f, 0.6f, 0.58f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.4f, 0.32f);
            return sun;
        }

        private static Dictionary<Station, StationView> AddStations(ModelKit kit, SceneryModels scenery, Transform map)
        {
            GameObject prefab = kit.SavePrefab(scenery.Station(), "Station");
            var stations = new Dictionary<Station, StationView>();
            for (int i = 0; i < Places.Length; i++)
            {
                int index = i;
                string name = StationNames.Of((Station)i);
                var station = (GameObject)PrefabUtility.InstantiatePrefab(prefab, map);
                station.name = "Station " + name;
                station.transform.position = Places[i];
                kit.Text(station.transform, new Vector2(3.9f, 1f), new Vector3(3.5f, 4.3f, 2.52f), false, name, Color.white);
                kit.Text(station.transform, new Vector2(3.9f, 1f), new Vector3(3.5f, 4.3f, 2.88f), true, name, Color.white); // For the turned camera.

                var view = station.AddComponent<StationView>();
                Set(view, "station", property => property.enumValueIndex = index);
                stations.Add((Station)i, view);
            }

            return stations;
        }

        private static RailNetwork AddTracks(ModelKit kit, Transform map, Dictionary<Station, StationView> stations)
        {
            Material[] materials =
            {
                kit.Colour("Gravel", "#B3A48E"), kit.Colour("Sleeper", "#7A5A43"), kit.Colour("Rail", "#6D7480")
            };

            var views = new List<TrackView>();
            foreach (var (west, east) in Tracks)
            {
                var part = new GameObject($"Track {StationNames.Of(west)} - {StationNames.Of(east)}");
                part.transform.SetParent(map, false);
                var view = part.AddComponent<TrackView>();
                Set(view, "west", property => property.objectReferenceValue = stations[west]);
                Set(view, "east", property => property.objectReferenceValue = stations[east]);

                // Only the bend is drawn here. The straight parts belong to the stations and are shared.
                RailTrack track = view.Track;
                kit.Part(part.transform, "Rails", kit.Save(part.name,
                    () => MeshFactory.Rails(track, TrackView.StationStraight, track.Length - TrackView.StationStraight)),
                    Vector3.up * (0.004f * views.Count), materials);
                views.Add(view);
            }

            var line = new RailTrack(Vector3.left * TrackView.StationStraight, Vector3.right * TrackView.StationStraight, 1f);
            Mesh straight = kit.Save("Track Station", () => MeshFactory.Rails(line, 0f, line.Length));
            foreach (StationView station in stations.Values)
                kit.Part(station.transform, "Rails", straight, Vector3.up * 0.04f, materials);

            var network = map.gameObject.AddComponent<RailNetwork>();
            Set(network, "tracks", property => SetArray(property, views));
            return network;
        }

        private static Landscape AddGround(ModelKit kit, Transform map, RailNetwork network)
        {
            var tracks = new List<RailTrack>();
            foreach (TrackView view in network.GetComponentsInChildren<TrackView>()) tracks.Add(view.Track);
            var land = new Landscape(tracks, Places, Places[(int)Station.Merkez], Waters);

            var ground = new GroundBuilder(land, Places[(int)Station.Merkez], Places[(int)Station.Orman]);
            Material material = kit.Colour("Ground", "#FFFFFF");
            kit.SetPicture(material, kit.SavePicture("Ground", ground.Picture()));
            Transform land3D = kit.Part(map, "Ground", kit.Save("Ground", ground.Mesh), Vector3.zero, material);
            land3D.gameObject.AddComponent<MeshCollider>().sharedMesh = kit.Save("Ground", ground.Mesh); // Keeps the camera above the hills.

            Material blue = kit.Colour("Water", "#7FB9D0");
            Mesh round = kit.Save("Round", () => MeshFactory.Disc(48));
            foreach (Landscape.Water water in Waters)
                kit.Part(map, "Water", round, new Vector3(water.X, water.Level, water.Z), blue).localScale =
                    new Vector3(water.HalfX * 1.35f, 1f, water.HalfZ * 1.35f);
            return land;
        }

        private static void AddTowns(ModelKit kit, TownModels models, Transform map, Landscape land)
        {
            var towns = new TownBuilder(models, kit, land, map);
            towns.City(Places[(int)Station.Merkez]);
            towns.Cabins(Places[(int)Station.Orman]);
            towns.SmallTown(Places[(int)Station.Dag]);
            towns.Village(Places[(int)Station.Gol]);
            towns.Harbour(Places[(int)Station.Liman]);
            towns.Beach(Places[(int)Station.Sahil]);
        }

        private static void AddMountainsAndTrees(ModelKit kit, SceneryModels scenery, Transform map, Landscape land)
        {
            GameObject mountain = kit.SavePrefab(scenery.Mountain(), "Mountain");
            foreach (var place in new[] // X, Z and size.
                     {
                         new Vector3(-330f, 330f, 4.6f), new Vector3(-245f, 300f, 5.2f), new Vector3(-160f, 335f, 7f),
                         new Vector3(-75f, 320f, 5.4f), new Vector3(15f, 340f, 6.2f), new Vector3(110f, 345f, 4.6f)
                     })
                Place(mountain, map, new Vector3(place.x, land.Height(place.x, place.y) - 4f, place.y), place.z);

            GameObject tree = kit.SavePrefab(scenery.Tree(), "Tree");
            Transform trees = new GameObject("Trees").transform;
            trees.SetParent(map, false);
            Vector3 forest = Places[(int)Station.Orman], city = Places[(int)Station.Merkez];
            var random = new System.Random(6); // The same seed gives the same forest every time.
            for (int i = 0; i < 2600; i++)
            {
                bool inForest = i < 1100; // The first trees make the forest around Orman.
                float x = inForest ? forest.x + Between(random, -110f, 100f) : Between(random, Landscape.West, Landscape.East);
                float z = inForest ? forest.z + Between(random, -70f, 75f) : Between(random, Landscape.South, Landscape.North);
                float size = Between(random, 1f, 2f);
                if (land.IsFree(x, z, size, 9f) && !GroundBuilder.IsCity(city, x, z) && IsAwayFromTowns(x, z))
                    Place(tree, trees, new Vector3(x, land.Height(x, z), z), size);
            }
        }

        /// <summary>Keeps trees out of the towns and out of the view between the camera and the platforms.</summary>
        private static bool IsAwayFromTowns(float x, float z)
        {
            foreach (Vector3 place in Places)
            {
                bool forest = place == Places[(int)Station.Orman];
                float dx = Mathf.Abs(x - place.x - 6f), dz = z - place.z;
                if (dx < 24f && dz > -32f && dz < 9f) return false;
                if (!forest && dx < 62f && dz > 0f && dz < 42f) return false;
            }

            return true;
        }

        private static TrainController AddTrain(ModelKit kit, TrainModels models, RailNetwork network, out List<Transform> wagons)
        {
            GameObject cab = kit.SavePrefab(models.FrontCar(), "FrontCar");
            GameObject wagon = kit.SavePrefab(models.PassengerWagon(), "PassengerWagon");

            var train = new GameObject("Train");
            train.transform.position = Places[(int)Station.Merkez];
            var controller = train.AddComponent<TrainController>();
            var vehicles = new List<Transform> { AddVehicle(cab, train.transform, "Front Cab", false) };
            for (int i = 1; i <= TrainUpgrades.MostWagons; i++) // TrainView hides those that are not bought yet.
            {
                Transform vehicle = AddVehicle(wagon, train.transform, "Wagon " + i, false);
                Set(vehicle.GetComponentInChildren<DestinationSign>(), "controller", property => property.objectReferenceValue = controller);
                vehicles.Add(vehicle);
            }

            wagons = vehicles.GetRange(1, TrainUpgrades.MostWagons);
            List<Transform> bodies = wagons; // An out parameter cannot be used in the lambda below.
            vehicles.Add(AddVehicle(cab, train.transform, "Rear Cab", true)); // Leads on the way back.
            for (int i = 0; i < vehicles.Count; i++)
                vehicles[i].localPosition = Vector3.right * ((vehicles.Count - 1) * 0.5f - i) * 4.5f;

            var view = train.AddComponent<TrainView>();
            Set(view, "controller", property => property.objectReferenceValue = controller);
            Set(view, "network", property => property.objectReferenceValue = network);
            Set(view, "frontCab", property => property.objectReferenceValue = vehicles[0]);
            Set(view, "wagons", property => SetArray(property, bodies));
            Set(view, "rearCab", property => property.objectReferenceValue = vehicles[vehicles.Count - 1]);
            AddTrainLights(controller, models, vehicles);
            return controller;
        }

        /// <summary>TrainView turns the outer object. The model inside it can point backwards.</summary>
        private static Transform AddVehicle(GameObject prefab, Transform train, string name, bool backwards)
        {
            Transform vehicle = new GameObject(name).transform;
            vehicle.SetParent(train, false);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, vehicle);
            if (backwards) model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            return vehicle;
        }

        /// <summary>Big names and a train pointer that only the map view shows.</summary>
        private static void AddMapMarkers(ModelKit kit, Transform train, List<GameObject> markers)
        {
            Transform names = new GameObject("Map Names").transform;
            for (int i = 0; i < Places.Length; i++)
            {
                Transform text = kit.Text(names, new Vector2(150f, 34f), Places[i] + (i == (int)Station.Merkez ? new Vector3(20f, 110f, 175f) : new Vector3(0f, 62f, 20f)), false,
                    StationNames.Of((Station)i), Color.white).transform;
                text.localRotation = Quaternion.Euler(50f, 0f, 0f); // Faces the map camera.
                text.GetComponent<TMP_Text>().fontSizeMax = 400f;
            }

            Transform pointer = kit.Part(train, "Map Pointer", kit.Save("Pointer", () => MeshFactory.Capsule(9f, 0f, 20, 8)),
                Vector3.up * 24f, kit.CanGlow(kit.Colour("Map Pointer", "#D8362F"), new Color(0.55f, 0.06f, 0.04f))); // Visible at night too.
            pointer.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            markers.Add(names.gameObject);
            markers.Add(pointer.gameObject);
        }

        private static Camera AddCamera(TrainController train, List<GameObject> markers)
        {
            Transform target = train.transform;
            var camera = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            camera.gameObject.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Sky;
            camera.fieldOfView = 42f;
            camera.farClipPlane = 1800f;
            var rig = camera.gameObject.AddComponent<CameraRig>();
            Set(rig, "target", property => property.objectReferenceValue = target);
            Set(rig, "controller", property => property.objectReferenceValue = train);
            Set(rig, "mapMarkers", property => SetArray(property, markers));
            camera.transform.position = target.position + new Vector3(15f, 12.5f, -25f);
            camera.transform.LookAt(target.position + Vector3.up * 5.5f);
            foreach (GameObject marker in markers) marker.SetActive(false);
            return camera;
        }

        private static void AddDayNight(Light sun, TrainController train, Camera camera)
        {
            var dayNight = sun.gameObject.AddComponent<DayNight>();
            Set(dayNight, "controller", property => property.objectReferenceValue = train);
            Set(dayNight, "sun", property => property.objectReferenceValue = sun);
            Set(dayNight, "view", property => property.objectReferenceValue = camera);
        }

        /// <summary>The vehicles go from the front cab to the rear cab, with the wagons between them.</summary>
        private static void AddTrainLights(TrainController train, TrainModels models, List<Transform> vehicles)
        {
            var wagonLights = new List<Light>();
            for (int i = 1; i < vehicles.Count - 1; i++) wagonLights.Add(vehicles[i].GetComponentInChildren<Light>());
            var glowing = new List<Renderer>();
            foreach (Renderer part in train.GetComponentsInChildren<Renderer>())
                if (models.Glows(part)) glowing.Add(part);

            var lights = train.gameObject.AddComponent<TrainLights>();
            Set(lights, "controller", property => property.objectReferenceValue = train);
            Set(lights, "frontHeadlight", property => property.objectReferenceValue = vehicles[0].GetComponentInChildren<Light>());
            Set(lights, "rearHeadlight", property => property.objectReferenceValue = vehicles[vehicles.Count - 1].GetComponentInChildren<Light>());
            Set(lights, "wagonLights", property => SetArray(property, wagonLights));
            Set(lights, "glowing", property => SetArray(property, glowing));
        }

        private static void Place(GameObject prefab, Transform parent, Vector3 position, float size)
        {
            var copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            copy.transform.position = position;
            copy.transform.localScale = Vector3.one * size;
        }

        private static float Between(System.Random random, float low, float high) =>
            low + (float)random.NextDouble() * (high - low);

        internal static void Set(Object target, string field, System.Action<SerializedProperty> change)
        {
            var data = new SerializedObject(target);
            change(data.FindProperty(field));
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void SetArray(SerializedProperty property, IReadOnlyList<Object> items)
        {
            property.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
