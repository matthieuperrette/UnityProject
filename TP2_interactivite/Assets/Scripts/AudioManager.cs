using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioMixerGroup principal, musique, effet, foley;
    public AudioClip chillMusic;
    public AudioClip intenseMusic;
    private AudioSource musicSource;
    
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
    
    
    public void CrossfadeMusic(string currentClip, string nextClip, float duration)
    {
        Son current = Array.Find(sounds, sound => sound.nom == currentClip);
        Son next = Array.Find(sounds, sound => sound.nom == nextClip);

        if (current != null && next != null)
        {
            StartCoroutine(Crossfade(current.source, next.source, duration));
        }
    }

    private IEnumerator Crossfade(AudioSource current, AudioSource next, float duration)
    {
        float elapsedTime = 0f;

        next.Play();

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            current.volume = Mathf.Lerp(.5f, 0f, elapsedTime / duration);
            next.volume = Mathf.Lerp(0f, .5f, elapsedTime / duration);
            yield return null;
        }

        current.Stop();
        current.volume = .5f;  
    }
    
    public void PlayJingle(string jingleName)
    {
        Son jingle = Array.Find(sounds, sound => sound.nom == jingleName);
        if (jingle != null)
        {
            jingle.source.PlayOneShot(jingle.clip);
        }
    }
    public void PlayJingleAtPosition(string jingleName, Vector3 position)
    {
        Son jingle = Array.Find(sounds, sound => sound.nom == jingleName);
        if (jingle != null)
        {
            AudioSource.PlayClipAtPoint(jingle.clip, position);
        }
    }
  
    public void PlayMusicByState(GameState state)
    {
        string nextMusicName = "";

        switch (state)
        {
            case GameState.Menu:
                nextMusicName = "MenuMusic";
                break;
            case GameState.GameplayCalm:
                nextMusicName = "MusicGameplay";
                break;
            case GameState.GameplayIntense:
                nextMusicName = "MusicIntense";
                break;
        }

        if (!string.IsNullOrEmpty(nextMusicName))
        {
            Son currentMusic = Array.Find(sounds, sound => sound.source.isPlaying);
            if (currentMusic != null && currentMusic.nom != nextMusicName)
            {
                print("Playing " + currentMusic.nom);
                print("Playing " + nextMusicName);
                CrossfadeMusic(currentMusic.nom, nextMusicName, 2f); // Transition fluide
            }
            // Si aucune musique ne joue
            else if (currentMusic == null) 
            {
                PlaySound(nextMusicName); // Démarrage direct sans crossfade
            }
        }
    }
    
   
    public enum GameState
    {
        Menu,
        GameplayCalm,
        GameplayIntense
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
