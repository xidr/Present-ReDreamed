using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(ChangeCameraFOVSystem))]
public sealed class ChangeCameraFOVSystem : UpdateSystem {
    private Request<ChangeCameraZoomRequest> changeFOVRequest;

    private bool m_isZoomed;
    private Camera m_mainCamera;
    private float m_defFOV;
    private float m_defSensitivity;
    private float m_curSpeed = 0f;

    public override void OnAwake()
    {
        changeFOVRequest = World.GetRequest<ChangeCameraZoomRequest>();
        m_isZoomed = false;
        m_mainCamera = Camera.main;
        m_defFOV = m_mainCamera.fieldOfView;
        m_defSensitivity = GameData.instance.presentationSettings.data.mouseSensitivity;
    }

    public override void OnUpdate(float deltaTime) {

        foreach (var request in changeFOVRequest.Consume())
        {
            m_isZoomed = !m_isZoomed;
            GameData.instance.presentationSettings.data.mouseSensitivity = m_isZoomed ? m_defSensitivity / 2 : m_defSensitivity;
        }
        var changeTick = Mathf.SmoothDamp(m_mainCamera.fieldOfView, m_isZoomed ? m_defFOV / GameData.instance.presentationSettings.data.zoomRate : m_defFOV, ref m_curSpeed, 1 / GameData.instance.presentationSettings.data.zoomSpeed);
        m_mainCamera.fieldOfView = changeTick;
        GameData.instance.cameras[1].fieldOfView = changeTick;
    }
}