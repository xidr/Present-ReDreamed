using System;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;

public struct DeinitPresRequest : IRequestData {
    public EntityId presEntityId;

    bool? m_shouldDeinitCompletely;
    public bool shouldDeinitCompletely { get { return m_shouldDeinitCompletely ?? false; } set { m_shouldDeinitCompletely = value; } }
}