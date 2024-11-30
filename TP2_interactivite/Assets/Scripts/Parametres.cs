using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Parametres : MonoBehaviour
{
    public AudioMixer mixer;
    private Resolution[] resolutions;
    public Dropdown resolutionDropdown;
    private GameObject parent;
    public GameObject menuPrincipal, startButton, commandesGO;
    private Commandes commandeCompo;
    public AudioManager audioManager;
    public void Start()
    {
        int resoIndex = 0;
        parent = gameObject;
        
        //resolutions fait a partir du tutoriel : https://www.youtube.com/watch?v=ABWt1ipTAMg&list=PLUWxWDlz8PYKnrd27LTqOxL2lr3KhEVRT&index=20
        resolutions = Screen.resolutions.Select(resolution => new Resolution { width = resolution.width, height = resolution.height }).Distinct().ToArray();
        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                resoIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = resoIndex;
        resolutionDropdown.RefreshShownValue();
        commandeCompo = commandesGO.GetComponent<Commandes>();
    }
    public void setVolumeMain(float volume)
    {
        mixer.SetFloat("volume principal", volume);
    }
    public void setVolumeMusic(float volume)
    {
        mixer.SetFloat("volume musique", volume);
    }
    public void setVolumeEffects(float volume)
    {
        mixer.SetFloat("volume effet", volume);
    }
    public void setVolumeFoleys(float volume)
    {
        mixer.SetFloat("volume foley", volume);
    }
    public void retour()
    {
        audioManager.PlaySound("MenuClick");
        menuPrincipal.SetActive(true);
        parent.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void fullscreenButton(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
    
    public void Commande(int joueur)
    {
        audioManager.PlaySound("MenuClick");
        commandeCompo.setJoueur(joueur);
        commandeCompo.initialiseTexts();
        commandesGO.SetActive(true);
        parent.SetActive(false);
    }

    public void setResolution(int resolutionIndex)
    {
        audioManager.PlaySound("MenuClick");
         Resolution resolution = resolutions[resolutionIndex];
         Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
}
