using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class PressKey : MonoBehaviour
{
    private int _joueur;
    private bool _manette;
    private Actions _action;
    public InputManager inputManager;
    public Commandes commandes;
    private GameObject parent;
    public GameObject _commandesGO;
    private bool settingStick = false;
    public Text text;

    public void setKey(int joueur, Actions action, bool manette)
    {
        _joueur = joueur;
        _action = action;
        _manette = manette;
        settingStick = false;
        text.text = "Appuyez sur une touche";
        //parent.SetActive(true);
    }
    
    public void setStick(int joueur)
    {
        _joueur = joueur;
        settingStick = true;
        text.text = "Utilisez le stick souhaité";
        //parent.SetActive(true);
    }

    private void Start()
    {
        parent = gameObject;
        commandes = _commandesGO.GetComponent<Commandes>();
    }
    private void retour()
    {
        parent.SetActive(false);
        _commandesGO.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
    }

    // Update is called once per frame
    void Update()
    {
        if (settingStick)
        {
            StickControl leftStick = Gamepad.current.leftStick;
            StickControl rightStick = Gamepad.current.rightStick;
            if (leftStick.value.x > 0.1f || leftStick.value.y < -0.1f)
            {
                print("reasigning axis left");
                inputManager.ReassignAxis(_joueur, leftStick);
                retour();
                commandes.changeAxis(leftStick);
            }
            if (rightStick.value.x > 0.1f || rightStick.value.y < -0.1f)
            {
                print("reasigning axis right");
                inputManager.ReassignAxis(_joueur, rightStick);
                retour();
                commandes.changeAxis(rightStick);
            }
        }
        else
        {
            foreach(KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKey(kcode))
                {
                    Debug.Log("KeyCode: " + kcode + " Joueur: " + _joueur + " Action: " + _action + " Manette: " + _manette);
                    inputManager.ReassignKey(_joueur, _action, kcode, _manette);
                    commandes.changeButton(kcode);
                    retour();
                    commandes.changeButton(kcode);
                }
            }
        }
    }
}
