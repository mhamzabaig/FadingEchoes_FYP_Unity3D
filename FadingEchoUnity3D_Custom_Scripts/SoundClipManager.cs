using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SoundClip
{
    public string name;
    public AudioClip clip;
}

public class SoundClipManager : MonoBehaviour
{
    public static SoundClipManager Instance { get; private set; }

    public List<SoundClip> soundClips;

    private void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            
            // Add all sound clips to the SoundManager
            foreach (SoundClip soundClip in soundClips)
            {
                SoundManager.Instance.AddSoundClip(soundClip.name, soundClip.clip);
            }
            
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
