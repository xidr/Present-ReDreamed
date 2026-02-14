using Scellecs.Morpeh;
using Scellecs.Morpeh.Providers;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct BlockAction : IComponent {
    public enum ActionsToBlock
    {
        GAME_INIT_DEINIT,
        SYSTEM_INIT_DEINIT,
        PRES_INIT_DEINIT,
        SHIP_RELATED,
        LOOK_AROUND,
        ALL
    }
    public ActionsToBlock action;
}

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public sealed class BlockActionProvider : MonoProvider<BlockAction> {
}