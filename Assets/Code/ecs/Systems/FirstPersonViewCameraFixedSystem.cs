using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using System;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(FirstPersonViewCameraFixedSystem))]
public sealed class FirstPersonViewCameraFixedSystem : FixedUpdateSystem {
    private IDisposable mousePositionChangedEvent;

    private float rotY;
    private float rotX;
    private PresentationSettingsSO.Data m_settingsData;

    public override void OnAwake() {
        var camepraPos = new Vector2(Camera.main.transform.rotation.x, Camera.main.transform.rotation.y);
        rotY = camepraPos.y;
        rotX = camepraPos.x;
        m_settingsData = GameData.instance.presentationSettings.data;

        mousePositionChangedEvent = World.GetEvent<MousePositionChangedEvent>().Subscribe(changes =>
        {
            foreach (var change in changes)
            {
                rotY += change.mousePosition2D.x * m_settingsData.mouseSensitivity;
                rotX -= change.mousePosition2D.y * m_settingsData.mouseSensitivity;

                rotX = Mathf.Clamp(rotX, -m_settingsData.maxTurningX, m_settingsData.maxTurningX);
                rotY = Mathf.Clamp(rotY, -m_settingsData.maxTurningY, m_settingsData.maxTurningY);

                Camera.main.transform.eulerAngles = new Vector3(rotX, rotY, 0);
            }
        });
    }

    public override void OnUpdate(float deltaTime) {
    }
}