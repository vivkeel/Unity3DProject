using UnityEngine;

public enum SoundType { Music, SoundEffect };

[CreateAssetMenu(fileName = "Sound", menuName = "Scriptable Objects/Sound")]
public class Sound : ScriptableObject
{
    public string soundName;
    public AudioClip sfx;
    public SoundType type;
    public bool loop;
    [Range(0f, 1f)]
    public float volume;
}
