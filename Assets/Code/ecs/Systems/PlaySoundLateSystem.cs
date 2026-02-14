using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PlaySoundLateSystem))]
public sealed class PlaySoundLateSystem : LateUpdateSystem {
    private Request<PlaySoundRequest> playSoundRequest;

    public override void OnAwake() {
        playSoundRequest = World.GetRequest<PlaySoundRequest>();

    }

    public override void OnUpdate(float deltaTime) {
        foreach (var playSoundRequest in playSoundRequest.Consume())
        {
            Debug.Log("RequestRecieved");
            if (playSoundRequest.soundType == AudioManager.sounds.MUSIC)
            {
                AudioManager.instance.PlaySound(Camera.main.transform, playSoundRequest.soundType);
            }
            else
                if (playSoundRequest.soundType == AudioManager.sounds.CHANGE_SLIDE || playSoundRequest.soundType == AudioManager.sounds.ADD_SOUND)
            {
                AudioManager.instance.PlaySound(playSoundRequest.transform, playSoundRequest.soundType, false);
            }
                else
                    AudioManager.instance.PlaySound(playSoundRequest.transform, playSoundRequest.soundType);
        }
    }
}