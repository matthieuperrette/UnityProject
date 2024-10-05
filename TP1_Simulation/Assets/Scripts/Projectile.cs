using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    
    private GameLoop _gameManager;
    private PhysicBody _physicBody;
    private int _antiSoftlock;
    
    public void setManager(GameLoop gameManager)
    {
        _gameManager = gameManager;
    }
    private void Start()
    {
        _physicBody = gameObject.GetComponent<PhysicBody>();
        // Ajouter une méthode à l'événement (cela peut aussi être fait dans l'éditeur)
        _physicBody.onCollision.AddListener(Collision);
    }

    private void Collision(GameObject obstacle)
    {
        print("Collision avec " + obstacle.name);
        if (obstacle.name == "Panier")
        {
            print("GOAAAAAL !!!");
            _gameManager.goal();
            _gameManager.nextPlayer();
            Destroy(gameObject);
        }
        if (obstacle.name == "Sol")
        {
            _gameManager.nextPlayer();
            Destroy(gameObject);
        }
        
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _antiSoftlock++; //si la boule se block on la détruit au bout d'un certain temps
        if (gameObject.transform.position.y < -1 || _antiSoftlock == 600)
        {
            Destroy(gameObject);
            _gameManager.nextPlayer();
        }
    }
    
    private void OnDestroy()
    {
        _physicBody.onCollision.RemoveListener(Collision);
    }
}
