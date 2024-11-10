using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public enum Actions
{
    Jump,
    Right,
    Left,
    Dash
}

public class InputManager : MonoBehaviour
{
    //enregistre les controles d'un joueur
    //liste de tous les controles des joueurs
    private List<JoueursInputs> joueursInputs = new List<JoueursInputs>();

    public void Start()
    {
        joueursInputs.Add(new JoueursInputs());
        joueursInputs.Add(new JoueursInputs());
        joueursInputs[0].initialise();
        joueursInputs[1].initialise();
    }
    
    public void ReassignKey(int playerId, Actions action, KeyCode newKey, bool manette)
    {
        if (manette)
            joueursInputs[playerId].setInputManette(action, newKey);
        else
            joueursInputs[playerId].setInputClavier(action, newKey);
    }

    public void ReassignAxis(int playerId, StickControl axisName)
    {
        joueursInputs[playerId].setAxis(axisName);
    }
    
    public void ReassignManette(int playerId, bool manette)
    {
        joueursInputs[playerId].setManette(manette);
    }
    

    public bool isPressed(int playerId, Actions action)
    {
        if (!joueursInputs[playerId].getManette() || (action != Actions.Right && action != Actions.Left)) //clavier ou jump/dash manette aucun prob
        {
            return Input.GetKeyDown(joueursInputs[playerId].getInput(action));
        }
        if(action == Actions.Right && joueursInputs[playerId].getAxis().value.x > 0.1f)
        {
            return true;
        }
        if(action == Actions.Left && joueursInputs[playerId].getAxis().value.x < -0.1f)
        {
            return true;
        }

        return false;
    } 
}

public class JoueursInputs
{
    private bool manette = false;
    private List<KeyCode> inputsClavier = new List<KeyCode>();
    private List<KeyCode> inputsManette = new List<KeyCode>();

    private StickControl _axis;

    public void setAxis(StickControl axis)
    {
        _axis = axis;
        if (axis == Gamepad.current.leftStick)
        {
            PlayerPrefs.SetString("Joystick", "LeftStick");
        }
        else
        {
            PlayerPrefs.SetString("Joystick", "RightStick");
        }
    }
    public StickControl getAxis(){ return _axis; }
    public void setManette(bool value){ manette = value; }
    public bool getManette(){ return manette; }

    public KeyCode getInput(Actions action)
    {
        if (!manette)
        {
            return inputsClavier[(int)action];
        }
        return inputsManette[(int)action];
        
    }
    
    public void setInputClavier(Actions action, KeyCode newKey)
    {
        inputsClavier[(int)action] = newKey;
        PlayerPrefs.SetInt(action.ToString() + "Clavier", (int)inputsClavier[(int)action]);
        PlayerPrefs.Save();
    }
    public void setInputManette(Actions action, KeyCode newKey)
    {
        inputsManette[(int)action] = newKey;
        PlayerPrefs.SetInt(action.ToString() + "Manette", (int)inputsManette[(int)action]);
        PlayerPrefs.Save();
    }
    
    public void initialise()
    {
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Jump+ "Clavier", (int)KeyCode.Space));
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Left+ "Clavier", (int)KeyCode.A));
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Right+ "Clavier", (int)KeyCode.D));
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Dash+ "Clavier", (int)KeyCode.LeftShift));

        //Left et Right pour la manette sont gere a part
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Jump+ "Manette", (int)KeyCode.JoystickButton0));
        inputsManette.Add(0);
        inputsManette.Add(0);
        inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Dash+ "Manette", (int)KeyCode.JoystickButton2));
        string stick = PlayerPrefs.GetString("Joystick", "LeftStick");
        if(stick == "LeftStick")
            _axis = Gamepad.current.leftStick;
        else
            _axis = Gamepad.current.rightStick;
    }
}




