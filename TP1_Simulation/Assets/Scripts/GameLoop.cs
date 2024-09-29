using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    public List<GameObject> players = new List<GameObject>();
    public GameObject projectile;
    private List<int> _scores = new List<int>();
    private int _currentlyPlaying = -1;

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
        GameObject currentProj= Instantiate(projectile, players[_currentlyPlaying].transform.position, Quaternion.identity);
        var projectileScript = currentProj.GetComponent<Projectile>();
        projectileScript.setManager(this);
        var physicProjectileScript = currentProj.GetComponent<PhysicBody>();
        physicProjectileScript.initialVelocity = new Vector3(-10,10,0);
    }
    
    void Quit()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                    Application.Quit();
        #endif
    }

    public void goal()
    {
        _scores[_currentlyPlaying]++;
    }
}
