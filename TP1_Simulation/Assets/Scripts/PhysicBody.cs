//using System.Collections;
//using System.Collections.Generic;

using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class PhysicBody : MonoBehaviour
{
    private GameObject _parent;
    private GameObject _collisionManager;
    private Vector3 _position;
    private Vector3 _velocity;
    public Vector3 initialVelocity = Vector3.zero;
    private Vector3 _acceleration;
    private Vector3 _forces = Vector3.zero;
    public Vector3 forceAppliquees = Vector3.zero; //force en dehors des forces physiques
    private Vector3 _gravity;
    private Vector3 _torque;
    public Vector3 torqueAppliquees = Vector3.zero;
    private Vector3 _angularVelocity = Vector3.zero;
    public Vector3 initialAngularVelocity = Vector3.zero;
    private Vector3 _angularAcceleration;
    private Vector3 _rotation;
    public float rotationalInertia = 1.0f;
    //public float damping = 1.0f;
    private string _collisionType;
    public float mass = 1.0f;
    public bool isImpactedByGravity = true;
    public bool isKinematic;
    public float conservationRebond;
    public float frictionStatiqueCoefficient = 0.5f;
    public float frictionDynamiqueCoefficient = 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        _gravity = isImpactedByGravity ? Physics.gravity * mass : Vector3.zero;
        _parent = gameObject;
        _position = _parent.transform.position;
        _velocity = initialVelocity;
        _angularVelocity = initialAngularVelocity;
        
        //on retiens quel type de collisioner est present
        if (_parent.GetComponent<AABBCollisioner>() != null)
        {
            _collisionType = "AABB";
        }
        if (_parent.GetComponent<SphereCollisioner>() != null)
        {
            _collisionType = "sphere";
        }
    }
    public UnityEvent<GameObject> onCollision;


    public void Collision(GameObject obstacle, Vector3 normal, Vector3 profondeur, Vector3 pointDeContact)
    {   
        if (onCollision != null)
        {
            onCollision.Invoke(obstacle);
          
        }

        if (!isKinematic)
        {
            //rebond
            Vector3 velocityAvant = _velocity;
            _velocity = conservationRebond * (_velocity - (2*Vector3.Dot(normal, _velocity))*normal); 
            
            Vector3 r = pointDeContact - transform.position; // vecteur R depuis le centre de masse vers le point de contacte
            Vector3 forceResultante = (velocityAvant - _velocity) * mass; // force resultante de la collision
            Vector3 torque = Vector3.Cross(r, forceResultante);
            
            _torque += torque;//ajout de la torque pour impacter la velocité angulaire
            
            //on sort l'objet de l'obstacle
            float penetrationNormal = Vector3.Dot(profondeur, normal);
            _parent.transform.position += normal * penetrationNormal;
            _position += normal * penetrationNormal; 
            
           // _torque = Vector3.Cross(normal, _velocity);//rotation (moment de force)
           
            //force normal en contact avec l'objet (contact avec un objet)
            Vector3 forceNormal = Vector3.Dot(_gravity, normal) * normal;
            _forces += forceNormal;
            
            //applique la friction adéquate (statique ou dynamique)
            Frottement(forceNormal, normal);
        }
    }
    public void SendCollisioner(Collisioner collisioner)
    {
        CollisionManager.Instance.AddObject(_parent, this, collisioner); //infos necessaire pour le collisionManager
    }

    public string GetCollisionType()
    {
        return _collisionType;
    }

    //force à faire : frottements, rotation ou inertie?
    public void AjoutForce(Vector3 force)
    {
        forceAppliquees += force;
    }
    
    public void AjoutTorque(Vector3 torque)
    {
        torqueAppliquees += torque;
    }

     void Frottement(Vector3 forceNormal, Vector3 normalSurface)
    {
        
        Vector3 normalCompo = Vector3.Dot(_forces, normalSurface) * normalSurface;
        // tangentielle aux forces
        Vector3 tangentielleCompo = _forces - normalCompo;
        if (_velocity.magnitude < 0.1f)
        {
                
            
            if (tangentielleCompo.magnitude > frictionStatiqueCoefficient * forceNormal.magnitude)
            { 
                // statique mais trop de force donc dynamique
                FrottementDynamique(forceNormal, normalSurface);
            }
            else
            {
                //frottement statique sans déplacement
                _forces += -tangentielleCompo;
            }
        }
        else
        { 
            //dynamique
            FrottementDynamique(forceNormal, normalSurface);
        }
    }

    void FrottementDynamique(Vector3 forceNormal, Vector3 normalSurface)
    {
        Vector3 tangentielleVeocite = _velocity - Vector3.Dot(_velocity, normalSurface) * normalSurface;

        float dynamicFrictionForceMagnitude = frictionDynamiqueCoefficient * forceNormal.magnitude;

        // La direction de la friction dynamique est opposée à la direction de la vitesse tangentielle
        Vector3 dynamicFrictionForce = -tangentielleVeocite.normalized * dynamicFrictionForceMagnitude;

        _forces += dynamicFrictionForce;
    }

    void calculRotation()
    {
        _angularAcceleration = _torque/rotationalInertia;
        _rotation = _rotation + _angularVelocity * Time.deltaTime +
                    (_acceleration * (Time.deltaTime * Time.deltaTime)) / 2;
        _angularVelocity += _angularAcceleration * Time.deltaTime; // Maj de la vitesse angulaire
    }
    
    void CalculMouvement()
    {
        _forces += _gravity; //force normal et frottement ajoute dans le cas de collision
        _acceleration = _forces / mass;
        _position = _position + _velocity * Time.deltaTime +
                    (_acceleration * (Time.deltaTime * Time.deltaTime)) / 2;
        _velocity = _velocity + _acceleration * Time.deltaTime;
   
       //réinitialisation des forces (on laisse juste celles ajoutees en dehors de la physique)
        _forces = forceAppliquees;
        _torque = torqueAppliquees;
    }
    
// Update is called once per frame
    void FixedUpdate()
    {
        if (!isKinematic)
        {
            CalculMouvement();
            calculRotation();
            transform.position = _position;
            transform.rotation = Quaternion.Euler(_rotation);
            //print(_parent.name + "Rotation changed" +  _rotation);
        }
    }
}

    
    
