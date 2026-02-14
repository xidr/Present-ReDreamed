using System;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;

public struct PlaySoundRequest : IRequestData {
    public UnityEngine.Transform transform;
    public AudioManager.sounds soundType;
}