using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Players : MonoBehaviour
{
    
    private PhysicBody _physicBody;

    private void Start()
    {
        //_physicBody = gameObject.GetComponent<PhysicBody>();
        //_physicBody.onCollision.AddListener(Collision);
    }

    private void Collision(GameObject obstacle)
    {
        //!Collision
    }

    private void OnDestroy()
    {
        //_physicBody.onCollision.RemoveListener(Collision);
    }
}
