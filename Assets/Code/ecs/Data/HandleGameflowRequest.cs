using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;

public struct HandleGameflowRequest : IRequestData
{
    public enum HandleGameflowRequestEnum
    {
        INIT_DEINIT_GAME,
        INIT_DEINIT_SYSTEMS,
        INIT_DEINIT_PRES
    }
    public HandleGameflowRequestEnum requestEnum;
}