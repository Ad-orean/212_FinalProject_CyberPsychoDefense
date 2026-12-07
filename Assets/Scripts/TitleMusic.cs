using UnityEngine;

/// <summary>
/// Plays looping background music on the title screen.
/// </summary>
public class TitleMusic : MonoBehaviour
{
    public AudioClip titleMusic;   // Music clip to play
    private AudioSource source;

    void Start()
    {
        // Create an AudioSource and start looping the music
        source = gameObject.AddComponent<AudioSource>();
        source.clip = titleMusic;
        source.loop = true;
        source.volume = 0.5f;
        source.Play();
    }
}