using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class choixJoueurs : MonoBehaviour
{
    public GameObject menu;
    
    public InputManager inputManager;
    private GameObject parent;
    public Dropdown j1;
    public Dropdown j2;
    public GameObject detection, manette;
    public Chargement chargement;
    public AudioManager audioManager;
    // Start is called before the first frame update
    void Start()
    {
        parent = gameObject;
    }

    public void retour()
    {
        audioManager.PlaySound("MenuClick");
        menu.SetActive(true);
        parent.SetActive(false);
    }

    public void IA(int value)
    {
        StaticInfos.IA = value;
       
    }
    
    public void seed(string seed)
    {
        print("changed +" + seed);
        StaticInfos.seed = seed;
    }
    
    public void validate()
    {
        audioManager.PlaySound("MenuClick");
        manette.SetActive(false);
        detection.SetActive(false);
        if (j1.value == 1 && j2.value == 1)
        {
            manette.SetActive(true);
            return;
        }

        if (j1.value == 1)
        {
            inputManager.ReassignManette(0, true);
            if (inputManager.getAxis(0) == null && !inputManager.retryStick(0))
            {
                detection.SetActive(true);
                return;
            }
        }
        if (j2.value == 1)
        {
            print("test");
            inputManager.ReassignManette(1, true);
            print("test 2");
            if (inputManager.getAxis(1) == null && !inputManager.retryStick(1))
            {
                print("test 4");
                detection.SetActive(true);
                print("test 5");
                return;
            }
        }
        if (j1.value == 0)
        {
            inputManager.ReassignManette(0, false);
        }
        if (j2.value == 0)
        {
            inputManager.ReassignManette(1, false);
        }
        //audioManager.StopSound("MenuMusic");
        parent.SetActive(false);
        chargement.loadLevel();
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
