using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Serializable]
    public enum sounds
    {
        CHANGE_SLIDE,
        INIT_PRES,
        DEINIT_PRES,
        INIT_SYSTEMS,
        DEINIT_SYSTEMS,
        SYSTEMS_NOISE,
        MUSIC,
        EXIT_GAME,
        ADD_SOUND
    }
    
    public static AudioManager instance { get; private set; }

    [SerializeField]
    private AudioSource m_audioSourcePrefab;

    private Dictionary<sounds, bool> m_runningCOsDictionary;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("instance not null");
            Destroy(gameObject);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        m_runningCOsDictionary = new Dictionary<sounds, bool>();
    }

    public void PlaySound(Transform spawnTransform, sounds soundType, bool shouldPlayRandom = true, bool shouldPlayOnRepeat = false)
    {
        AudioSource audioSource = Instantiate(m_audioSourcePrefab, spawnTransform.position, spawnTransform.rotation);

        if (soundType == sounds.MUSIC)
        {
            StartCoroutine(PlayingMusicCO(audioSource));
        }
        else
        {
            if (shouldPlayOnRepeat)
            {
                m_runningCOsDictionary[soundType] = true;
                audioSource.clip = GameData.instance.audioData.GetAudioClipByType(soundType, shouldPlayRandom);
                audioSource.loop = true;
                StartCoroutine(playingSoundOnRepeatCO(audioSource, soundType));
            }
            else
            {
                audioSource.clip = GameData.instance.audioData.GetAudioClipByType(soundType, shouldPlayRandom);
                StartCoroutine(playingSoundCO(audioSource));
            }


        }
    }

    public void StopPlaying(sounds soundType)
    {
        m_runningCOsDictionary[soundType] = false;
    }

    private IEnumerator playingSoundCO(AudioSource audioSource)
    {
        audioSource.Play();
        while (audioSource.isPlaying)
        {
            yield return new WaitForSeconds(.1f);
        }
        Destroy(audioSource.gameObject);
        yield break;
    }

    private IEnumerator playingSoundOnRepeatCO(AudioSource audioSource, sounds soundType)
    {
        audioSource.Play();
        while (m_runningCOsDictionary[soundType] == true)
        {
            yield return new WaitForSeconds(.1f);
        }
        Destroy(audioSource.gameObject);
        yield break;
    }

    private IEnumerator PlayingMusicCO(AudioSource audioSource)
    {
        var audioClips = GameData.instance.audioData.GetAudioClipListByType(sounds.MUSIC);

        audioSource.clip = audioClips[0];

        audioSource.Play();

        while (audioSource.isPlaying)
        {
            yield return new WaitForSeconds(.1f);
        }

        audioSource.clip = audioClips[1];

        audioSource.loop = false;
        audioSource.Play();

        while (audioSource.isPlaying)
        {
            yield return new WaitForSeconds(10f);
        }

        yield break;
    }
}
