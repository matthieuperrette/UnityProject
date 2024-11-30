using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioMixerGroup principal, musique, effet, foley;

    [SerializeField]private Son[] sounds;

    private void Awake()
    {
        foreach (Son s in sounds)
        {
            s.createSource();
            //s.source = s.parent.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.loop = s.loop;
            s.source.minDistance = s.minDistance;
            s.source.maxDistance = s.maxDistance;
            s.source.volume = s.volume;
            s.source.spatialBlend = s.spatialBlend;
            //s.source.rolloffMode = AudioRolloffMode.Linear; // Mode de rolloff par défaut.
            s.source.dopplerLevel = 1.0f;
            s.source.spread = 0.0f;
            //s.source.transform.position = s.position;
            Debug.Log($"Sound {s.nom} - Position: {s.source.transform.position}, SpatialBlend: {s.source.spatialBlend}, Volume: {s.source.volume}");
            switch (s.groupType)
            {
                case Son.GroupType.Principal:
                    s.source.outputAudioMixerGroup = principal;
                    break;
                case Son.GroupType.Effet:
                    s.source.outputAudioMixerGroup = effet;
                    break;
                case Son.GroupType.Foley:
                    s.source.outputAudioMixerGroup = foley;
                    break;
                case Son.GroupType.Musique:
                    s.source.outputAudioMixerGroup = musique;
                    break;
            }
            if (s.playOnAwake)
            {
                print("play " + s.nom);
                s.source.Play();
            }
        }
    }
    
    
    public void PlaySound(string clipName)
    {
        Son s = Array.Find(sounds, sound => sound.nom == clipName);
        if (s != null)
        {
            s.source.Play();
        }
    }
    public void StopSound(string clipName)
    {
        Son s = Array.Find(sounds, sound => sound.nom == clipName);
        if (s != null)
        {
            s.source.Stop();
        }
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
