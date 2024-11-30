using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Son : MonoBehaviour
{
    public enum GroupType {Principal, Musique, Effet, Foley}
    public GroupType groupType;
    public AudioSource source;
    public string nom;
    public bool loop;
    public AudioClip clip;
    public float volume = 1f;
    public bool playOnAwake;
    public float spatialBlend;
    public float minDistance;
    public float maxDistance;
    public Vector3 position;

    private void Awake(){
        position = gameObject.transform.position;
    }
}
