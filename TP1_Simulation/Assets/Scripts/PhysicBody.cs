//using System.Collections;
//using System.Collections.Generic;
using UnityEngine;

public class PhysicBody : MonoBehaviour
{
    private GameObject _parent;

    private Vector3 _position;
    private Vector3 _velocity;
    public Vector3 initialVelocity = Vector3.zero;
    private Vector3 _acceleration;
    private Vector3 _forces = Vector3.zero;
    private Vector3 _gravity;
    public float mass = 1.0f;
    public bool isImpactedByGravity = true;

    // Start is called before the first frame update
    void Start()
    {
        _gravity = isImpactedByGravity ? Physics.gravity : Vector3.zero;
        _parent = gameObject;
        _position = _parent.transform.position;
        _velocity = initialVelocity;
    }

    //force à faire : frottements, force normal lors de collision, rotation ou inertie?
    public void addForce(Vector3 force)
    {
        _forces += force;
    }

// Update is called once per frame
    void FixedUpdate()
    {
        _acceleration = _forces/mass + _gravity;
        _position = _position + _velocity * Time.deltaTime + (_acceleration * (Time.deltaTime*Time.deltaTime))/2;
        _velocity = _velocity + _acceleration * Time.deltaTime;
        transform.position = _position;
    }
}
