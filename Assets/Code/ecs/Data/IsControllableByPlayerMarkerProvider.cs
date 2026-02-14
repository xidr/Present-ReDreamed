using Scellecs.Morpeh;
using Scellecs.Morpeh.Providers;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct IsControllableByPlayerMarker : IComponent {
    int? m_auxMarker;
    public int auxMarker { get { return m_auxMarker ?? 0; } set { m_auxMarker = value; } }
}

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public sealed class IsControllableByPlayerMarkerProvider : MonoProvider<IsControllableByPlayerMarker> {
}