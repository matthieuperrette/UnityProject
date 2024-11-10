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
    void FixedUpdate()
    {
        //inputManager.ReassignManette(0, true); // change le joueur manette / clavier
        
        //utilisation de l'input manager pour le joueur 0
        if(inputManager.isPressed(0, Actions.Jump))
            print("Jump 1");
        
        if(inputManager.isPressed(0, Actions.Dash))
            print("Dash 1");
        
        if(inputManager.isPressed(0, Actions.Left))
            print("Left 1");
        
        if(inputManager.isPressed(0, Actions.Right))
            print("Right 1");
        
        if(inputManager.isPressed(0, Actions.Escape))
            print("Echape 1");
        
        if(inputManager.isPressed(1, Actions.Jump))
            print("Jump 2");
        
        if(inputManager.isPressed(1, Actions.Dash))
            print("Dash 2");
        
        if(inputManager.isPressed(1, Actions.Left))
            print("Left 2");
        
        if(inputManager.isPressed(1, Actions.Right))
            print("Right 2");
        
        if(inputManager.isPressed(1, Actions.Escape))
            print("Echape 2");
        
    }
}
