using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class PlateformGenerator : MonoBehaviour
{
    public Vector2 tailleArene = new Vector2(25, 25);
    public int nbPlateforme = 110;
    private int seed;
    public float maxDistance = 40f;

    
    [Serializable]
    public class PlatformType
    {
        public GameObject prefab;
        public float minDistance = 2f;
    }
    public List<PlatformType> platformTypes;
    public int maxAttempts = 100;
    
    //Methode creer par chatgpt pour transformer un string en int servant à faire une seed
    int StringToSeed(string input)
    {
        unchecked // Permet d'éviter les erreurs de débordement
        {
            int hash = 23;
            foreach (char c in input)
            {
                hash = hash * 31 + c; // Multiplie par une constante et ajoute la valeur du caractère
            }
            return hash;
        }
    }
    
    void SetRandomSeed()
    {
        int seed = string.IsNullOrEmpty(StaticInfos.seed) ? Random.Range(int.MinValue, int.MaxValue) : StringToSeed(StaticInfos.seed);
        Random.InitState(seed);
    }

    List<Vector2> GeneratePoints(Vector2 taille, int nbPlateforme, List<PlatformType> types, float maxDistance, int maxAttempts)
    {
        List<Vector2> points = new List<Vector2>();
        List<Vector2> spawnPoints = new List<Vector2>();

        spawnPoints.Add(taille / 2);
        //print("spawnPoints : " + spawnPoints[0]);

        while (points.Count < nbPlateforme && spawnPoints.Count > 0)
        {
            int spawnIndex = Random.Range(0, spawnPoints.Count);
            Vector2 spawnCenter = spawnPoints[spawnIndex];
            bool pointAdded = false;

            for (int i = 0; i < maxAttempts; i++)
            {
                PlatformType selectedType = types[Random.Range(0, types.Count)];
                float angle = Random.Range(0, Mathf.PI * 2);
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float rayon = Random.Range(selectedType.minDistance, maxDistance); // Utilisation de la distance max
                Vector2 candidat = spawnCenter + direction * rayon;

                if (candidat.x >= 0 && candidat.x < taille.x && candidat.y >= 0 && candidat.y < taille.y)
                {
                    bool valid = true;

                    // Vérifier les distances par rapport aux autres points
                    foreach (Vector2 point in points)
                    {
                        float distance = Vector2.Distance(candidat, point);
                        if (distance < selectedType.minDistance || distance > maxDistance)
                        {
                            valid = false;
                            break;
                        }
                    }

                    if (valid)
                    {
                        points.Add(candidat);
                        spawnPoints.Add(candidat);
                        pointAdded = true;
                        break;
                    }
                }
            }

            if (!pointAdded)
            {
                spawnPoints.RemoveAt(spawnIndex);
            }
        }
        //print("nb points :" + points.Count);
        return points;
    }
    
    void Start()
    {
        print("Generation plateforme");
        SetRandomSeed();
        List<Vector2> points = GeneratePoints(tailleArene, nbPlateforme, platformTypes, maxDistance, maxAttempts);
        foreach (Vector2 point in points)
        {
            // Sélectionner un type de plateforme aléatoire
            PlatformType selectedType = platformTypes[Random.Range(0, platformTypes.Count)];
    
            // Créer la plateforme
            Vector3 position = new Vector3(point.x, point.y, 0);
            Quaternion rotation = selectedType.prefab.transform.rotation;
            Instantiate(selectedType.prefab, position, rotation);
        }
    }

}
