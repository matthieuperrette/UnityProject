using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject UiGame;
    public InputManager inputManager;
    public GameObject winerJ1, winerJ2, endPanel;
    public float time = 0;
    public Text timerJ1,timerJ2;
    private bool j1finish, j2finish;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;
        timerJ1.text = "00:00";
        timerJ2.text = "00:00";
        winerJ1.SetActive(false);
        winerJ1.SetActive(false);
        winerJ1.SetActive(false);
    }

    private void finish(int joueur)
    {
        if (joueur == 0)
        {
            winerJ1.SetActive(true);
            j1finish = true;
        }
        if (joueur == 1)
        {
            winerJ2.SetActive(true);
            j2finish = true;
        }
        endPanel.SetActive(true);
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        time += Time.deltaTime;
        if(!j1finish)
            timerJ1.text = time.ToString("00:00");
        if(!j2finish)
            timerJ2.text = time.ToString("00:00");
        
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

        if (inputManager.isPressed(0, Actions.Escape))
        {
            print("Echape 1");
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            //UiGame.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
        }
            
        
        if(inputManager.isPressed(1, Actions.Jump))
            print("Jump 2");
        
        if(inputManager.isPressed(1, Actions.Dash))
            print("Dash 2");
        
        if(inputManager.isPressed(1, Actions.Left))
            print("Left 2");
        
        if(inputManager.isPressed(1, Actions.Right))
            print("Right 2");

        if (inputManager.isPressed(1, Actions.Escape))
        {
            print("Echape 2");
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            //UiGame.SetActive(false);
            EventSystem.current.SetSelectedGameObject(null);
        }
            
        
    }
}
