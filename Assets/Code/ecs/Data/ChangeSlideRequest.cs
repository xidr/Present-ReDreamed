using System;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;

public struct ChangeSlideRequest : IRequestData {
    public enum Dir
    {
        NEXT,
        PREV,
        FIRST
    }

    public Dir changeDir;
    public EntityId presEntityId;
}