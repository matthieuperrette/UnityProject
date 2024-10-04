using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Players : MonoBehaviour
{
    
    public PhysicBody physicBody;

    private void Start()
    {
        // Ajouter une méthode à l'événement (cela peut aussi être fait dans l'éditeur)
        physicBody.onCollision.AddListener(Collision);
    }

    private void Collision(GameObject obstacle, Vector3 normal)
    {
        print("Choc !!");
    }
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        
    }
}
