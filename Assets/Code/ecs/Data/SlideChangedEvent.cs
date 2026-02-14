using System;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;
using UnityEngine;

public struct SlideChangedEvent : IEventData {
    public GameObject presGO;
    public GameObject newSlideGO;
}