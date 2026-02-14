using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.UIElements;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct PresentationAspect : IAspect, IFilterExtension
{
    public Entity Entity { get; set; }

    public ref HasChildren HasChildren => ref this.hasChildren.Get(this.Entity);
    public ref GameObjectRef GameObjectRef => ref this.gameObjectRef.Get(this.Entity);
    public ref IsPresentationMarker IsPresentationMarker => ref this.isPresentationMarker.Get(this.Entity);

    private Stash<HasChildren> hasChildren;
    private Stash<GameObjectRef> gameObjectRef;
    private Stash<IsPresentationMarker> isPresentationMarker;

    public void OnGetAspectFactory(World world)
    {
        this.hasChildren = world.GetStash<HasChildren>();
        this.gameObjectRef = world.GetStash<GameObjectRef>();
        this.isPresentationMarker = world.GetStash<IsPresentationMarker>();
    }
    public FilterBuilder Extend(FilterBuilder rootFilter) => rootFilter.With<HasChildren>().With<GameObjectRef>().With<IsPresentationMarker>();
}