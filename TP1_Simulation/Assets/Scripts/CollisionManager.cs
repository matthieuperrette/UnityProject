using System;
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
    //fin du code pris
    
    private List<(GameObject, PhysicBody, Collisioner)> _needToProcess = new List<(GameObject, PhysicBody, Collisioner)>();
    private List<(int,int)> _dejaCalcule = new List<(int,int)>();
    // Start is called before the first frame update
    void Start()
    {
        Awake();
    }

    public void Remove(GameObject toRemove)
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
    
    
    Vector3 CalculateContactPoint(Vector3 minX, Vector3 maxX, Vector3 minY, Vector3 maxY, Vector3 normal)
    {
        //fonction redige a partir de ChatGPT, modèle de langage développé par OpenAI
        //entree : calcul le point de contact entre deux AABB en fonction de ce code : "code de la collision entre deux AABB voir ligne 150 a 193"
        Vector3 pointDeContact = Vector3.zero;

        // Pour chaque axe (X, Y, Z), on choisit soit le min soit le max selon la normale
        if (normal.x != 0)
        {
            pointDeContact.x = normal.x > 0 ? maxX.x : minX.x;
            pointDeContact.y = Mathf.Clamp(pointDeContact.y, Mathf.Max(minX.y, minY.y), Mathf.Min(maxX.y, maxY.y));
            pointDeContact.z = Mathf.Clamp(pointDeContact.z, Mathf.Max(minX.z, minY.z), Mathf.Min(maxX.z, maxY.z));
        }
        else if (normal.y != 0)
        {
            pointDeContact.y = normal.y > 0 ? maxX.y : minX.y;
            pointDeContact.x = Mathf.Clamp(pointDeContact.x, Mathf.Max(minX.x, minY.x), Mathf.Min(maxX.x, maxY.x));
            pointDeContact.z = Mathf.Clamp(pointDeContact.z, Mathf.Max(minX.z, minY.z), Mathf.Min(maxX.z, maxY.z));
        }
        else if (normal.z != 0)
        {
            pointDeContact.z = normal.z > 0 ? maxX.z : minX.z;
            pointDeContact.x = Mathf.Clamp(pointDeContact.x, Mathf.Max(minX.x, minY.x), Mathf.Min(maxX.x, maxY.x));
            pointDeContact.y = Mathf.Clamp(pointDeContact.y, Mathf.Max(minX.y, minY.y), Mathf.Min(maxX.y, maxY.y));
        }

        return pointDeContact;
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
        
        //idee de clamp avec ce site https://gdbooks.gitbooks.io/3dcollisions/content/Chapter1/closest_point_aabb.html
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
        int objXId;
        int objYId;
        
        for (int i = 0; i < _needToProcess.Count; i++)
        //foreach (var processX in _needToProcess)
        {
            //on enregistre les infos de X
            objX = _needToProcess[i].Item1;
            objXBody = _needToProcess[i].Item2;
            objXcollisioner = _needToProcess[i].Item3;
            objXId = objX.GetInstanceID();
            
            if (objXBody.isKinematic) //on ne calcul que pour les objets en mouvements
            {
                continue;
            }
            for (int j = 0; j < _needToProcess.Count; j++)
            {
                //infos de Y
                objY = _needToProcess[j].Item1;
                objYBody = _needToProcess[j].Item2;
                objYcollisioner = _needToProcess[j].Item3;
                objYId = objY.GetInstanceID();
                
                if (objXId == objYId) //même objet
                {
                    continue;
                }
                
                //s'assurer qu'on ne la pas deja calcule
                if (_dejaCalcule.Contains((objYId, objXId)) || _dejaCalcule.Contains((objXId, objYId)))
                {
                    continue;
                }
                
                //collision entre deux AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "AABB")
                {
                    //recup via la classe abstraite
                    AABBCollisioner AABBX = (AABBCollisioner)objXcollisioner;
                    AABBCollisioner AABBY = (AABBCollisioner)objYcollisioner;
                    
                    // Min et max des deux AABB
                    Vector3 minX = AABBX.GetMin();
                    Vector3 maxX = AABBX.GetMax();
                    Vector3 minY = AABBY.GetMin();
                    Vector3 maxY = AABBY.GetMax();
                    
                    if (AABBTest(maxX,minX,maxY,minY)) //Collision ?
                    {
                        
                        float xChevauchement = Mathf.Min(maxX.x - minY.x, maxY.x - minX.x);
                        float yChevauchement = Mathf.Min(maxX.y - minY.y, maxY.y - minX.y);
                        float zChevauchement = Mathf.Min(maxX.z - minY.z, maxY.z - minX.z);
                    
                        //la profondeur à laquelle les deux AABB se rencontrent
                        profondeur=new Vector3(xChevauchement, yChevauchement, zChevauchement);
                        
                        if (xChevauchement < yChevauchement && xChevauchement < zChevauchement)
                        {
                            normal = new Vector3(maxX.x > minY.x ? 1 : -1, 0, 0);  // Normale sur l'axe X
                        }
                        else if (yChevauchement < zChevauchement)
                        {
                            normal = new Vector3(0, maxX.y > minY.y ? 1 : -1, 0);  // Normale sur l'axe Y
                        }
                        else
                        {
                            normal = new Vector3(0, 0, maxX.z > minY.z ? 1 : -1);  // Normale sur l'axe Z
                        }
                        _dejaCalcule.Add((objXId, objYId));
                        Vector3 pointContact = CalculateContactPoint(minX, maxX, minY, maxY, normal);
                        if (!objYBody.isKinematic) //X est forcement non kinematic
                        {
                            profondeur = profondeur / 2; //les deux objets doivent se repousser
                            objYBody.Collision(objX, -normal, profondeur, pointContact);
                            
                        }

                        objXBody.Collision(objY, normal, profondeur, pointContact);
                        continue;
                    }
                }
                
                //Entre une sphere et un AABB
                if (objXBody.GetCollisionType() == "AABB" && objYBody.GetCollisionType() == "sphere" ||
                    objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "AABB")
                {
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
                        tempObjX = objY;
                        tempObjXBody = objYBody;
                        tempObjXcollisioner = objYcollisioner;
                        tempObjY = objX;
                        tempObjYBody = objXBody;
                        tempObjYcollisioner = objXcollisioner;
                    }
                    
                    //recup via la classe abstraite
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
                        // !inverse : X est forcement non kinematic
                        // inverse : Y est forcement non kinematic
                        normal = centre - pointPlusProche;
                        normal = normal.normalized;
                        if (!inverse)
                        {
                            if (!tempObjYBody.isKinematic) 
                            {
                                profondeur = profondeur / 2; //les deux objets doivent se repousser
                                tempObjYBody.Collision(tempObjX, -normal, profondeur, pointPlusProche);
                            }
                            tempObjXBody.Collision(tempObjY, normal, profondeur, pointPlusProche);
                        }
                        else
                        {
                            if (!tempObjXBody.isKinematic) 
                            {
                                profondeur = profondeur / 2; //les deux objets doivent se repousser
                                tempObjXBody.Collision(tempObjY, -normal, profondeur, pointPlusProche);
                            
                            }
                            tempObjYBody.Collision(tempObjX, normal, profondeur, pointPlusProche);
                        }
                    }
                    _dejaCalcule.Add((objXId, objYId));
                    continue;
                }
                
                if (objXBody.GetCollisionType() == "sphere" && objYBody.GetCollisionType() == "sphere")
                {
                    SphereCollisioner sphereColY = (SphereCollisioner)objYcollisioner;
                    SphereCollisioner sphereColX = (SphereCollisioner)objXcollisioner;
                    
                    //Pas fait cas non applicable dans notre jeu aucune sphere existe en même temps
                    
                    float dist_centre =  (objXcollisioner.transform.position - objYcollisioner.transform.position).magnitude; 
                   
                    float diff_rayon =  sphereColX.GetRadius() + sphereColY.GetRadius();
                    print("Distance des centre"+dist_centre + "difference de rayon"+ diff_rayon +"\n");
                    float prof = 0.0f;
                    if ((dist_centre * dist_centre) <= (diff_rayon * diff_rayon))
                    {
                        prof  = sphereColY.GetRadius() - sphereColX.GetRadius();
                        profondeur = new Vector3(prof,prof,prof);
                        
                        normal = objXcollisioner.transform.position - objYcollisioner.transform.position;
                        normal = normal.normalized;
                        
                        Vector3 pointContactSphereY = objXcollisioner.transform.position - normal * sphereColY.GetRadius();
                        Vector3 pointContactSphereX = objYcollisioner.transform.position + normal * sphereColX.GetRadius();

                        
                        if (!objXBody.isKinematic) 
                        {   profondeur = profondeur / 2;
                             //les deux objets doivent se repousser
                            objXBody.Collision(objY, -normal, profondeur, pointContactSphereX);
                        }
                        objYBody.Collision(objX, normal, profondeur, pointContactSphereY);
                        _dejaCalcule.Add((objXId, objYId));
                    }
                }
                
            }
        }
        _dejaCalcule.Clear();
    }
}
