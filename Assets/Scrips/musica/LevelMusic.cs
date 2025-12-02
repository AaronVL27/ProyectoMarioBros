using UnityEngine;

public class LevelMusic : MonoBehaviour
{
    public AudioClip levelSoundsfx;
    void Start()
    {
        
        AudioManager.instance.PlayMusicWithLoop(levelSoundsfx);
    }


}
