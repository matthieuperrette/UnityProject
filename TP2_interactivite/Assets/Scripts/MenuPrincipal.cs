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
    public AudioManager audioManager;
    public void StartGame()
    {
        audioManager.PlaySound("MenuClick");
        buttonStart.GetComponent<MenuAnimation>().StopAnimating();
        choixPersos.SetActive(true);
        menuPrincipal.SetActive(false);
    }
    public void backToMenu()
    {
        audioManager.PlaySound("MenuClick");
        buttonMenuPrincipal.GetComponent<MenuAnimation>().StopAnimating();
        Time.timeScale = 0;
        SceneManager.LoadScene("MenuPrincipal");
    }
    public void continueGame()
    {
        audioManager.PlaySound("MenuClick");
        buttonContinue.GetComponent<MenuAnimation>().StopAnimating();
        Time.timeScale = 1;
        UiGame.SetActive(true);
        menuPrincipal.SetActive(false);
    }
    public void Settings()
    {
        audioManager.PlaySound("MenuClick");
        parametres.SetActive(true);
        menuPrincipal.SetActive(false);
        buttonSettings.GetComponent<MenuAnimation>().StopAnimating();
    }

    private void OnEnable()
    {
        //EventSystem.current.SetSelectedGameObject(null);
        //EventSystem.current.SetSelectedGameObject(startButton);
    }

    public void QuitGame()
    {
        audioManager.PlaySound("MenuClick");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //en test
#else
            Application.Quit(); //en jeu
#endif
    }
}
