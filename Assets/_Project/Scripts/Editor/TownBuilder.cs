using System;
using System.Collections.Generic;
using TrenOyunu.Runtime;
using UnityEditor;
using UnityEngine;

namespace TrenOyunu.EditorTools
{
    /// <summary>
    /// Fills the places around the stations: a crowded city at Merkez, cabins at Orman, a small town at Dağ,
    /// a village at Göl, a harbour at Liman and a beach at Sahil. Most things stand north of the tracks,
    /// because the camera looks from the south.
    /// </summary>
    public sealed class TownBuilder
    {
        private readonly TownModels _models;
        private readonly ModelKit _kit;
        private readonly Landscape _land;
        private readonly Transform _map;
        private readonly System.Random _random = new System.Random(11); // The same towns every time.
        private readonly List<Vector3> _taken = new List<Vector3>();    // x, z and half size of what already stands.
        private readonly GameObject[] _people = new GameObject[TownModels.PersonKinds];

        private Transform _parent;
        private Vector3 _station;

        public TownBuilder(TownModels models, ModelKit kit, Landscape land, Transform map)
        {
            _models = models;
            _kit = kit;
            _land = land;
            _map = map;
            for (int i = 0; i < _people.Length; i++) _people[i] = kit.SavePrefab(models.Person(i), "Person" + (i + 1));
        }

