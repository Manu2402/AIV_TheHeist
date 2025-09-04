using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinLoseFX : MonoBehaviour
{
    [SerializeField]
    private AudioClip winSoundFX;
    [SerializeField]
    private AudioClip loseSoundFX;

    [SerializeField]
    float volume;

    private void OnEnable()
    {
        GlobalEventManager.AddListener(GlobalEventIndex.WinLoseLevel, WinLoseLevelListener);
    }

    private void OnDisable()
    {
        GlobalEventManager.RemoveListener(GlobalEventIndex.WinLoseLevel, WinLoseLevelListener);
    }

    private void WinLoseLevelListener(GlobalEventArgs message)
    {
        GlobalEventArgsFactory.WinLoseLevelParser(message, out bool hasWin, out int rewards);

        SoundMenager.instance.StopMusic();

        if (hasWin)
        {
            SoundMenager.instance.PlaySoundFXClip(winSoundFX, transform, volume);
        }
        else
        {
            SoundMenager.instance.PlaySoundFXClip(loseSoundFX, transform, volume);
        }
    }
}
