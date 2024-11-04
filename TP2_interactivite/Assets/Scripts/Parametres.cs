using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Parametres : MonoBehaviour
{
    public AudioMixer mixer;
    private Resolution[] resolutions;
    public Dropdown resolutionDropdown;
    private GameObject parent;
    public GameObject menuPrincipal, resoDrop, startButton;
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
        
    }
    public void setVolume(float volume)
    {
        mixer.SetFloat("volume", volume);
    }
    public void retour()
    {
        
        menuPrincipal.SetActive(true);
        parent.SetActive(false);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(startButton);
    }

    public void fullscreenButton(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void setResolution(int resolutionIndex)
    {
         Resolution resolution = resolutions[resolutionIndex];
         Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
    
    private void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(resoDrop);
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
