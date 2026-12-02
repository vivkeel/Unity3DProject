using UnityEngine;
using System.Collections;
using System.Collections.Generic;


// basing this script off of this video: https://www.youtube.com/watch?v=DU7cgVsU2rM
public class AudioManager : MonoBehaviour
{
    // singleton wow
    public static AudioManager instance;
    [Range(0f, 1f)]
    public float masterVolume;
    [Range(0f, 1f)]
    public float musicVolume;
    [Range(0f, 1f)]
    public float sfxVolume;

    [SerializeField] private AudioSource soundFXObject;
    public List<Sound> sounds;
    private bool hasPlayedMusic;

    // more singleton shenanigans
    private void Awake()
    {
        hasPlayedMusic = false;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        /*
         foreach (Sound s in sounds) {}
         
         */
    }

    private void Update()
    {
        if (PlayerPrefs.HasKey("masterVolume"))
            masterVolume = PlayerPrefs.GetInt("masterVolume") / 100;
        if (PlayerPrefs.HasKey("musicVolume"))
            musicVolume = (PlayerPrefs.GetInt("musicVolume") * masterVolume) / 100;
        if (PlayerPrefs.HasKey("SFXVolume"))
            sfxVolume = (PlayerPrefs.GetInt("SFXVolume") * masterVolume) / 100;

        if (!hasPlayedMusic) foreach (Sound s in sounds)
        {
            if (s.type == SoundType.Music && s.loop)
            {
                Play(s.soundName, transform);
                hasPlayedMusic = true;
                break;
            }
        }
    }

    // instanitating (playing) a sound 
    public void Play(string soundName, Transform spawnTransform)
    {
        // new sound
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity, transform);
        // set its audio to the passed clip

        Sound sound = null;

        foreach (Sound s in sounds) {
            if (s.soundName == soundName)
            {
                sound = s;
                break;
            }
        }

        if (sound == null)
        {
            Debug.Log("failed to play sound: invalid name");
            return;
        }

        audioSource.clip = sound.sfx;

        // set volume to passed volume 
        if (sound.type == SoundType.Music)
            audioSource.volume = Mathf.Clamp(sound.volume, 0, musicVolume) * masterVolume;
        else
            audioSource.volume = Mathf.Clamp(sound.volume, 0, sfxVolume) * masterVolume;

        // play it!
        audioSource.Play();

        // get the length of the clip to destroy it once it has passed
        if (!sound.loop)
        {
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }
    }
}
