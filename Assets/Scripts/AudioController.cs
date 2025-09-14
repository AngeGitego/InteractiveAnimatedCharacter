using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    public AudioSource backgroundMusic;
    public AudioSource[] characterAudioSources; // drag all character AudioSources here

    [Range(0f, 1f)]
    public float bgVolume = 1f;
    [Range(0f, 1f)]
    public float charVolume = 1f;

    private bool isMuted = false;

    void Start()
    {
        PlayBackgroundMusic();
        MuteAllCharacters(true); // start with all characters muted
    }

    public void PlayBackgroundMusic()
    {
        if (!backgroundMusic.isPlaying)
            backgroundMusic.Play();
        backgroundMusic.volume = bgVolume;
    }

    public void SetBackgroundVolume(float volume)
    {
        bgVolume = volume;
        backgroundMusic.volume = isMuted ? 0 : bgVolume;
    }

    public void SetCharacterVolume(float volume)
    {
        charVolume = volume;
        foreach (var audio in characterAudioSources)
        {
            audio.volume = isMuted ? 0 : charVolume;
        }
    }

    public void MuteToggle()
    {
        isMuted = !isMuted;
        backgroundMusic.volume = isMuted ? 0 : bgVolume;
        foreach (var audio in characterAudioSources)
            audio.volume = isMuted ? 0 : charVolume;
    }

    public void PlayCharacterAudio(int characterIndex)
    {
        MuteAllCharacters(true); // stop all first
        if (characterIndex >= 0 && characterIndex < characterAudioSources.Length)
        {
            characterAudioSources[characterIndex].Play();
            characterAudioSources[characterIndex].volume = charVolume;
        }
    }

    private void MuteAllCharacters(bool stopSounds)
    {
        foreach (var audio in characterAudioSources)
        {
            if (stopSounds)
                audio.Stop();
            else
                audio.volume = 0;
        }
    }

    public void PauseGame(bool pause)
    {
        Time.timeScale = pause ? 0f : 1f;

        if (pause)
        {
            backgroundMusic.Pause();
            foreach (var audio in characterAudioSources)
                audio.Pause();
        }
        else
        {
            backgroundMusic.UnPause();
            foreach (var audio in characterAudioSources)
                audio.UnPause();
        }
    }
}
