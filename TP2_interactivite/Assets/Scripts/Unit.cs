using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public InputManager inputManager;
    public Transform target;
    public Target targetScript;
    private float speed = 2;

    private Vector2[] path;
    int targetIndex;

    void Start()
    {
        if (target == null)
        {
            GameObject targetObject = GameObject.FindWithTag("Target"); // Tag à assigner à la target
            if (targetObject != null)
            {
                 targetScript = targetObject.GetComponent<Target>();
                 target=targetObject.transform;
            }
        } if (target != null)
        {
            PathRequestManager.RequestPath(transform.position, target.position, OnPathfound);
        }
        else
        {
            Debug.LogError("Target introuvable dans la scène !");
        }
        if(StaticInfos.IA==1) speed = .5f;// gestion de la dificulté
        if(StaticInfos.IA==2) speed = 1f;
        if(StaticInfos.IA==3) speed = 2f;
        PathRequestManager.RequestPath(transform.position, target.position, OnPathfound);
    }
   
    public void OnPathfound(Vector2[] newPath, bool pathSuccessful)
    {
        if (pathSuccessful)
        {
            path = newPath;
            StopCoroutine("FollowPath");
            StartCoroutine("FollowPath");
        }
    }

    IEnumerator FollowPath()
    {
        Vector2 currentWaypoint = path[0];
        while (true)
        {
            if (currentWaypoint.Equals(transform.position))
            {
                targetIndex ++;
                if (Vector2.Distance(currentWaypoint, target.position) <2f)
                {
                    print("Target found");
                    targetScript.seekerOnTarget.Add(gameObject);
              
                }
                if (targetIndex >= path.Length)
                {
                    yield break;
                }
                currentWaypoint = path[targetIndex];
            }
            transform.position = Vector2.MoveTowards(transform.position, currentWaypoint, speed * Time.deltaTime);
            yield return null;
        }
        
    }

    void OnDrawGizmos()
    {
        /*if (path != null)
        {
            for (int i = targetIndex; i < path.Length; i++)
            {
                Gizmos.color = Color.black;
                if (i == targetIndex)
                {
                    Gizmos.DrawLine(transform.position, path[i]);
                }
                else
                {
                    Gizmos.DrawLine(path[i - 1], path[i]);
                }
            }
        }*/
    }

}
