using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereCollisioner : Collisioner
{
    private GameObject _parent;
    private float _radius;
    void Start()
    {
        _parent = gameObject;
        //une sphere de base fait 1 de diametre dans Unity donc 0.5 de rayon
        _radius = 0.5f * _parent.transform.localScale.x;
        PhysicBody phys = _parent.GetComponent<PhysicBody>();
        phys.SendCollisioner(this);
    }

    public float GetRadius()
    {
        return _radius;
    }
    private void OnDestroy()
    {
        CollisionManager.Instance.remove(_parent);
    }
    
}
