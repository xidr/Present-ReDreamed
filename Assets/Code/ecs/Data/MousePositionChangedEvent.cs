using System;
using System.Numerics;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;

public struct MousePositionChangedEvent : IEventData {
    public UnityEngine.Vector2 mousePosition2D;
}