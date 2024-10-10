using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{  public static GameLoop Instance { get; private set; }
    private void Awake() 
    { 
        // If there is an instance, and it's not me, delete myself.
    
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
    public List<GameObject> players = new List<GameObject>();
    public GameObject projectile;
    private List<int> _scores = new List<int>();
    private int _currentlyPlaying = -1;//to start at 0

    // Start is called before the first frame update
    void Start()
    {
        Awake();
        
        for (int i = 0; i < players.Count; i++)
        {
            _scores.Add(0);
        }
        nextPlayer();
    }

    public void nextPlayer()
    {
        foreach (var score in _scores)
        {
            if (score >= 3)
            {
                Quit();
            }
            print("score : " + score);
        }
        _currentlyPlaying = (_currentlyPlaying + 1) % players.Count;
        Vector3 offset = new Vector3(-1, 0, 0); //pour faire apparaitre la boule en dehors du joueur
        //creation projectile
        GameObject currentProj= Instantiate(projectile,  offset + players[_currentlyPlaying].transform.position, Quaternion.identity);
        var projectileScript = currentProj.GetComponent<Projectile>();
         projectileScript.setManager(this);
        var physicProjectileScript = currentProj.GetComponent<PhysicBody>();
        //random velocite
        physicProjectileScript.initialVelocity = new Vector3(Random.Range(-10.0f, -3f),Random.Range(3f, 10.0f),Random.Range(-5f, 5f));
        physicProjectileScript.angularVelocity = new Vector3(Random.Range(-5.0f, 5.0f), Random.Range(-5.0f, 5.0f), Random.Range(-5.0f, 5.0f));

    }
    
    void Quit()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false; //en test
        #else
                    Application.Quit(); //en jeu
        #endif
    }

    public void goal()
    {
        _scores[_currentlyPlaying]++;
    }
}
