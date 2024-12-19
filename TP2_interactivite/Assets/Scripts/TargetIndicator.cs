using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetIndicator : MonoBehaviour
{
    public Transform target;
    public Transform character;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 dir = target.position - transform.position;
        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Ajuste l'angle en fonction du scale du personnage
        if (character.localScale.x < 0)
        {
            angle += 180; // Inverse l'angle si le personnage est inversé
        }

        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
    
}
