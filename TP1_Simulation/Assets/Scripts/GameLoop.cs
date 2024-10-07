using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    public List<GameObject> players = new List<GameObject>();
    public GameObject projectile;
    private List<int> _scores = new List<int>();
    private int _currentlyPlaying = -1;//to start at 0

    // Start is called before the first frame update
    void Start()
    {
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
