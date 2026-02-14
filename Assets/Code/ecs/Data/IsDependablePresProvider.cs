using Scellecs.Morpeh;
using Scellecs.Morpeh.Providers;
using System;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct IsDependablePres : IComponent {
    [Serializable]
    public class Dependencies
    {
        public GameObject dependableSlide;
        public List<GameObject> onWhatItDependsList;
    }
    public GameObject onWhatPresItDepends;
    public List<Dependencies> dependenciesList;
}

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public sealed class IsDependablePresProvider : MonoProvider<IsDependablePres> {
}