        public void City(Vector3 station)
        {
            Begin("City", station);
            const float block = GroundBuilder.BlockSize;
            for (int column = -9; column <= 6; column++)
                for (int row = 0; row <= 8; row++)
                {
                    // Streets are the first 5 units of a block, so buildings stand in the middle of the rest.
                    float x = station.x + column * block + 12.5f, z = station.z + row * block + 12.5f;
                    if (!GroundBuilder.IsCity(station, x, z) || (row == 0 && Mathf.Abs(x - station.x) < 24f)) continue;
                    float centre = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, z), new Vector2(station.x - 45f, station.z + 95f)) / 120f);
                    // Low houses stand beside the station and skyscrapers behind them, so both can be seen.
                    int floors = row == 0 ? 2 + _random.Next(2) : 3 + row + (int)(centre * 20f * Between(0.5f, 1.1f));
                    int width = 9 + 3 * _random.Next(2), depth = 9 + 3 * _random.Next(2);
                    Stand(_models.Building(width, floors, depth, _random.Next(5)), x, z, width * 0.6f, 0f);
                }

            Strollers(16);
            for (int i = 0; i < 140; i++) // People on the streets.
            {
                float x = station.x + Between(-75f, 60f), z = station.z + Between(8f, 62f);
                if (IsStreet(x - station.x, z - station.z)) Person(x, z, _land.Height(x, z), Between(0f, 360f), 0f);
            }
        }

        public void Cabins(Vector3 station)
        {
            Begin("Cabins", station);
            Scatter(6, -45f, 45f, 11f, 34f, 3.6f, i => _models.House(i, true));
        }

        public void SmallTown(Vector3 station)
        {
            Begin("Small Town", station);
            Scatter(9, -60f, 50f, 12f, 45f, 5.5f, i => _models.Building(9, 2 + i % 3, 9, 1 + i * 3));
            Scatter(16, -75f, 60f, 12f, 62f, 3.6f, i => _models.House(i, i % 2 == 0));
            Strollers(4);
        }

        public void Village(Vector3 station)
        {
            Begin("Village", station);
            Scatter(11, -55f, 60f, 10f, 32f, 3.6f, i => _models.House(i, i % 4 == 3));

            Landscape.Water lake = _land.Waters[0];
            Add(_models.Pier(), lake.X - 12f, lake.Level, lake.Z - lake.HalfZ - 3f, 0f);
            foreach (float x in new[] { -15.5f, -8f, 6f })
                Add(_models.RowingBoat(), lake.X + x, lake.Level + 0.1f, lake.Z - lake.HalfZ * 0.55f + x * 0.3f, x * 9f);
        }

        public void Harbour(Vector3 station)
        {
            Begin("Harbour", station);
            Landscape.Water bay = _land.Waters[1];
            foreach (float x in new[] { -20f, 12f }) Stand(_models.Crane(), station.x + x, bay.Z - bay.HalfZ - 6f, 3f, 0f);
            Add(_models.Ship(), bay.X - 14f, bay.Level, bay.Z - bay.HalfZ * 0.35f, 0f);
            Add(_models.Ship(), bay.X + 20f, bay.Level, bay.Z + 3f, 172f);
            Scatter(5, -60f, 45f, 9f, 24f, 3.8f, i => _models.Containers(i % 4));
            Strollers(4);
        }

        public void Beach(Vector3 station)
        {
            Begin("Beach", station);
            Scatter(5, -85f, -20f, 11f, 40f, 6f, i => _models.Building(12, 3 + i % 4, 9, 4 + i * 3)); // West, so the sea is in view.
            Scatter(24, -70f, 80f, 24f, 75f, 1.8f, i => i % 3 == 0 ? _models.Palm() : _models.Umbrella(i % 4), OnSand);
            Strollers(5);
            for (int i = 0; i < 90; i++)
            {
                float x = station.x + Between(-60f, 70f), z = station.z + Between(24f, 75f);
                if (OnSand(x, z)) Person(x, z, _land.Height(x, z), Between(0f, 360f), 0f);
            }
        }

        private void Begin(string name, Vector3 station)
        {
            _station = station;
            _parent = new GameObject(name).transform;
            _parent.SetParent(_map, false);
            _taken.Add(new Vector3(station.x, station.z + 3f, 9f)); // The station itself.
        }

        /// <summary>Looks for random free places in a rectangle beside the station. Gives up after enough tries.</summary>
        private void Scatter(int count, float west, float east, float south, float north, float half,
            Func<int, GameObject> create, Func<float, float, bool> allowed = null)
        {
            int placed = 0;
            for (int attempt = 0; attempt < count * 60 && placed < count; attempt++)
            {
                float x = _station.x + Between(west, east), z = _station.z + Between(south, north);
                if ((allowed != null && !allowed(x, z)) || !CanStand(x, z, half)) continue;
                Stand(create(placed), x, z, half, Between(-14f, 14f));
                placed++;
            }

            if (placed < count) Debug.LogWarning($"{_parent.name}: room for only {placed} of {count}.");
        }

        private bool CanStand(float x, float z, float half)
        {
            if (!_land.IsFree(x, z, half, 40f)) return false;
            foreach (Vector3 other in _taken)
                if (Vector2.Distance(new Vector2(x, z), new Vector2(other.x, other.y)) < half + other.z) return false;
            return true;
        }

        private void Stand(GameObject model, float x, float z, float half, float turn)
        {
            if (!CanStand(x, z, half))
            {
                UnityEngine.Object.DestroyImmediate(model);
                return;
            }

            float ground = float.MaxValue; // The lowest corner, so nothing floats on a slope.
            foreach (float dx in new[] { -half, half })
                foreach (float dz in new[] { -half, half })
                    ground = Mathf.Min(ground, _land.Height(x + dx * 0.8f, z + dz * 0.8f));
            Add(model, x, ground, z, turn);
            _taken.Add(new Vector3(x, z, half));
        }

        private void Add(GameObject model, float x, float y, float z, float turn)
        {
            model.transform.SetParent(_parent, false);
            model.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0f, turn, 0f));
        }

        /// <summary>People who hop along the flat ground behind the station.</summary>
        private void Strollers(int count)
        {
            for (int i = 0; i < count; i++)
            {
                float z = _station.z + 6.6f + 3f * i / count;
                Person(_station.x + Between(-11f, 2f), z, _station.y - 0.35f, i % 2 == 0 ? 90f : -90f, Between(4f, 8f));
            }
        }

        private void Person(float x, float z, float y, float turn, float walk)
        {
            var person = (GameObject)PrefabUtility.InstantiatePrefab(_people[_random.Next(_people.Length)], _parent);
            person.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0f, turn, 0f));
            person.transform.localScale = Vector3.one * Between(0.92f, 1.08f);
            if (walk <= 0f) return;

            SceneBuilder.Set(person.AddComponent<Walker>(), "distance", property => property.floatValue = walk);
        }

        private bool OnSand(float x, float z)
        {
            float height = _land.Height(x, z);
            return _land.Shore(x, z, height) > 0.5f && _land.IsFree(x, z, 1f, 40f);
        }

        private bool IsStreet(float x, float z) =>
            (Mathf.Repeat(x, GroundBuilder.BlockSize) < 4.6f || Mathf.Repeat(z, GroundBuilder.BlockSize) < 4.6f)
            && _land.IsFree(_station.x + x, _station.z + z, 0.5f, 5f);

        private float Between(float low, float high) => low + (float)_random.NextDouble() * (high - low);
    }
}
