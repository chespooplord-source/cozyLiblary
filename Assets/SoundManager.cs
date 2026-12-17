
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource grabSound;
    public AudioSource landSound;
    public AudioSource catMeow;

    void Awake()
    {
        instance = this;
    }

    public void PlayGrab()
    {
        grabSound.Play();
    }

    public void PlayLand()
    {
        landSound.Play();
    }

    public void PlayMeow()
    {
        catMeow.Play();
    }
}
