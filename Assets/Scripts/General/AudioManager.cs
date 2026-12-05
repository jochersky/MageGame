using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource audioSourcePrefab;
    [SerializeField] AudioClip background_music;
    [SerializeField] AudioSource musicManager;
    private float _defaultMusicVolume;
    bool playingAudio;
    
    void Awake()
    {
        // set up singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(gameObject);
        }
        
        _defaultMusicVolume = musicManager.volume;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    public void ChangeMusic(AudioClip music)
    {
        musicManager.clip = music;
        musicManager.Play();
    }

    public void PlayRandomClipFromAt(AudioClip[] audioClips, Transform location, float volume)
    {
        PlayClipAt(audioClips[Random.Range(0, audioClips.Length)], location, volume);
    }
    public void PlayClipAt(AudioClip audioClip, Transform location)
    {
        AudioSource audioSrcInstance = Instantiate(audioSourcePrefab, location.position, Quaternion.identity);
        audioSrcInstance.clip = audioClip;
        audioSrcInstance.volume = audioSource.volume;
        audioSrcInstance.Play();
        Destroy(audioSrcInstance, audioClip.length);
    }

    public void PlayClipAt(AudioClip audioClip, Transform location, float volume)
    {
        AudioSource audioSrcInstance = Instantiate(audioSourcePrefab, location.position, Quaternion.identity);
        audioSrcInstance.clip = audioClip;
        audioSrcInstance.volume = volume;
        audioSrcInstance.Play();
        Destroy(audioSrcInstance, audioClip.length);
    }

    public void PlayClipAt(AudioClip audioClip, Transform location, float volume, float pitch)
    {
        AudioSource audioSrcInstance = Instantiate(audioSourcePrefab, location.position, Quaternion.identity);
        audioSrcInstance.clip = audioClip;
        audioSrcInstance.volume = volume;
        audioSrcInstance.pitch = pitch;
        audioSrcInstance.Play();
        Destroy(audioSrcInstance, audioClip.length);
    }

    public void PlayAudio(AudioClip audio, float duration)
    {
        if (!playingAudio)
        {
            audioSource.clip = audio;
            StartCoroutine(PlayAudioClip(duration));
        }
            
    }

    private IEnumerator PlayAudioClip(float duration)
    {
        playingAudio = true;
        audioSource.PlayOneShot(audioSource.clip);
        yield return new WaitForSeconds(duration);
        playingAudio = false;
    }

    public void UpdateMusicManagerVolumeByAmt(float volumeAmt, bool overrideDefault = false)
    {
        float newValue = Mathf.Clamp(musicManager.volume + volumeAmt, 0f, 1f);
        musicManager.volume = musicManager.volume > _defaultMusicVolume ? _defaultMusicVolume : newValue;
    }

    public void SetMusicManagerVolume(float newVolume)
    {
        musicManager.volume = newVolume;
    }
}
