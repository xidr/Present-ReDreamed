using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PresHandlingBase))]
public class PresHandlingBase : UpdateSystem {
    protected Filter filter;
    protected AspectFactory<PresentationAspect> presentation;

    public override void OnAwake()
    {
        this.filter = this.World.Filter.Extend<PresentationAspect>().Build();
        this.presentation = this.World.GetAspectFactory<PresentationAspect>();
    }

    public override void OnUpdate(float deltaTime) {
    }
}