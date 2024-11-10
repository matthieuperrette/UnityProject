using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    //tutoriel https://www.youtube.com/watch?v=4LkiX_XioXg&list=PLUWxWDlz8PYKnrd27LTqOxL2lr3KhEVRT&index=19
    //très interessant pour apprendre a utilisé l'UI et faire le début du menu
    private bool _isMenuPrincipal = true;
    public string niveauALance;
    public string choixPersos;
    public GameObject parametres;
    public GameObject menuPrincipal;
    public GameObject startButton;
    
    public void StartGame()
    {
        if (_isMenuPrincipal)
        {
            _isMenuPrincipal = false;
            SceneManager.LoadScene(choixPersos);
        }
        else
        {
            SceneManager.LoadScene(niveauALance);
        }
    }
    public void Settings()
    {
         parametres.SetActive(true);
         menuPrincipal.SetActive(false);
    }

    private void OnEnable()
    {
        //EventSystem.current.SetSelectedGameObject(null);
        //EventSystem.current.SetSelectedGameObject(startButton);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //en test
#else
            Application.Quit(); //en jeu
#endif
    }
}
