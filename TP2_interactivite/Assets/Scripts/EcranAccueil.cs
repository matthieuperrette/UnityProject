using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EcranAccueil : MonoBehaviour
{
    private GameObject ecran;
    public GameObject menu;
    // Start is called before the first frame update
    void Start()
    {
        ecran = gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey)
        {
            menu.SetActive(true);
            ecran.SetActive(false);
        }
    }
}
