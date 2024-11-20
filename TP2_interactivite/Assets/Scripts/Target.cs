using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
     
  public List<GameObject> playersOnTarget = new List<GameObject>();  
  public List<GameObject> seekerOnTarget = new List<GameObject>();
 
     void OnTriggerEnter2D(Collider2D other)
     { print("something enter");
         // Vérifie si l'objet entrant est un joueur  
         if (other.CompareTag("player1")|| other.CompareTag("player2"))
         {
             if (!playersOnTarget.Contains(other.gameObject)) // Évite les doublons
             {
                 playersOnTarget.Add(other.gameObject); // Ajoute le joueur à la liste
                 Debug.Log($"{other.name} a atteint la cible !");
             }
         }

         if (other.CompareTag("seeker"))
         {
             print("seeker");
             if (!seekerOnTarget.Contains(other.gameObject)) // Évite les doublons
             {
                 seekerOnTarget.Add(other.gameObject); // Ajoute le joueur à la liste
                 Debug.Log($"{other.name} a atteint la cible !");
             }
         }
     }
 
     
}
