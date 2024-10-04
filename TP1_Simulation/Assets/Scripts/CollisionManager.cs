using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class CollisionManager : MonoBehaviour
{
    //code pris de https://gamedevbeginner.com/singletons-in-unity-the-right-way/ pour la partie singleton
    public static CollisionManager Instance { get; private set; }
    private void Awake() 
    { 
        // If there is an instance, and it's not me, delete myself.
    
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
    
    private List<(GameObject, PhysicBody, Collisioner)> _needToProcess = new List<(GameObject, PhysicBody, Collisioner)>();
    private List<(int,int)> _dejaCalcule = new List<(int,int)>();
    private List<(GameObject,GameObject)> _collisionObjects = new List<(GameObject,GameObject)>();
    // Start is called before the first frame update
    void Start()
    {
        Awake();
    }

    public void AddObject(GameObject obj, PhysicBody body, Collisioner collisioner)
    {
        _needToProcess.Add((obj, body, collisioner));
    }

    bool AABBTest(Vector3 max1, Vector3 min1, Vector3 max2, Vector3 min2)
    {
        return(max1.x > min2.x &&
               min1.x < max2.x &&
               max1.y > min2.y &&
               min1.y < max2.y &&
               max1.z > min2.z &&
               min1.z < max2.z);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        foreach (var processX in _needToProcess)
        {
            GameObject objX = processX.Item1;
            PhysicBody objXBody = processX.Item2;
            Collisioner objXcollisioner = processX.Item3;
            int objXId = objX.GetInstanceID();
            if (objXBody.isKinematic) //on ne calcul que pour les objets en mouvements
            {
                continue;
            }
            int objectXiD = objX.GetInstanceID();
            foreach (var processY in _needToProcess)
            {
                GameObject objY = processY.Item1;
                PhysicBody objYBody = processY.Item2;
                Collisioner objYcollisioner = processY.Item3;
                int objYId = objY.GetInstanceID();
                if (objXId == objYId)
                {
                    continue;
                }

                //check if (X,Y) is in list or (Y,X) so that we do not calculate two times the collision
                if (_dejaCalcule.Contains((objYId, objXId)) || _dejaCalcule.Contains((objXId, objYId)))
                {
                    continue;
                }
                //entre deux AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "AABB")
                {
                    print("AABB");
                    AABBCollisioner AABBX = (AABBCollisioner)objXcollisioner;
                    AABBCollisioner AABBY = (AABBCollisioner)objYcollisioner;
                    
                    // Min et max des deux AABB
                    Vector3 minX = AABBX.GetMin();
                    Vector3 maxX = AABBX.GetMax();
                    Vector3 minY = AABBY.GetMin();
                    Vector3 maxY = AABBY.GetMax();
                    print("X : " + objX.name + " Y : " + objY.name);
                    print("minX : " + minX.ToString() + ", maxX : " + maxX.ToString() + ", minY : " + minY.ToString() + ", maxY : " + maxY.ToString());

                    // Vérifie la condition de chevauchement sur les trois axes (X, Y, Z)
                    bool overlapX = maxX.x >= minY.x && minX.x <= maxY.x;
                    bool overlapY = maxX.y >= minY.y && minX.y <= maxY.y;
                    bool overlapZ = maxX.z >= minY.z && minX.z <= maxY.z;
                    
                    float xOverlap = Mathf.Min(maxX.x - minY.x, maxY.x - minX.x);
                    float yOverlap = Mathf.Min(maxX.y - minY.y, maxY.y - minX.y);
                    float zOverlap = Mathf.Min(maxX.z - minY.z, maxY.z - minX.z);
                    
                    print("overlapX" + overlapX + ", overlapY" + overlapY + ", overlapZ" + overlapZ);
                    if (AABBTest(AABBX.GetMax(),AABBX.GetMin(),AABBY.GetMax(),AABBY.GetMin()))
                    {
                        Vector3 normal;
                        print("Collision entre deux AABB");
                        // Identifier l'axe avec la plus petite pénétration (où la collision est "la plus proche")
                        if (xOverlap < yOverlap && xOverlap < zOverlap)
                        {
                            normal = new Vector3(maxX.x > minY.x ? 1 : -1, 0, 0);  // Normale sur l'axe X
                        }
                        else if (yOverlap < zOverlap)
                        {
                            normal = new Vector3(0, maxX.y > minY.y ? 1 : -1, 0);  // Normale sur l'axe Y
                        }
                        else
                        {
                            normal = new Vector3(0, 0, maxX.z > minY.z ? 1 : -1);  // Normale sur l'axe Z
                        }
                        _dejaCalcule.Add((objXId, objYId));
                        objXBody.Collision(objY, normal);
                        objYBody.Collision(objX, -normal);
                        continue;
                    }
                }
                
                //Entre une sphere et un AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "sphere" ||
                    objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "AABB")
                {
                    //NEED TO BE IMPLEMENTED
                    //on inverse pour que X corresponde a notre AABB
                    if (objXBody.GetCollisionType() == "sphere")
                    {
                        GameObject tempObj = objX;
                        PhysicBody tempPhys = objXBody;
                        Collisioner tempCol = objXcollisioner;
                        objX = objY;
                        objXBody = objYBody;
                        objXcollisioner = objYcollisioner;
                        objY = tempObj;
                        objYBody = tempPhys;
                        objYcollisioner = tempCol;
                    }

                    AABBCollisioner AABBcol = (AABBCollisioner)objXcollisioner;
                    continue;
                }

                if (objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "sphere")
                {
                    //NOT YET IMPLEMENTED
                    continue;
                }
                
            }
        }
        _dejaCalcule.Clear();

        /*

        Soit C l’ensemble des collisions.
            Pour chaque objet X:
        Pour chaque autre objet Y:
        SI C contient (X, Y):
        CONTINUER au Y suivant
        Pour chaque polygone P de X:
        Pour chaque sommet S de P:
        SI P est dans Y:
        AJOUTER (X, Y) à C
        CONTINUER au Y suivant
        Pour chaque arrête A de de P:
        Pour chaque polygone Q de Y:
        Déterminer le plan F du polygone Q:
        SI A croise F au point W:
        SI W est dans Q:
        AJOUTER (X, Y) à C
        CONTINUER au Y suivant*/
    }
}
