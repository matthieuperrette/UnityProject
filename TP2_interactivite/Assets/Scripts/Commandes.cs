using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class Commandes : MonoBehaviour
{
    private int joueur;
    private int _actionCode;
    private GameObject _button;
    private Actions action;
    private GameObject parent;
    public GameObject parametres, pressKeyGO;
    public PressKey pressKey;
    public Text espaceClavier, rueeClavier, droiteClavier, gaucheClavier, espaceManette, rueeManette, stickManette, echapeClavier, echapeManette;
    public AudioManager audioManager;
    public void setJoueur(int joueur)
    {
        this.joueur = joueur;
    }

    public void retour()
    {
        audioManager.PlaySound("MenuClick");
        parent.SetActive(false);
        parametres.SetActive(true);
    }
    
    public void CommandesButton(int actionCode)
    {
        audioManager.PlaySound("MenuClick");
        _actionCode = actionCode;
        action = Actions.Jump; //trash
        bool manette = false;// trash
        switch (actionCode)
        {
            case 0:
                print("espace clavier");
                action = Actions.Jump;
                manette = false;
                break;
            case 1:
                print("ruee clavier");
                action = Actions.Dash;
                manette = false;
                break;
            case 2:
                print("droite clavier");
                action = Actions.Right;
                manette = false;
                break;
            case 3:
                print("gauche clavier");
                action = Actions.Left;
                manette = false;
                break;
            case 4:
                print("espace manette");
                action = Actions.Jump;
                manette = true;
                break;
            case 5:
                print("ruee manette");
                action = Actions.Dash;
                manette = true;
                break;
            case 6:
                print("stick manette");
                pressKey.setStick(joueur);
                parent.SetActive(false);
                pressKeyGO.SetActive(true);
                return;
            case 7:
                print("echape clavier");
                action = Actions.Escape;
                manette = false;
                break;
            case 8:
                print("echape manette");
                action = Actions.Escape;
                manette = true;
                break;
        }

        pressKey.setKey(joueur, action, manette);
        parent.SetActive(false);
        pressKeyGO.SetActive(true);
        
    }

    public void initialiseTexts()
    {
        espaceClavier.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Jump + "Clavier" + joueur, (int)KeyCode.Space)).ToString();
        rueeClavier.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Dash + "Clavier" + joueur, (int)KeyCode.LeftShift)).ToString();
        droiteClavier.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Right + "Clavier" + joueur, (int)KeyCode.D)).ToString();
        gaucheClavier.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Left + "Clavier" + joueur, (int)KeyCode.A)).ToString();
        espaceManette.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Jump + "Manette" + joueur, (int)KeyCode.JoystickButton0)).ToString().Substring(9);
        rueeManette.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Dash + "Manette" + joueur, (int)KeyCode.JoystickButton2)).ToString().Substring(9);
        stickManette.text = PlayerPrefs.GetString("Joystick" + joueur, "LeftStick");
        echapeManette.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Escape + "Manette" + joueur, (int)KeyCode.JoystickButton3)).ToString().Substring(9);
        echapeClavier.text = ((KeyCode)PlayerPrefs.GetInt(Actions.Escape + "Clavier" + joueur, (int)KeyCode.Escape)).ToString();
    }

    public void changeButton(KeyCode key)
    {
        audioManager.PlaySound("MenuClick");
        Text toModify = espaceClavier;//trash
        string value = key.ToString();
        switch (_actionCode)
        {
            case 0:
                toModify = espaceClavier;
                break;
            case 1:
                toModify = rueeClavier;
                break;
            case 2:
                toModify = droiteClavier;
                break;
            case 3:
                toModify = gaucheClavier;
                break;
            case 4:
                toModify = espaceManette;
                value = value.Substring(9);
                break;
            case 5:
                toModify = rueeManette;
                value = value.Substring(9);
                break;
            case 7:
                toModify = echapeClavier;
                break;
            case 8:
                toModify = echapeManette;
                value = value.Substring(9);
                break;
        }
        toModify.text = value;
    }
    
    public void changeAxis(StickControl stick)
    {
        stickManette.text = stick.name;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        parent = gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
