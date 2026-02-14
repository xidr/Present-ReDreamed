using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioDataSO", menuName = "Presentation/AudioData")]
public class AudioDataSO : ScriptableObject
{
    public List<AudioByType> audioByTypeList;

    private Dictionary<AudioByType, int> m_curIndex;

    public void Init()
    {
        m_curIndex = new Dictionary<AudioByType, int>();
        foreach (var audioByType in audioByTypeList)
        {
            m_curIndex[audioByType] = 0;
        }
    }

    public AudioClip GetAudioClipByType(AudioManager.sounds type, bool shouldPlayRandom = false)
    {
        AudioByType audioByType = audioByTypeList.Find((x) => x.type == type);
        Debug.Log(m_curIndex);
        m_curIndex[audioByType] = shouldPlayRandom ? UnityEngine.Random.Range(0, audioByType.clip.Count) : (audioByType.clip.Count + ++m_curIndex[audioByType]) % audioByType.clip.Count;
        return audioByType.clip[m_curIndex[audioByType]];

    }


    public List<AudioClip> GetAudioClipListByType(AudioManager.sounds type)
    {
        AudioByType audioByType = audioByTypeList.Find((x) => x.type == type);
        return audioByType.clip;

    }


    [System.Serializable]
    public class AudioByType
    {
        public AudioManager.sounds type;
        public List<AudioClip> clip;
    }
}
