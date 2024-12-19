using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public enum Actions
{
    Jump,
    Left,
    Right,
    Dash,
    Escape
}

public class InputManager : MonoBehaviour
{
    //enregistre les controles d'un joueur
    //liste de tous les controles des joueurs
    private List<JoueursInputs> joueursInputs = new List<JoueursInputs>();

    public void Start()
    {
        if (StaticInfos.joueursManettes.Count == 0)
        {
            StaticInfos.joueursManettes.Add(false);
            StaticInfos.joueursManettes.Add(false);
        }
        joueursInputs.Add(new JoueursInputs());
        joueursInputs.Add(new JoueursInputs());
        joueursInputs[0].setJoueur(0);
        joueursInputs[0].setManette(StaticInfos.joueursManettes[0]);
        joueursInputs[0].initialise();
        
        joueursInputs[1].setJoueur(1);
        joueursInputs[1].setManette(StaticInfos.joueursManettes[1]);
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
        StaticInfos.joueursManettes[playerId] = manette;
        joueursInputs[playerId].setManette(manette);
    }

    public StickControl getAxis(int playerId)
    {
        return joueursInputs[playerId].getAxis();
    }
    public bool isPressed(int playerId, Actions action)
    {
        if (!joueursInputs[playerId].getManette() || (action != Actions.Right && action != Actions.Left)) //clavier ou jump/dash manette aucun prob
        {
            try
            {
                return Input.GetKey(joueursInputs[playerId].getInput(action));
            }
            catch (Exception)
            {
                print("Error : getInput("+action+")");
                return false;
            }
            
        }

        StickControl axis = joueursInputs[playerId].getAxis();
        if (axis == null)//manette non detecte -> il faut la reconnecter plus tard et set axis
            return false;
        if(action == Actions.Right && axis.value.x > 0.1f)
        {
            return true;
        }
        if(action == Actions.Left && axis.value.x < -0.1f)
        {
            return true;
        }

        return false;
    }

    public bool retryStick(int playerId)
    {
        return joueursInputs[playerId].retryStick();
    }
}

public class StaticInfos : MonoBehaviour
{
    public static List<bool> joueursManettes= new List<bool>();
    public static int IA=0;
    public static string seed ="0";
}

public class JoueursInputs
{
    private int joueur;
    private bool manette = false;
    private List<KeyCode> inputsClavier = new List<KeyCode>();
    private List<KeyCode> inputsManette = new List<KeyCode>();

    private StickControl _axis;

    public void setAxis(StickControl axis)
    {
        _axis = axis;
        if (axis == Gamepad.current.leftStick)
        {
            PlayerPrefs.SetString("Joystick" + joueur, "LeftStick");
        }
        else
        {
            PlayerPrefs.SetString("Joystick" + joueur, "RightStick");
        }
    }

    public void setJoueur(int joueur)
    {
        this.joueur = joueur;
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
        PlayerPrefs.SetInt(action + "Clavier" + joueur, (int)inputsClavier[(int)action]);
        PlayerPrefs.Save();
    }
    public void setInputManette(Actions action, KeyCode newKey)
    {
        inputsManette[(int)action] = newKey;
        PlayerPrefs.SetInt(action + "Manette" + joueur, (int)inputsManette[(int)action]);
        PlayerPrefs.Save();
    }

    public bool retryStick()
    {
        string stick = PlayerPrefs.GetString("Joystick" + joueur, "LeftStick");
        try
        {
            if (stick == "LeftStick")
                _axis = Gamepad.current.leftStick;
            else
                _axis = Gamepad.current.rightStick;  
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    public void initialise()
    {
        if (joueur == 0)
        {
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Jump+ "Clavier" + joueur, (int)KeyCode.Space));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Left+ "Clavier" + joueur, (int)KeyCode.A));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Right+ "Clavier" + joueur, (int)KeyCode.D));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Dash+ "Clavier" + joueur, (int)KeyCode.LeftShift));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Escape+ "Clavier" + joueur, (int)KeyCode.Escape));
        }
        else
        {
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Jump+ "Clavier" + joueur, (int)KeyCode.RightControl));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Left+ "Clavier" + joueur, (int)KeyCode.LeftArrow));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Right+ "Clavier" + joueur, (int)KeyCode.RightArrow));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Dash+ "Clavier" + joueur, (int)KeyCode.RightShift));
            inputsClavier.Add((KeyCode)PlayerPrefs.GetInt(Actions.Escape+ "Clavier" + joueur, (int)KeyCode.Escape));
        }
        


        //Left et Right pour la manette sont gere a part
        inputsManette.Add((KeyCode)PlayerPrefs.GetInt(Actions.Jump+ "Manette" + joueur, (int)KeyCode.JoystickButton0));
        inputsManette.Add(0); //left pas besoin pour la manette
        inputsManette.Add(0); //right
        inputsManette.Add((KeyCode)PlayerPrefs.GetInt(Actions.Dash+ "Manette" + joueur, (int)KeyCode.JoystickButton2));
        inputsManette.Add((KeyCode)PlayerPrefs.GetInt(Actions.Escape+ "Manette" + joueur, (int)KeyCode.JoystickButton3));
        string stick = PlayerPrefs.GetString("Joystick" + joueur, "LeftStick");
        try
        {
            if (stick == "LeftStick")
                _axis = Gamepad.current.leftStick;
            else
                _axis = Gamepad.current.rightStick;  
        }
        catch (Exception)
        {
            _axis = null; //manette non detecté
        }
        
    }
}




