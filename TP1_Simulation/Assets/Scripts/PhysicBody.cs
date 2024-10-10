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
    private Vector3 _torque; 
    public Vector3 angularVelocity = Vector3.zero;
    private Quaternion _rotation;
    public float rotationalInertia = 1.0f;
    public float damping = 1.0f;
    public string collisionType;
    public float mass = 1.0f;
    public bool isImpactedByGravity = true;
    public bool isKinematic = false;
    public float conservation = 0;
    public float frictionCoefficient = 0.1f;
    // Start is called before the first frame update
    void Start()
    {
        _gravity = isImpactedByGravity ? Physics.gravity : Vector3.zero;
        _parent = gameObject;
        _position = _parent.transform.position;
        _velocity = initialVelocity;

    }
    public UnityEvent<GameObject> onCollision;


    public void Collision(GameObject obstacle, Vector3 normal, Vector3 profondeur)
    {   
        if (onCollision != null)
        {
            onCollision.Invoke(obstacle);
          
        }

        if (!isKinematic)
        {
            _velocity = conservation * (_velocity - (2*Vector3.Dot(normal, _velocity))*normal);
            float penetrationNormal = Vector3.Dot(profondeur, normal);
            //print("add to position : "+ (normal * penetrationAlongNormal).ToString());
            //print(_parent.name + " : Normal : "+ normal.ToString());
            //print(_parent.name + " : Velocity : "+ _velocity.ToString());
           // _torque = Vector3.Cross(normal, _velocity);//rotation (moment de force)
            _parent.transform.position += normal * penetrationNormal;
            _position += normal * penetrationNormal;
            //applyFriction();
        }
    }
    public void SendCollisioner(Collisioner collisioner)
    {
        CollisionManager.Instance.AddObject(_parent, this, collisioner); //infos necessaire pour le collisionManager
    }

    public string GetCollisionType()
    {
        return collisionType;
    }

    //force à faire : frottements, rotation ou inertie?
    public void AddForce(Vector3 force)
    {
        _forces += force;
    }

     void ApplyFriction()
    {
        if (_velocity.magnitude > 0.1f){ 
            Vector3 friction = _velocity.normalized * (-frictionCoefficient * mass * Physics.gravity.magnitude);
            _forces += friction;
            
     
           print("AJOUT DE LA FRICTION" + friction + "LES FORCES:" + _forces);
        }
        
    }

    void ApplyTorque()
    {
        angularVelocity += _torque / rotationalInertia;
        _torque = Vector3.zero; 
    }

    void ApplyInertia()
    {
        _velocity *= damping;
        print("Velocité après inertie linéaire" + _velocity.magnitude);
    }
    void CalculateMovement()
    {
        //Somme des forces ici dans le cas d'ajout de forces
        ApplyFriction();//ajoute aux forces la friction au moment de la collision
        _acceleration = _forces / mass + _gravity;
        _position = _position + _velocity * Time.deltaTime +
                    (_acceleration * (Time.deltaTime * Time.deltaTime)) / 2;
        _velocity = _velocity + _acceleration * Time.deltaTime;
        
     //   Quaternion deltaRotation = Quaternion.Euler(angularVelocity * Time.deltaTime);
       // transform.rotation = deltaRotation * transform.rotation;
        
        _forces = Vector3.zero;
    }
    
// Update is called once per frame
    void FixedUpdate()
    {
        if (!isKinematic)
        {
            CalculateMovement();
            ApplyInertia();
            transform.position = _position;
        }
    }
}

    
    
