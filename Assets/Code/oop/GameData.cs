using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData instance { get; private set; }

    [SerializeField] private PresentationSettingsSO m_presentationSettings;
    public PresentationSettingsSO presentationSettings => m_presentationSettings;

    [SerializeField] private AudioDataSO m_audioData;
    public AudioDataSO audioData => m_audioData;

    public TMPro.TextMeshProUGUI textMeshProUGUI;

    public List<Camera> cameras;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("instance not null");
            Destroy(gameObject);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        m_audioData.Init();
        // presentationSettings.data.textTypingSpeed = 6.5f;
        Cursor.visible = false;
    }
}


