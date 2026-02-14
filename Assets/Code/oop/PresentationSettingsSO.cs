using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "PresentationSettings", menuName = "Presentation/PresentationSettings")]
public class PresentationSettingsSO : ScriptableObject
{
    [SerializeField] private Data m_data;
    public Data data => m_data;

    [System.Serializable]
    public class Data
    {
        public float textTypingSpeed;
        public float rotationSpeed;
        public float mouseSensitivity = 1.0f;
        public float maxTurningX = 45.0f;
        public float maxTurningY = 45.0f;
        public float zoomRate = 2f;
        public float zoomSpeed = 2f;
    }
}