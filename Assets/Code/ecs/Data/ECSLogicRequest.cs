using System;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Systems;

public struct ECSLogicRequest : IRequestData {
    public enum ECSLogicRequestType
    {
        INIT_PRES,
        DEINIT_PRES,
        EMPTY_LORE
    }

    public ECSLogicRequestType type;
}