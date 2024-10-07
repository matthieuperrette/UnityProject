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
            float penetrationAlongNormal = Vector3.Dot(profondeur, normal);
            //print("add to position : "+ (normal * penetrationAlongNormal).ToString());
            //print(_parent.name + " : Normal : "+ normal.ToString());
            //print(_parent.name + " : Velocity : "+ _velocity.ToString());
            _parent.transform.position += normal * penetrationAlongNormal;
            _position += normal * penetrationAlongNormal;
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

    void CalculateMovement()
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
}

    
    
