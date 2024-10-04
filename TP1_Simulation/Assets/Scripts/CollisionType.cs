using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionType
{
    private string _collisionType;
    
    private CollisionType(string type)
    {
        _collisionType = type;
    }

    public string GetCollisionType(string type)
    {
        return _collisionType;
    }
}
