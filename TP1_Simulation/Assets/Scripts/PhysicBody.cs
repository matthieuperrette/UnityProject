//using System.Collections;
//using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhysicBody : MonoBehaviour
{
    private GameObject _parent;
    private GameObject _collisionManager;
    private Vector3 _position;
    private Vector3 _velocity;
    public Vector3 initialVelocity = Vector3.zero;
    private Vector3 _acceleration;
    private Vector3 _forces = Vector3.zero;
    private Vector3 _gravity;
    public string collisionType;
    public float mass = 1.0f;
    public bool isImpactedByGravity = true;
    public bool isKinematic = false;
    public float conservation = 0;

    // Start is called before the first frame update
    void Start()
    {
        _gravity = isImpactedByGravity ? Physics.gravity : Vector3.zero;
        _parent = gameObject;
        _position = _parent.transform.position;
        _velocity = initialVelocity;

    }
    public UnityEvent<GameObject,Vector3> onCollision;


    public void Collision(GameObject obstacle, Vector3 normal)
    {
        if (onCollision != null)
        {
            print("event triggered");
            onCollision.Invoke(obstacle, normal);
        }

        if (!isKinematic)
        {
            _velocity = conservation * (_velocity - (2*Vector3.Dot(normal, _velocity))*normal);
        }
    }
    public void SendCollisioner(Collisioner collisioner)
    {
        CollisionManager.Instance.AddObject(_parent, this, collisioner);
    }

    public string GetCollisionType()
    {
        return collisionType;
    }

    //force à faire : frottements, force normal lors de collision, rotation ou inertie?
    public void AddForce(Vector3 force)
    {
        _forces += force;
    }

    public Vector3 GetFuturPosition()
    {
        return _position;
    }

    void CalculateMovement(Vector3? velocity = null)
    {
        
        _acceleration = _forces / mass + _gravity;
        _position = _position + _velocity * Time.deltaTime +
                    (_acceleration * (Time.deltaTime * Time.deltaTime)) / 2;
        _velocity = _velocity + _acceleration * Time.deltaTime;
    }
    
// Update is called once per frame
    void FixedUpdate()
    {
        if (!isKinematic)
        {
            CalculateMovement();
            transform.position = _position;
        }
    }
    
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
                        CONTINUER au Y suivant
                        
        -> pour tous les couples dans C réagir : 
        
*/
}

    
    
