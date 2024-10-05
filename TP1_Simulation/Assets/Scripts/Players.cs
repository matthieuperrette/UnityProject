using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Players : MonoBehaviour
{
    
    private PhysicBody _physicBody;

    private void Start()
    {
        _physicBody = gameObject.GetComponent<PhysicBody>();
        // Ajouter une méthode à l'événement (cela peut aussi être fait dans l'éditeur)
        _physicBody.onCollision.AddListener(Collision);
    }

    private void Collision(GameObject obstacle)
    {
        //!Collision
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        _physicBody.onCollision.RemoveListener(Collision);
    }
}
