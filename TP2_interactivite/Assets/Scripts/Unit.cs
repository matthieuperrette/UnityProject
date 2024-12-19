using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public InputManager inputManager;
    public Transform target;
    public Target targetScript;
    private float speed = 2;
    private bool isFleeing =false;
    private Vector2[] path;
    public Animator animator;
    int targetIndex;
    private Transform detectedPlayer;  
    

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("IsFleeing", false); // Désactive l'animation de fuite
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
        if(StaticInfos.IA==1) speed = .2f;// gestion de la dificulté
        if(StaticInfos.IA==2) speed = .5f;
        if(StaticInfos.IA==3) speed = 1f;
        PathRequestManager.RequestPath(transform.position, target.position, OnPathfound);
    }
   
    
    void Update()
    {
        // Comparer la position x de la cible par rapport à celle de l'IA
        if (target != null)
        {
            if (target.position.x > transform.position.x)
            {
                // Cible à droite, regarder à droite
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                // Cible à gauche, regarder à gauche
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }

            // Mettre à jour la rotation pour regarder la cible
            Vector3 dir = target.position - transform.position;
            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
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
            transform.position = Vector2.MoveTowards(transform.position, currentWaypoint, speed*3 * Time.deltaTime);
            yield return null;
        }
        
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("player1") || other.CompareTag("player2"))  
        {
            detectedPlayer = other.transform;  

            if (!isFleeing)  
            {
                StartCoroutine(FleeFromPlayer(detectedPlayer)); 
            }
        }
    }
    
    
    private IEnumerator FleeFromPlayer(Transform player)
    {
        isFleeing = true;
        animator.SetBool("IsFleeing", true); 
        
        Vector2 fleeDirection = ((Vector2)transform.position - (Vector2)player.position).normalized;

        float fleeTime = 3f;  
        float timer = 0;

        while (timer < fleeTime)
        {
           
            
            transform.position = Vector2.MoveTowards(transform.position, (Vector2)transform.position + fleeDirection, speed * Time.deltaTime);

            timer += Time.deltaTime;
            yield return null;  
        }

        isFleeing = false;
        animator.SetBool("IsFleeing", false); // Désactive l'animation de fuite

        PathRequestManager.RequestPath(transform.position, target.position, OnPathfound);  
    }
    void OnDrawGizmos()
    {
       if (path != null)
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
        }
    }

}
