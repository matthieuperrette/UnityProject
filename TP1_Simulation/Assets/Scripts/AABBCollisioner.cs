using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Collisioner : MonoBehaviour
{
    
}

public class AABBCollisioner : Collisioner
{
    private Vector3 _max;
    private Vector3 _min;
    private bool _isKinematic;
    private GameObject _parent;
    private bool _maxCalculated = false;
    private bool _minCalculated = false;
    // Start is called before the first frame update
    void Start()
    {
        _parent = gameObject;
        PhysicBody phys = _parent.GetComponent<PhysicBody>();
        _isKinematic = phys.isKinematic;
        phys.SendCollisioner(this);
    }

    public Vector3 GetMax()
    {
        if(_parent == null)
            _parent = gameObject;
        //AABB max doit etre calculer seulement s'il ne l'a pas eja ete ou si il bouge
        if (!_isKinematic || !_maxCalculated)
        {
            _max = _parent.transform.position + _parent.transform.localScale / 2;
            _maxCalculated = true;
        }
        return _max;
    }
    
    public Vector3 GetMin()
    {
        if(_parent == null)
            _parent = gameObject;
        //AABB min doit etre calculer seulement s'il ne l'a pas eja ete ou s'il bouge
        if (!_isKinematic || !_minCalculated)
        {
            _min = _parent.transform.position - _parent.transform.localScale / 2;
            _minCalculated = true;
        }
        return _min;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
