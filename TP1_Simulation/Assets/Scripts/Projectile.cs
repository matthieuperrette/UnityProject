using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    
    private PhysicBody _physicBody;
    private int _antiSoftlock;
    
    private void Start()
    {
        _physicBody = gameObject.GetComponent<PhysicBody>();
        _physicBody.onCollision.AddListener(Collision);
    }

    private void Collision(GameObject obstacle)
    {
        print("Collision avec " + obstacle.name);
        if (obstacle.name == "Panier")
        {
            print("GOAAAAAL !!!");
            GameLoop.Instance.Goal();
            GameLoop.Instance.JoueurSuivant();
            Destroy(gameObject);
        }
        if (obstacle.name == "Sol")
        {
            GameLoop.Instance.JoueurSuivant();
            Destroy(gameObject);
        }
        //autres : application de la physique via physicBody
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _antiSoftlock++; //si la boule se block on la détruit au bout d'un certain temps
        if (gameObject.transform.position.y < -1 || _antiSoftlock == 600)
        {
            Destroy(gameObject);
            GameLoop.Instance.JoueurSuivant();
        }
    }
    
    private void OnDestroy()
    {
        _physicBody.onCollision.RemoveListener(Collision);
    }
}
