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
    public GameObject parametres;
    public GameObject menuPrincipal;
    public GameObject choixPersos;
    public GameObject UiGame;
    public GameObject buttonStart, buttonMenuPrincipal, buttonContinue, buttonSettings;
    
    public void StartGame()
    {
        buttonStart.GetComponent<MenuAnimation>().stopAnimating();
        choixPersos.SetActive(true);
        menuPrincipal.SetActive(false);
    }
    public void backToMenu()
    {
        buttonMenuPrincipal.GetComponent<MenuAnimation>().stopAnimating();
        Time.timeScale = 0;
        SceneManager.LoadScene("MenuPrincipal");
    }
    public void continueGame()
    {
        buttonContinue.GetComponent<MenuAnimation>().stopAnimating();
        Time.timeScale = 1;
        UiGame.SetActive(true);
        menuPrincipal.SetActive(false);
    }
    public void Settings()
    {
         parametres.SetActive(true);
         menuPrincipal.SetActive(false);
         buttonSettings.GetComponent<MenuAnimation>().stopAnimating();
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
