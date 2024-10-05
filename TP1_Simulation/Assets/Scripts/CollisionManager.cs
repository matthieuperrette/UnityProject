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

    public void remove(GameObject toRemove)
    {
        for (int i = 0; i < _needToProcess.Count; i++)
        {
            if (_needToProcess[i].Item1.GetInstanceID() == toRemove.GetInstanceID())
            {
                _needToProcess.RemoveAt(i);
                return;
            } 
        }
    }

    public void AddObject(GameObject obj, PhysicBody body, Collisioner collisioner)
    {
        _needToProcess.Add((obj, body, collisioner));
    }

    bool AABBTest(Vector3 max1, Vector3 min1, Vector3 max2, Vector3 min2)
    {
        return(max1.x > min2.x && min1.x < max2.x &&
               max1.y > min2.y && min1.y < max2.y &&
               max1.z > min2.z && min1.z < max2.z);
    }
    
    Vector3 PointLePlusProcheAABB(AABBCollisioner aabb, Vector3 point)
    {
        Vector3 min = aabb.GetMin();
        Vector3 max = aabb.GetMax();
        
        float x = Mathf.Clamp(point.x, min.x, max.x);
        float y = Mathf.Clamp(point.y, min.y, max.y);
        float z = Mathf.Clamp(point.z, min.z, max.z);

        // Retourne le point le plus proche
        return new Vector3(x, y, z);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        GameObject objX;
        PhysicBody objXBody;
        Collisioner objXcollisioner;
        GameObject objY;
        PhysicBody objYBody;
        Collisioner objYcollisioner;
        bool inverse;
        Vector3 profondeur;
        Vector3 normal;
        for (int i = 0; i < _needToProcess.Count; i++)
        //foreach (var processX in _needToProcess)
        {
            /*objX = processX.Item1;
            objXBody = processX.Item2;
            objXcollisioner = processX.Item3;*/
            objX = _needToProcess[i].Item1;
            objXBody = _needToProcess[i].Item2;
            objXcollisioner = _needToProcess[i].Item3;
            int objXId = objX.GetInstanceID();
            if (objXBody.isKinematic) //on ne calcul que pour les objets en mouvements
            {
                continue;
            }
            for (int j = 0; j < _needToProcess.Count; j++)
            //foreach (var processY in _needToProcess)
            {
                /*
                objY = processY.Item1;
                objYBody = processY.Item2;
                objYcollisioner = processY.Item3;*/
                objY = _needToProcess[j].Item1;
                objYBody = _needToProcess[j].Item2;
                objYcollisioner = _needToProcess[j].Item3;
               /* if (objX.name == "Ball(Clone)" && objY.name =="Sol (1)")
                    print("objX : " + objX.name + "objY : " + objY.name);*/
                
                int objYId = objY.GetInstanceID();
                if (objXId == objYId)
                {
                    continue;
                }
/*
                //check if (X,Y) is in list or (Y,X) so that we do not calculate two times the collision
                if (_dejaCalcule.Contains((objYId, objXId)) || _dejaCalcule.Contains((objXId, objYId)))
                {
                    continue;
                }*/
                //entre deux AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "AABB")
                {
                    AABBCollisioner AABBX = (AABBCollisioner)objXcollisioner;
                    AABBCollisioner AABBY = (AABBCollisioner)objYcollisioner;
                    
                    // Min et max des deux AABB
                    Vector3 minX = AABBX.GetMin();
                    Vector3 maxX = AABBX.GetMax();
                    Vector3 minY = AABBY.GetMin();
                    Vector3 maxY = AABBY.GetMax();
                    
                    //la profondeur à laquelle les deux AABB se rencontrent
                    float xOverlap = Mathf.Min(maxX.x - minY.x, maxY.x - minX.x);
                    float yOverlap = Mathf.Min(maxX.y - minY.y, maxY.y - minX.y);
                    float zOverlap = Mathf.Min(maxX.z - minY.z, maxY.z - minX.z);
                    
                    profondeur=new Vector3(xOverlap, yOverlap, zOverlap);
                    
                    if (AABBTest(maxX,minX,maxY,minY))
                    {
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
                        
                        if (!objYBody.isKinematic) //X est forcement non kinematic
                        {
                            profondeur = profondeur / 2; //les deux objets doivent se repousser
                            objYBody.Collision(objX, -normal, profondeur);
                            
                        }

                        objXBody.Collision(objY, normal, profondeur);
                        continue;
                    }
                }
                
                //print("objX : " + objX.name + "objY : " + objY.name);
                //Entre une sphere et un AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "sphere" ||
                    objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "AABB")
                {
                    //print("HOOOO");
                    //on inverse pour que X corresponde a notre AABB
                    
                    GameObject tempObjX = objX;
                    PhysicBody tempObjXBody = objXBody;
                    Collisioner tempObjXcollisioner = objXcollisioner;
                    GameObject tempObjY = objY;
                    PhysicBody tempObjYBody = objYBody;
                    Collisioner tempObjYcollisioner = objYcollisioner;
                    inverse = false;
                    if (objXBody.GetCollisionType() == "sphere")
                    {
                        inverse = true;
                        GameObject tempObj = objX;
                        PhysicBody tempPhys = objXBody;
                        Collisioner tempCol = objXcollisioner;
                        tempObjX = objY;
                        tempObjXBody = objYBody;
                        tempObjXcollisioner = objYcollisioner;
                        tempObjY = tempObj;
                        tempObjYBody = tempPhys;
                        tempObjYcollisioner = tempCol;
                    }

                    AABBCollisioner AABBcol = (AABBCollisioner)tempObjXcollisioner;
                    SphereCollisioner sphereCol = (SphereCollisioner)tempObjYcollisioner;
                    float rayon = sphereCol.GetRadius();
                    Vector3 centre = tempObjY.transform.position;
                    Vector3 pointPlusProche = PointLePlusProcheAABB(AABBcol, centre);
                    float distance = (pointPlusProche - centre).magnitude;
        
                    // Si la distance au carré est inférieure ou égale au rayon au carré, il y a collision
                    if (distance*distance <= rayon * rayon)
                    {
                       // print("collision");
                        float prof = rayon - distance;
                        profondeur = new Vector3(prof,prof,prof);
                        // inverse : Y est forcement non kinematic
                        // !inverse : X est forcement non kinematic
                        normal = centre - pointPlusProche;
                        normal = normal.normalized;
                        //print("normal = centre - pointPlusProche =>"+ normal+" = "+centre +" - "+pointPlusProche);
                        if (!inverse)
                        {
                           // print("Here");
                            if (!tempObjYBody.isKinematic) 
                            {
                                profondeur = profondeur / 2; //les deux objets doivent se repousser
                                tempObjYBody.Collision(tempObjX, -normal, profondeur);
                            
                            }
                            tempObjXBody.Collision(tempObjY, normal, profondeur);
                        }
                        else
                        {
                           // print("There");
                            if (!tempObjXBody.isKinematic) 
                            {
                                profondeur = profondeur / 2; //les deux objets doivent se repousser
                                tempObjXBody.Collision(tempObjY, -normal, profondeur);
                            
                            }
                            tempObjYBody.Collision(tempObjX, normal, profondeur);
                        }
                    }
                    continue;
                }

                if (objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "sphere")
                {
                    //Pas encore fait
                    continue;
                }
                
            }
        }
        //_dejaCalcule.Clear();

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
