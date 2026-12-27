using System.Collections.Generic;
using TrenOyunu.Runtime;
using UnityEngine;
using UnityEngine.Rendering;

namespace TrenOyunu.EditorTools
{
    /// <summary>Makes the passenger prefabs and the object that shows them in the scene.</summary>
    public static class PassengerBuilder
    {
        public static void Build(ModelKit kit, TownModels models, TrainController train, IReadOnlyList<Object> stations, IReadOnlyList<Object> wagons)
        {
            var prefabs = new List<Object>();
            for (int i = 0; i < TownModels.PersonKinds; i++)
                prefabs.Add(kit.SavePrefab(Passenger(models, i), "Passenger" + (i + 1)).GetComponent<PassengerView>());

            var crowd = new GameObject("Passengers").AddComponent<PassengerCrowd>();
            SceneBuilder.Set(crowd, "controller", property => property.objectReferenceValue = train);
            SceneBuilder.Set(crowd, "stations", property => SceneBuilder.SetArray(property, stations));
            SceneBuilder.Set(crowd, "wagons", property => SceneBuilder.SetArray(property, wagons));
            SceneBuilder.Set(crowd, "prefabs", property => SceneBuilder.SetArray(property, prefabs));
            SceneBuilder.Set(crowd, "seats", property =>
            {
                property.arraySize = TrainModels.Seats.Length;
                for (int i = 0; i < TrainModels.Seats.Length; i++)
                    property.GetArrayElementAtIndex(i).vector3Value = TrainModels.Seats[i] + Vector3.up * 0.07f; // On top of the seat.
            });
        }

        private static GameObject Passenger(TownModels models, int kind)
        {
            GameObject person = models.Person(kind);
            GameObject sitting = models.SittingPerson(kind);
            Mesh sittingMesh = sitting.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(sitting);

            Transform hat = Child(person, models.VipHat(), 1.56f), mark = Child(person, models.AngryMark(), 1.85f);
            var view = person.AddComponent<PassengerView>();
            var body = person.GetComponent<MeshFilter>();
            SceneBuilder.Set(view, "body", property => property.objectReferenceValue = body);
            SceneBuilder.Set(view, "standing", property => property.objectReferenceValue = body.sharedMesh);
            SceneBuilder.Set(view, "sitting", property => property.objectReferenceValue = sittingMesh);
            SceneBuilder.Set(view, "vipHat", property => property.objectReferenceValue = hat);
            SceneBuilder.Set(view, "angryMark", property => property.objectReferenceValue = mark.gameObject);
            return person;
        }

        private static Transform Child(GameObject person, GameObject part, float height)
        {
            part.transform.SetParent(person.transform, false);
            part.transform.localPosition = Vector3.up * height;
            part.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            return part.transform;
        }
    }
}
