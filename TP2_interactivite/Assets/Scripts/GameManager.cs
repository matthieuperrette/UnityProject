using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    
    public InputManager inputManager;
    
    // Start is called before the first frame update
    void Start()
    {
    }   

    // Update is called once per frame
    void Update()
    {
        //inputManager.ReassignManette(0, true); // change le joueur manette / clavier
        
        //utilisation de l'input manager pour le joueur 0
        if(inputManager.isPressed(0, Actions.Jump))
            print("Jump");
        
        if(inputManager.isPressed(0, Actions.Dash))
            print("Dash");
        
        if(inputManager.isPressed(0, Actions.Left))
            print("Left");
        
        if(inputManager.isPressed(0, Actions.Right))
            print("Right");
        
    }
}
