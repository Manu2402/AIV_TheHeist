using UnityEngine;

public class BackGroundMusic : MonoBehaviour
{
    [SerializeField]
    private AudioClip backGroundMusicFX;

    [SerializeField]
    private AudioClip[] backgroundMusicClips;

    [SerializeField] 
    float volume;

    private AudioClip currentBackgroundMusicClip;

    public AudioClip CurrentBackgroundMusicClip
    {
        get { return currentBackgroundMusicClip; }
    }

    void Start()
    {
        if (backgroundMusicClips == null)
        {
            SoundMenager.instance.PlaySoundFXClip(backGroundMusicFX, transform, volume);
            return;
        }

        currentBackgroundMusicClip = backgroundMusicClips[0];
        SoundMenager.instance.PlayBackgroundMusicLoop(backgroundMusicClips, transform, volume);
    }

}
