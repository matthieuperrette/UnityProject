using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    private bool _isMenuPrincipal = true;
    public string niveauALance;
    public string choixPersos;
    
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
