using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Chargement : MonoBehaviour
{
    public string level;
    private GameObject parent;
    public Text chargement;
    
    public void loadLevel()
    {
        parent = gameObject;
        parent.SetActive(true);
        StartCoroutine(LoadAsync());
    }

    IEnumerator LoadAsync()
    {
        AsyncOperation async = SceneManager.LoadSceneAsync(level);

        while (!async.isDone)
        {
            float progress = async.progress*100f;
            chargement.text = progress.ToString("0.00");
            print("Chargement : " + progress);
            yield return null;
        }
    }
}
