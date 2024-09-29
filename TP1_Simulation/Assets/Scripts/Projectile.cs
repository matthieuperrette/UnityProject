using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    
    private GameLoop _gameManager;

    public void setManager(GameLoop gameManager)
    {
        _gameManager = gameManager;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (gameObject.transform.position.y < -10)//a remplacé par collision soit sol soit panier
        {
            Destroy(gameObject);
            _gameManager.goal();  //a modifié pour vérifier ou est la collision
            _gameManager.nextPlayer();
        }
    }
}
