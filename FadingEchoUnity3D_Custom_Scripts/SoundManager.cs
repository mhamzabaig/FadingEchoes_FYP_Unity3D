using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private Dictionary<string, AudioClip> _soundClips;
    private static Dictionary<string, float> _soundTimerDictionary;
    private AudioSource _audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null)
            {
                Debug.LogError("_audioSource component missing from SoundManager.");
            }
            
            // Audio Clips of the objects and other elements
            _soundClips = new Dictionary<string, AudioClip>();
            
            // Calling this function to set the max timers dictionary to 0 of each sound... 
            soundMaxTimerInitializer();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddSoundClip(string name, AudioClip clip)
    {
        if (!_soundClips.ContainsKey(name))
        {
            _soundClips.Add(name, clip);
        }
    }

    // Function to check either we need to play a soundAgain or not 
    private bool CanPlaySound(string soundName)
    {
        switch (soundName)
        {
            case "MenuSound":
                return checkRemainingSoundMyStatus(soundName, 27f);
                
            case "IronFloorSound":
                return checkRemainingSoundMyStatus(soundName, 1.6f);
                
            case "PlayerBreathSound":
                return checkRemainingSoundMyStatus(soundName, 2.4f);
                
            case "WalkOnLeaves":
                return checkRemainingSoundMyStatus(soundName, 2.25f);
                
            case "WoodenFloorSound":
                return checkRemainingSoundMyStatus(soundName, 1.1f);
                
            case "WindSound":
                return checkRemainingSoundMyStatus(soundName, 5.7f);
            

            default:
                return true;

        }
        
    }

    public void PlaySound(string name)
    {
        if(CanPlaySound(name))
        {
            if (_soundClips.ContainsKey(name))
            {
                _audioSource.PlayOneShot(_soundClips[name]);
                
            }
            else
            {
                Debug.LogWarning($"Sound '{name}' not found!");
            }
        }
        
    }

    private bool checkRemainingSoundMyStatus(string soundName, float maxSoundTime)
    {
        float lastTimePlayed = _soundTimerDictionary[soundName];
        float maxTimeOfSound = maxSoundTime;
        if (lastTimePlayed + maxTimeOfSound < Time.time)
        {
            _soundTimerDictionary[soundName] = Time.time;
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void soundMaxTimerInitializer()
    {
        _soundTimerDictionary = new Dictionary<string, float>();
        _soundTimerDictionary["MenuSound"] = -26.5f; // Setting -27 so that it will start when the game is Started..
        _soundTimerDictionary["IronFloorSound"] = -1.55f; // Setting -27 so that it will start when the game is Started..
        _soundTimerDictionary["PlayerBreathSound"] = -2.35f; // Setting -27 so that it will start when the game is Started..
        _soundTimerDictionary["WalkOnLeaves"] = -2.2f; // Setting -27 so that it will start when the game is Started..
        _soundTimerDictionary["WoodenFloorSound"] = -1.05f; // Setting -27 so that it will start when the game is Started..
        _soundTimerDictionary["WindSound"] = -5.65f; // Setting -27 so that it will start when the game is Started..

    }
}
