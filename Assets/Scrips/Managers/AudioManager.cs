using UnityEngine;

public class AudioManager : MonoBehaviour
{
    
    public static AudioManager instance{get ; private set;}

    [SerializeField] AudioSource musicSource, sfxSource;


    void Awake()
    {
        if(instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

    }

    public void PlayMusic(AudioClip musicClip)
    {
        musicSource.Stop();
        musicSource.clip = musicClip;
        musicSource.Play();
    }    

    public void PlaySFX(AudioClip sfxclip)
    {
        sfxSource.PlayOneShot(sfxclip);
    }

    public void Mute ()
    {
        musicSource.mute = true;
        sfxSource.mute = true;
    }
    public void UnMute ()
    {
        musicSource.mute = false;
        sfxSource.mute = false;
    }
    public void PlayMusicWithLoop(AudioClip musicClip)
    {
        musicSource.loop = true;
        musicSource.clip = musicClip;
        musicSource.Play();
    }

    public void PlayMusicNoLoop(AudioClip musicClip)
    {
        musicSource.loop = false;
        musicSource.clip = musicClip;
        musicSource.Play();
    }   

    
}        
